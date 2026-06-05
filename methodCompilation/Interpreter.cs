using System;
using System.Collections.Generic;

namespace Translator
{
    public class Interpreter
    {
        private readonly List<Atom> _ops;

        private readonly Dictionary<string, object> _mem = new();
        private readonly Dictionary<string, object[]> _arrays = new();
        private readonly Dictionary<string, int> _arraySize = new();

        private readonly LabelTable _labels = new LabelTable();
        private readonly Stack<object> _stack = new();

        public Func<string> ReadLine = Console.ReadLine;
        public Action<string> WriteLine = Console.WriteLine;

        public Interpreter(List<Atom> ops, Dictionary<int, int> labelAliases = null)
        {
            _ops = ops;
            if (labelAliases != null)
                foreach (var kv in labelAliases)
                    _labels.Alias(kv.Key, kv.Value);
        }

        private void BuildLabelTable()
        {
            for (int i = 0; i < _ops.Count; i++)
                if (_ops[i].Type == AtomType.LABEL)
                    if (!_labels.TryGet(_ops[i].LabelId, out _))   // только первое вхождение
                        _labels.Fix(_ops[i].LabelId, i);
        }
        public void Run()
        {
            BuildLabelTable();
            int pc = 0;

            while (pc < _ops.Count)
            {
                var atom = _ops[pc];

                switch (atom.Type)
                {
                    case AtomType.CONST:
                        // строковые константы оборачиваем в StringVal,
                        // чтобы отличить от имён переменных (тоже string)
                        _stack.Push(atom.IsString
                            ? (object)new StringVal(atom.StrVal)
                            : atom.NumVal);
                        pc++;
                        break;

                    case AtomType.VAR:
                        _stack.Push(atom.VarName);
                        pc++;
                        break;

                    case AtomType.LABEL:
                        pc++;
                        break;

                    case AtomType.CMD:
                        pc = ExecuteCmd(atom.Op, pc);
                        break;
                }
            }
        }

        private int ExecuteCmd(CmdCode op, int pc)
        {
            switch (op)
            {
                case CmdCode.ADD:
                    { var (b, a) = Pop2Num(); Push(a + b); return pc + 1; }
                case CmdCode.SUB:
                    { var (b, a) = Pop2Num(); Push(a - b); return pc + 1; }
                case CmdCode.MUL:
                    { var (b, a) = Pop2Num(); Push(a * b); return pc + 1; }
                case CmdCode.DIV:
                    {
                        var (b, a) = Pop2Num();
                        if (b == 0) throw new RuntimeException("Деление на ноль");
                        Push(a / b); return pc + 1;
                    }
                case CmdCode.POW:
                    { var (exp, bas) = Pop2Num(); Push(Math.Pow(bas, exp)); return pc + 1; }

                case CmdCode.SQRT:
                    {
                        double v = PopNum();
                        if (v < 0) throw new RuntimeException("Корень из отрицательного числа");
                        Push(Math.Sqrt(v)); return pc + 1;
                    }

                case CmdCode.LWR: { var (b, a) = Pop2Num(); Push(a < b ? 1.0 : 0.0); return pc + 1; }
                case CmdCode.BGR: { var (b, a) = Pop2Num(); Push(a > b ? 1.0 : 0.0); return pc + 1; }
                case CmdCode.LWRE: { var (b, a) = Pop2Num(); Push(a <= b ? 1.0 : 0.0); return pc + 1; }
                case CmdCode.BGRE: { var (b, a) = Pop2Num(); Push(a >= b ? 1.0 : 0.0); return pc + 1; }

                case CmdCode.EQ:
                    {
                        object rb = PopVal(), ra = PopVal();
                        Push(ValuesEqual(ra, rb) ? 1.0 : 0.0); return pc + 1;
                    }
                case CmdCode.NE:
                    {
                        object rb = PopVal(), ra = PopVal();
                        Push(ValuesEqual(ra, rb) ? 0.0 : 1.0); return pc + 1;
                    }

                case CmdCode.ASSIGN:
                    {
                        object value = PopVal();      // разыменовать значение
                        object addr = _stack.Pop();  // адрес — не разыменовывать
                        WriteAddr(addr, value);
                        return pc + 1;
                    }

                case CmdCode.INDEX:
                    {
                        double idx = PopNum();
                        object base_ = _stack.Pop();  // имя массива — адрес
                        string name = base_ as string
                            ?? throw new RuntimeException("Индексация: ожидалось имя массива");
                        int iIdx = (int)idx;
                        CheckBounds(name, iIdx);
                        _stack.Push(new ArrayAddr(name, iIdx));
                        return pc + 1;
                    }

                case CmdCode.ALLOC:
                    {
                        double sz = PopNum();
                        object base_ = _stack.Pop();  // имя массива — адрес
                        string name = base_ as string
                            ?? throw new RuntimeException("alloc: ожидалось имя массива");
                        int n = (int)sz;
                        if (n <= 0) throw new RuntimeException(
                            $"Размер массива должен быть > 0, получено {n}");
                        _arrays[name] = new object[n];
                        _arraySize[name] = n;
                        for (int i = 0; i < n; i++) _arrays[name][i] = 0.0;
                        return pc + 1;
                    }

                case CmdCode.READ:
                    {
                        object addr = _stack.Pop();   // адрес — не разыменовывать
                        string input = ReadLine();
                        if (!double.TryParse(input,
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out double val))
                            throw new RuntimeException(
                                $"Ввод: ожидалось число, получено '{input}'");
                        WriteAddr(addr, val);
                        return pc + 1;
                    }

                case CmdCode.WRITE:
                    {
                        object v = PopVal();           // разыменовать перед выводом
                        if (v is double d)
                        {
                            string s = d == Math.Truncate(d) && !double.IsInfinity(d)
                                ? ((long)d).ToString()
                                : d.ToString(System.Globalization.CultureInfo.InvariantCulture);
                            WriteLine(s);
                        }
                        else
                            WriteLine(v?.ToString() ?? "");
                        return pc + 1;
                    }

                case CmdCode.J:
                    {
                        var next = GetLabelAtom(pc + 1, "j");
                        return _labels.Get(next.LabelId);
                    }

                case CmdCode.JF:
                    {
                        double cond = PopNum();
                        var next = GetLabelAtom(pc + 1, "jf");
                        if (cond == 0.0)
                            return _labels.Get(next.LabelId);
                        else
                            return pc + 2;
                    }

                default:
                    throw new RuntimeException($"Неизвестная команда {op}");
            }
        }

        //  Разыменование адреса 
        private object ReadAddr(object addr)
        {
            // StringVal — строковая константа, возвращаем значение напрямую
            if (addr is StringVal sv)
                return sv.Value;

            // ArrayAddr — элемент массива
            if (addr is ArrayAddr aa)
            {
                CheckBounds(aa.Name, aa.Index);
                return _arrays[aa.Name][aa.Index];
            }

            // string — имя переменной
            if (addr is string name)
            {
                if (_mem.TryGetValue(name, out var v)) return v;
                return 0.0;   // неинициализированная переменная = 0
            }

            // double — уже значение (число из CONST)
            return addr;
        }

        private void WriteAddr(object addr, object value)
        {
            if (addr is StringVal)
                throw new RuntimeException("Нельзя присваивать значение строковой константе");

            if (addr is ArrayAddr aa)
            {
                CheckBounds(aa.Name, aa.Index);
                _arrays[aa.Name][aa.Index] = value;
            }
            else if (addr is string name)
                _mem[name] = value;
            else
                throw new RuntimeException(
                    $"Неверный адрес для присваивания: {addr}");
        }

        private void CheckBounds(string name, int idx)
        {
            if (!_arraySize.TryGetValue(name, out int sz))
                throw new RuntimeException($"Массив '{name}' не объявлен");
            if (idx < 0 || idx >= sz)
                throw new RuntimeException(
                    $"Выход за границы массива '{name}': индекс {idx}, размер {sz}");
        }

        private Atom GetLabelAtom(int pos, string cmdName)
        {
            if (pos >= _ops.Count)
                throw new RuntimeException(
                    $"{cmdName}: ожидался LABEL после команды, но достигнут конец ОПС");
            var a = _ops[pos];
            if (a.Type != AtomType.LABEL)
                throw new RuntimeException(
                    $"{cmdName}: инвариант нарушен — ожидался LABEL, получен {a.Type} ({a})");
            return a;
        }

        private double PopNum()
        {
            object resolved = ReadAddr(_stack.Pop());
            if (resolved is double d) return d;
            throw new RuntimeException($"Ожидалось число, получено '{resolved}'");
        }

        private object PopVal()
        {
            return ReadAddr(_stack.Pop());
        }

        private (double right, double left) Pop2Num()
        {
            double right = PopNum();
            double left = PopNum();
            return (right, left);
        }

        private void Push(object v) => _stack.Push(v);

        private static bool ValuesEqual(object a, object b)
        {
            if (a is double da && b is double db) return da == db;
            if (a is string sa && b is string sb) return sa == sb;
            return false;
        }

        public static void PrintOps(List<Atom> ops)
        {
            Console.WriteLine("=== ОПС ===");
            for (int i = 0; i < ops.Count; i++)
                Console.WriteLine($"  {i,3}: {ops[i]}");
            Console.WriteLine("===========");
        }
    }

    //  Строковая константа (обёртка чтобы отличить от имени переменной) 
    internal class StringVal
    {
        public string Value;
        public StringVal(string v) { Value = v; }
        public override string ToString() => Value;
    }

    //  Адрес элемента массива 
    internal class ArrayAddr
    {
        public string Name;
        public int Index;
        public ArrayAddr(string name, int index) { Name = name; Index = index; }
        public override string ToString() => $"{Name}[{Index}]";
    }
}
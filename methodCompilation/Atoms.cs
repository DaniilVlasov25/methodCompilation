using System;
using System.Collections.Generic;

namespace Translator
{
    public enum AtomType { CONST, VAR, CMD, LABEL }

    public enum CmdCode
    {
        ADD, SUB, MUL, DIV, POW,
        ASSIGN, INDEX,
        LWR, BGR, LWRE, BGRE, EQ, NE,
        SQRT, READ, WRITE,
        ALLOC,
        J, JF
    }

    public class Atom
    {
        public AtomType Type;

        public double NumVal;
        public string StrVal;
        public bool IsString;

        public string VarName;

        public CmdCode Op;

        public int LabelId;

        public static Atom Const(double v)
            => new Atom { Type = AtomType.CONST, NumVal = v, IsString = false };

        public static Atom Const(string s)
            => new Atom { Type = AtomType.CONST, StrVal = s, IsString = true };

        public static Atom Var(string name)
            => new Atom { Type = AtomType.VAR, VarName = name };

        public static Atom Cmd(CmdCode op)
            => new Atom { Type = AtomType.CMD, Op = op };

        public static Atom Label(int id)
            => new Atom { Type = AtomType.LABEL, LabelId = id };

        public override string ToString()
        {
            return Type switch
            {
                AtomType.CONST => IsString ? $"CONST(\"{StrVal}\")" : $"CONST({NumVal})",
                AtomType.VAR => $"VAR({VarName})",
                AtomType.CMD => $"CMD({Op})",
                AtomType.LABEL => $"LABEL(m{LabelId})",
                _ => "?"
            };
        }
    }

    public class LabelTable
    {
        private readonly Dictionary<int, int> _table = new();
        // алиасы: refId → posId (операнд → реальная позиция)
        private readonly Dictionary<int, int> _aliases = new();

        public void Fix(int labelId, int pc) => _table[labelId] = pc;
        public void Alias(int refId, int posId) => _aliases[refId] = posId;

        public bool TryGet(int labelId, out int pc) => _table.TryGetValue(labelId, out pc);

        public int Get(int labelId)
        {
            // если это алиас — переходим к реальной метке
            if (_aliases.TryGetValue(labelId, out int posId))
                labelId = posId;

            if (_table.TryGetValue(labelId, out int pc)) return pc;
            throw new RuntimeException($"Неизвестная метка m{labelId}");
        }
    }

    public class ParseException : Exception
    {
        public int Line, Col;
        public ParseException(string msg, int line, int col)
            : base($"Синтаксическая ошибка (строка {line}, символ {col}): {msg}")
        { Line = line; Col = col; }
    }

    public class RuntimeException : Exception
    {
        public RuntimeException(string msg) : base($"Ошибка выполнения: {msg}") { }
    }
}
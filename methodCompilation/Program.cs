using System;
using System.Collections.Generic;
using System.Text;

namespace Translator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (args.Length > 0)
            {
                string src = System.IO.File.ReadAllText(args[0]);
                RunProgram(src, interactive: true);
                return;
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║   Транслятор-интерпретатор       ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║ 1. Тест: сложные формулы         ║");
                Console.WriteLine("║ 2. Тест: сортировка массива      ║");
                Console.WriteLine("║ 3. Тест: ошибочные программы     ║");
                Console.WriteLine("║ 4. Свой код (ввод вручную)       ║");
                Console.WriteLine("║ 0. Выход                         ║");
                Console.WriteLine("╚══════════════════════════════════╝");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": RunTest1(); break;
                    case "2": RunTest2(); break;
                    case "3": RunTest3(); break;
                    case "4": RunInteractive(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
            }
        }

        static void RunTest1()
        {
            Console.WriteLine("\n══════ ТЕСТ 1: Сложные формулы ══════");

            string prog1 =
                "input a;\n" +
                "input b;\n" +
                "input c;\n" +
                "d = b ^ 2 - 4 * a * c;\n" +
                "x1 = (0 - b + sqrt(d)) / (2 * a);\n" +
                "x2 = (0 - b - sqrt(d)) / (2 * a);\n" +
                "print \"x1:\";\n" +
                "print x1;\n" +
                "print \"x2:\";\n" +
                "print x2;\n";

            Console.WriteLine("\n--- 1a) Квадратное уравнение x²-5x+6=0 (a=1, b=-5, c=6) ---");
            Console.WriteLine("    Ожидается: x1=3, x2=2");
            RunProgram(prog1, inputs: new[] { "1", "-5", "6" });

            string prog2 =
                "input a;\n" +
                "input b;\n" +
                "input c;\n" +
                "s = (a + b + c) / 2;\n" +
                "area = sqrt(s * (s - a) * (s - b) * (s - c));\n" +
                "print \"area:\";\n" +
                "print area;\n";

            Console.WriteLine("\n--- 1b) Формула Герона (3,4,5) ---");
            Console.WriteLine("    Ожидается: area: / 6");
            RunProgram(prog2, inputs: new[] { "3", "4", "5" });

            string prog3 =
                "input x;\n" +
                "y = (x + 1) * (x - 1) - x ^ 2 + 1;\n" +
                "print \"result:\";\n" +
                "print y;\n";

            Console.WriteLine("\n--- 1c) (x+1)(x-1) - x² + 1 для x=5 ---");
            Console.WriteLine("    Ожидается: result: / 0");
            RunProgram(prog3, inputs: new[] { "5" });
        }

        static void RunTest2()
        {
            Console.WriteLine("\n ТЕСТ 2: Сортировка массива ");

            string prog =
                "input n;\n" +
                "array a[n];\n" +
                "i = 0;\n" +
                "while i < n {\n" +
                "    input a[i];\n" +
                "    i = i + 1;\n" +
                "}\n" +
                "i = 0;\n" +
                "while i < n - 1 {\n" +
                "    j = 0;\n" +
                "    while j < n - i - 1 {\n" +
                "        if a[j] > a[j + 1] {\n" +
                "            tmp = a[j];\n" +
                "            a[j] = a[j + 1];\n" +
                "            a[j + 1] = tmp;\n" +
                "        }\n" +
                "        j = j + 1;\n" +
                "    }\n" +
                "    i = i + 1;\n" +
                "}\n" +
                "print \"sorted:\";\n" +
                "k = 0;\n" +
                "while k < n {\n" +
                "    print a[k];\n" +
                "    k = k + 1;\n" +
                "}\n";

            Console.WriteLine("Ввод: n=5, элементы: 5 3 8 1 4");
            Console.WriteLine("Ожидается: sorted: / 1 3 4 5 8");
            RunProgram(prog, inputs: new[] { "5", "5", "3", "8", "1", "4" });
        }

        static void RunTest3()
        {
            Console.WriteLine("\n══════ ТЕСТ 3: Ошибочные программы ══════");

            var errorTests = new (string name, string code)[]
            {
                ("3a. Одиночный '!' без '='",
                 "x = 5 ! 3;"),

                ("3b. Незакрытая строка",
                 "print \"hello;"),

                ("3c. Недопустимый символ '@'",
                 "x = 5 @ 3;"),

                ("3d. Отсутствует ';' после присваивания",
                 "x = 5\ny = 3;"),

                ("3e. Лишняя ')' в выражении",
                 "x = (5 + 3));"),

                ("3f. Отсутствует '{' у while",
                 "while x < 5 x = x + 1; }"),

                ("3g. Деление на ноль",
                 "x = 10 / 0;"),

                ("3h. Выход за границы массива",
                 "array a[3];\na[5] = 1;"),

                ("3i. Корень из отрицательного числа",
                 "x = sqrt(-1);"),
            };

            foreach (var (name, code) in errorTests)
            {
                Console.WriteLine($"\n--- {name} ---");
                Console.WriteLine($"Код: {code.Replace("\n", " ↵ ")}");
                Console.Write("Результат: ");
                RunProgram(code, expectError: true);
            }
        }

        static void RunInteractive()
        {
            Console.WriteLine("\nВведите программу (END на отдельной строке — завершить ввод кода):");
            var sb = new StringBuilder();
            string line;
            while ((line = Console.ReadLine()) != null && line.Trim() != "END")
                sb.AppendLine(line);

            Console.WriteLine("\nВведите входные данные (каждое число на новой строке, пустая строка — запуск):");
            var inputList = new List<string>();
            while ((line = Console.ReadLine()) != null && line.Trim() != "")
            {
                foreach (var part in line.Trim().Split(' ',
                    StringSplitOptions.RemoveEmptyEntries))
                    inputList.Add(part);
            }

            if (inputList.Count > 0)
                RunProgram(sb.ToString(), inputs: inputList.ToArray(), interactive: true);
            else
                RunProgram(sb.ToString(), interactive: true);
        }

        static void RunProgram(
            string source,
            string[] inputs = null,
            bool interactive = false,
            bool expectError = false)
        {
            try
            {
                var lexer = new Lexer(source);
                var tokens = lexer.Tokenize();

                var parser = new Parser(tokens);
                parser.Parse();

                if (!expectError && !interactive)
                    Interpreter.PrintOps(parser.Ops);

                var interp = new Interpreter(parser.Ops, parser.LabelAliases);

                int inputIdx = 0;
                if (inputs != null)
                {
                    interp.ReadLine = () =>
                    {
                        if (inputIdx >= inputs.Length)
                            throw new RuntimeException("Закончились входные данные");
                        string v = inputs[inputIdx++];
                        Console.WriteLine($"  [ввод] {v}");
                        return v;
                    };
                }

                Console.WriteLine("--- Вывод программы ---");
                interp.Run();

                if (expectError)
                    Console.WriteLine("  [ВНИМАНИЕ: ошибка ожидалась, но программа завершилась без ошибок]");
                else
                    Console.WriteLine("--- Выполнение завершено ---");
            }
            catch (LexerException ex)
            {
                if (expectError)
                    Console.WriteLine($" Лексическая ошибка | {ex.Message}");
                else
                    Console.WriteLine($"{ex.Message}");
            }
            catch (ParseException ex)
            {
                if (expectError)
                    Console.WriteLine($" Синтаксическая ошибка | {ex.Message}");
                else
                    Console.WriteLine($" {ex.Message}");
            }
            catch (RuntimeException ex)
            {
                if (expectError)
                    Console.WriteLine($" Ошибка выполнения | {ex.Message}");
                else
                    Console.WriteLine($" {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Неожиданная ошибка: {ex.Message}");
            }
        }
    }
}
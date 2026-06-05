using System;
using System.Collections.Generic;

namespace Translator
{
    public class Parser
    {
        private readonly List<Token> _tokens;
        private int _pos;
        private int _labelCounter;

        private string _currentArray;
        private int _currentIndex;

        public List<Atom> Ops { get; } = new List<Atom>();

        public Dictionary<int, int> LabelAliases { get; } = new();

        public Parser(List<Token> tokens) { _tokens = tokens; }

        private Token Cur => _tokens[_pos];
        private Token Peek(int offset = 0) => _tokens[Math.Min(_pos + offset, _tokens.Count - 1)];

        private Token Consume()
        {
            var t = _tokens[_pos];
            _pos++;
            return t;
        }

        private Token Expect(TokenType tt)
        {
            if (Cur.Type != tt)
                throw new ParseException(
                    $"Ожидалось '{tt}', получено '{Cur.Type}' (\"{Cur.Value}\")",
                    Cur.Line, Cur.Col);
            return Consume();
        }

        private int NewLabel() => _labelCounter++;

        private void Emit(Atom a) => Ops.Add(a);

        public void Parse()
        {
            ParseStatementList();
            Expect(TokenType.EOF);
        }

        private void ParseStatementList()
        {
            while (IsStatementStart())
                ParseStatement();
        }

        private bool IsStatementStart() =>
            Cur.Type == TokenType.ID ||
            Cur.Type == TokenType.INPUT ||
            Cur.Type == TokenType.PRINT ||
            Cur.Type == TokenType.IF ||
            Cur.Type == TokenType.WHILE ||
            Cur.Type == TokenType.ARRAY;

        private void ParseStatement()
        {
            switch (Cur.Type)
            {
                case TokenType.ID: ParseAssignment(); break;
                case TokenType.INPUT: ParseInput(); break;
                case TokenType.PRINT: ParsePrint(); break;
                case TokenType.IF: ParseIf(); break;
                case TokenType.WHILE: ParseWhile(); break;
                case TokenType.ARRAY: ParseArrayDeclaration(); break;
                default:
                    throw new ParseException(
                        $"Неожиданный токен '{Cur.Value}'", Cur.Line, Cur.Col);
            }
        }

        private void ParseAssignment()
        {
            var id = Expect(TokenType.ID);
            Emit(Atom.Var(id.Value));
            ParseH();
            Expect(TokenType.ASSIGN);
            ParseExpression();
            Expect(TokenType.SEMICOLON);
            Emit(Atom.Cmd(CmdCode.ASSIGN));
        }

        private void ParseH()
        {
            if (Cur.Type == TokenType.LBRACKET)
            {
                Consume();
                ParseExpression();
                Expect(TokenType.RBRACKET);
                Emit(Atom.Cmd(CmdCode.INDEX));
            }
        }

        private void ParseInput()
        {
            Expect(TokenType.INPUT);
            var id = Expect(TokenType.ID);
            Emit(Atom.Var(id.Value));
            ParseH();
            Expect(TokenType.SEMICOLON);
            Emit(Atom.Cmd(CmdCode.READ));
        }

        private void ParsePrint()
        {
            Expect(TokenType.PRINT);
            ParseExpression();
            Expect(TokenType.SEMICOLON);
            Emit(Atom.Cmd(CmdCode.WRITE));
        }

        // ════════════════════════════════════════════════════════════════════
        //  if_statement → IF condition LBRACE statement_list RBRACE else_part
        //
        //  ОПС:
        //    <условие>
        //    JF  refElse       ← операнд: ссылка на else/конец
        //    <then-ветка>
        //    J   refEnd        ← операнд: ссылка на конец if
        //    posElse:          ← реальная позиция else (или конца if без else)
        //    <else-ветка>
        //    posEnd:           ← реальная позиция конца if
        //
        //  Алиасы: refElse → posElse,  refEnd → posEnd
        // ════════════════════════════════════════════════════════════════════
        private void ParseIf()
        {
            Expect(TokenType.IF);
            ParseCondition();

            int refElse = NewLabel(), posElse = NewLabel();
            int refEnd = NewLabel(), posEnd = NewLabel();

            Emit(Atom.Cmd(CmdCode.JF));
            Emit(Atom.Label(refElse));         // операнд JF

            Expect(TokenType.LBRACE);
            ParseStatementList();
            Expect(TokenType.RBRACE);

            Emit(Atom.Cmd(CmdCode.J));
            Emit(Atom.Label(refEnd));          // операнд J

            Emit(Atom.Label(posElse));         // реальная позиция else

            if (Cur.Type == TokenType.ELSE)
            {
                Consume();
                Expect(TokenType.LBRACE);
                ParseStatementList();
                Expect(TokenType.RBRACE);
            }

            Emit(Atom.Label(posEnd));          // реальная позиция конца if

            LabelAliases[refElse] = posElse;
            LabelAliases[refEnd] = posEnd;
        }

       
        //  while_statement → WHILE condition LBRACE statement_list RBRACE
        //
        //  ОПС:
        //    posLoop:          ← реальная позиция начала цикла
        //    <условие>
        //    JF  refExit       ← операнд: ссылка на выход
        //    <тело>
        //    J   refLoop       ← операнд: ссылка на начало
        //    posExit:          ← реальная позиция после цикла
        //
        //  Алиасы: refLoop → posLoop,  refExit → posExit
     
        private void ParseWhile()
        {
            Expect(TokenType.WHILE);

            int posLoop = NewLabel(), refLoop = NewLabel();
            int posExit = NewLabel(), refExit = NewLabel();

            Emit(Atom.Label(posLoop));         // реальная позиция начала

            ParseCondition();

            Emit(Atom.Cmd(CmdCode.JF));
            Emit(Atom.Label(refExit));         // операнд JF

            Expect(TokenType.LBRACE);
            ParseStatementList();
            Expect(TokenType.RBRACE);

            Emit(Atom.Cmd(CmdCode.J));
            Emit(Atom.Label(refLoop));         // операнд J

            Emit(Atom.Label(posExit));         // реальная позиция после цикла

            LabelAliases[refLoop] = posLoop;
            LabelAliases[refExit] = posExit;
        }

        private void ParseArrayDeclaration()
        {
            Expect(TokenType.ARRAY);
            var id = Expect(TokenType.ID);
            Expect(TokenType.LBRACKET);
            Emit(Atom.Var(id.Value));
            ParseExpression();
            Expect(TokenType.RBRACKET);
            Emit(Atom.Cmd(CmdCode.ALLOC));

            if (Cur.Type == TokenType.ASSIGN)
            {
                Consume();
                _currentArray = id.Value;
                _currentIndex = 0;
                ParseArrayLiteral();
                _currentArray = null;
            }
            Expect(TokenType.SEMICOLON);
        }

        private void ParseArrayLiteral()
        {
            Expect(TokenType.LBRACKET);
            ParseElementList();
            Expect(TokenType.RBRACKET);
        }

        private void ParseElementList()
        {
            EmitArrayElement();
            while (Cur.Type == TokenType.COMMA)
            {
                Consume();
                EmitArrayElement();
            }
        }

        private void EmitArrayElement()
        {
            Emit(Atom.Var(_currentArray));
            Emit(Atom.Const(_currentIndex));
            Emit(Atom.Cmd(CmdCode.INDEX));
            ParseExpression();
            Emit(Atom.Cmd(CmdCode.ASSIGN));
            _currentIndex++;
        }

        private void ParseCondition()
        {
            ParseExpression();
            CmdCode op = ParseCompOp();
            ParseExpression();
            Emit(Atom.Cmd(op));
        }

        private CmdCode ParseCompOp()
        {
            TokenType tt = Cur.Type;
            if (tt != TokenType.LWR && tt != TokenType.BGR &&
                tt != TokenType.LWRE && tt != TokenType.BGRE &&
                tt != TokenType.EQ && tt != TokenType.NE)
                throw new ParseException(
                    $"Ожидался оператор сравнения, получено '{Cur.Value}'",
                    Cur.Line, Cur.Col);

            Consume();

            return tt switch
            {
                TokenType.LWR => CmdCode.LWR,
                TokenType.BGR => CmdCode.BGR,
                TokenType.LWRE => CmdCode.LWRE,
                TokenType.BGRE => CmdCode.BGRE,
                TokenType.EQ => CmdCode.EQ,
                TokenType.NE => CmdCode.NE,
                _ => throw new ParseException(
                    $"Ожидался оператор сравнения, получено '{Cur.Value}'",
                    Cur.Line, Cur.Col)
            };
        }

        private void ParseExpression()
        {
            ParseTerm();
            ParseU();
        }

        private void ParseU()
        {
            while (Cur.Type == TokenType.PLUS || Cur.Type == TokenType.MINUS)
            {
                bool isPlus = Cur.Type == TokenType.PLUS;
                Consume();
                ParseTerm();
                Emit(Atom.Cmd(isPlus ? CmdCode.ADD : CmdCode.SUB));
            }
        }

        private void ParseTerm()
        {
            ParseFactor();
            ParseV();
        }

        private void ParseV()
        {
            while (Cur.Type == TokenType.MUL || Cur.Type == TokenType.DIV)
            {
                bool isMul = Cur.Type == TokenType.MUL;
                Consume();
                ParseFactor();
                Emit(Atom.Cmd(isMul ? CmdCode.MUL : CmdCode.DIV));
            }
        }

        private void ParseFactor()
        {
            ParsePrimary();
            ParseW();
        }

        private void ParseW()
        {
            if (Cur.Type == TokenType.POW)
            {
                Consume();
                ParsePrimary();
                ParseW();
                Emit(Atom.Cmd(CmdCode.POW));
            }
        }

        private void ParsePrimary()
        {
            switch (Cur.Type)
            {
                case TokenType.NUMBER:
                    var num = Consume();
                    Emit(Atom.Const(double.Parse(num.Value,
                        System.Globalization.CultureInfo.InvariantCulture)));
                    break;

                case TokenType.STRING:
                    var str = Consume();
                    Emit(Atom.Const(str.Value));
                    break;

                case TokenType.ID:
                    var id = Consume();
                    Emit(Atom.Var(id.Value));
                    ParseH();
                    break;

                case TokenType.LPAREN:
                    Consume();
                    ParseExpression();
                    Expect(TokenType.RPAREN);
                    break;

                case TokenType.SQRT:
                    Consume();
                    Expect(TokenType.LPAREN);
                    ParseExpression();
                    Expect(TokenType.RPAREN);
                    Emit(Atom.Cmd(CmdCode.SQRT));
                    break;

                case TokenType.MINUS:
                    Consume();
                    Emit(Atom.Const(0.0));
                    ParsePrimary();
                    Emit(Atom.Cmd(CmdCode.SUB));
                    break;

                default:
                    throw new ParseException(
                        $"Ожидался операнд, получено '{Cur.Value}'",
                        Cur.Line, Cur.Col);
            }
        }
    }
}
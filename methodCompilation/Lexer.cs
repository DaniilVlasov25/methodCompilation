using System;
using System.Collections.Generic;
using System.Text;

namespace Translator
{
    // ипы лексем (номера совпадают с таблицей в ТЗ) 
    public enum TokenType
    {
        ID = 1, NUMBER = 2,
        PLUS = 3, MINUS = 4, MUL = 5, DIV = 6, POW = 7,
        ASSIGN = 8, SEMICOLON = 9,
        LPAREN = 10, RPAREN = 11,
        LBRACKET = 12, RBRACKET = 13,
        LBRACE = 14, RBRACE = 15,
        COMMA = 16,
        LWR = 17, BGR = 18, LWRE = 19, BGRE = 20,
        EQ = 21, NE = 22,
        IF = 23, ELSE = 24, WHILE = 25,
        INPUT = 26, PRINT = 27, ARRAY = 28,
        STRING = 29, SQRT = 30,
        EOF = 31
    }

    public class Token
    {
        public TokenType Type;
        public string    Value;
        public int       Line;
        public int       Col;

        public Token(TokenType t, string v, int line, int col)
        { Type = t; Value = v; Line = line; Col = col; }

        public override string ToString() => $"[{Type} \"{Value}\" L{Line}:C{Col}]";
    }

    //Состояния автомата 
    enum LexState { S, I, N, F, A, C, E, H, Q }

    public class LexerException : Exception
    {
        public int Line, Col;
        public LexerException(string msg, int line, int col)
            : base($"Лексическая ошибка (строка {line}, символ {col}): {msg}")
        { Line = line; Col = col; }
    }

    // 
    public class Lexer
    {
        private readonly string _src;
        private int    _pos;
        private int    _line = 1;
        private int    _col  = 1;

        // Таблица ключевых слов
        private static readonly Dictionary<string, TokenType> Keywords =
            new Dictionary<string, TokenType>(StringComparer.Ordinal)
        {
            {"if",    TokenType.IF},    {"else",  TokenType.ELSE},
            {"while", TokenType.WHILE}, {"input", TokenType.INPUT},
            {"print", TokenType.PRINT}, {"array", TokenType.ARRAY},
            {"sqrt",  TokenType.SQRT},
        };

        public Lexer(string source) { _src = source; }

        //  Вспомогательные методы чтения символов 
        private char Peek(int offset = 0)
        {
            int i = _pos + offset;
            return i < _src.Length ? _src[i] : '\0';
        }

        private char Read()
        {
            char c = _src[_pos++];
            if (c == '\n') { _line++; _col = 1; } else { _col++; }
            return c;
        }

        private void PutBack()
        {
            _pos--;
            // Корректируем позицию назад
            if (_pos > 0 && _src[_pos] == '\n')
            { _line--; _col = GetColAtPos(_pos); }
            else
            { _col--; }
        }

        private int GetColAtPos(int pos)
        {
            int col = 1;
            for (int i = pos - 1; i >= 0 && _src[i] != '\n'; i--) col++;
            return col;
        }

        // конечный автомат 
        public List<Token> Tokenize()
        {
            var tokens = new List<Token>();
            Token tok;
            do
            {
                tok = NextToken();
                tokens.Add(tok);
            } while (tok.Type != TokenType.EOF);
            return tokens;
        }

        public Token NextToken()
        {
            var    buf   = new StringBuilder();
            LexState st  = LexState.S;
            int    tokLine = _line, tokCol = _col;

            while (true)
            {
                // Определяем «нет больше символов»
                bool isEof = _pos >= _src.Length;
                char c     = isEof ? '\0' : Peek();

                switch (st)
                {
                    //  S: Стартовое состояние 
                    case LexState.S:
                        if (isEof)
                        {
                            return new Token(TokenType.EOF, "┴", _line, _col);
                        }
                        Read(); // потребляем c
                        tokLine = _line; tokCol = _col - 1;

                        if (IsLetter(c))      { buf.Append(c); st = LexState.I; }
                        else if (IsDigit(c))  { buf.Append(c); st = LexState.N; }
                        else if (IsSpace(c))  { /* пропустить */ }
                        else if (c == '"')    { buf.Append(c); st = LexState.Q; }
                        else if (c == '=')    { buf.Append(c); st = LexState.A; }
                        else if (c == '!')    { buf.Append(c); st = LexState.C; }
                        else if (c == '<')    { buf.Append(c); st = LexState.E; }
                        else if (c == '>')    { buf.Append(c); st = LexState.H; }
                        else if (IsSingleOp(c))
                        {
                            buf.Append(c);
                            return MakeSingleToken(c, buf.ToString(), tokLine, tokCol);
                        }
                        else
                        {
                            throw new LexerException($"Недопустимый символ '{c}'", tokLine, tokCol);
                        }
                        break;

                    //  I: Идентификатор 
                    case LexState.I:
                        if (!isEof && (IsLetter(c) || IsDigit(c)))
                        { Read(); buf.Append(c); }
                        else
                        {
                            // Z* — возврат без накопления, определяем тип
                            string word = buf.ToString();
                            if (Keywords.TryGetValue(word, out TokenType kw))
                                return new Token(kw, word, tokLine, tokCol);
                            return new Token(TokenType.ID, word, tokLine, tokCol);
                        }
                        break;

                    //  N: Целая часть числа 
                    case LexState.N:
                        if (!isEof && IsDigit(c))
                        { Read(); buf.Append(c); }
                        else if (!isEof && c == '.')
                        { Read(); buf.Append(c); st = LexState.F; }
                        else
                        { return new Token(TokenType.NUMBER, buf.ToString(), tokLine, tokCol); }
                        break;

                    //  F: Дробная часть числа 
                    case LexState.F:
                        if (!isEof && IsDigit(c))
                        { Read(); buf.Append(c); }
                        else
                        { return new Token(TokenType.NUMBER, buf.ToString(), tokLine, tokCol); }
                        break;

                    //  A: После = 
                    case LexState.A:
                        if (!isEof && c == '=')
                        { Read(); buf.Append(c); return new Token(TokenType.EQ, "==", tokLine, tokCol); }
                        else
                        { return new Token(TokenType.ASSIGN, "=", tokLine, tokCol); }

                    //  C: После ! 
                    case LexState.C:
                        if (!isEof && c == '=')
                        { Read(); buf.Append(c); return new Token(TokenType.NE, "!=", tokLine, tokCol); }
                        else
                        { throw new LexerException("Ожидалось '=' после '!'", tokLine, tokCol); }

                    // ── E: После < 
                    case LexState.E:
                        if (!isEof && c == '=')
                        { Read(); buf.Append(c); return new Token(TokenType.LWRE, "<=", tokLine, tokCol); }
                        else
                        { return new Token(TokenType.LWR, "<", tokLine, tokCol); }

                    //  H: После > 
                    case LexState.H:
                        if (!isEof && c == '=')
                        { Read(); buf.Append(c); return new Token(TokenType.BGRE, ">=", tokLine, tokCol); }
                        else
                        { return new Token(TokenType.BGR, ">", tokLine, tokCol); }

                    //  Q: Строковый литерал 
                    case LexState.Q:
                        if (isEof)
                            throw new LexerException("Строка не закрыта — неожиданный конец файла", tokLine, tokCol);
                        Read();
                        if (c == '"')
                        {
                            // убираем внешние кавычки из буфера
                            string raw = buf.ToString(); // первый символ — открывающая "
                            string content = raw.Length > 0 ? raw.Substring(1) : "";
                            return new Token(TokenType.STRING, content, tokLine, tokCol);
                        }
                        buf.Append(c);
                        break;
                }
            }
        }

        //  Вспомогательные классификаторы 
        private static bool IsLetter(char c) =>
            (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_';

        private static bool IsDigit(char c) => c >= '0' && c <= '9';

        private static bool IsSpace(char c) =>
            c == ' ' || c == '\t' || c == '\r' || c == '\n';

        private static bool IsSingleOp(char c) =>
            "+-*/^()[];,{}".IndexOf(c) >= 0;

        private static Token MakeSingleToken(char c, string val, int line, int col)
        {
            TokenType t = c switch
            {
                '+' => TokenType.PLUS,   '-' => TokenType.MINUS,
                '*' => TokenType.MUL,    '/' => TokenType.DIV,
                '^' => TokenType.POW,    '(' => TokenType.LPAREN,
                ')' => TokenType.RPAREN, '[' => TokenType.LBRACKET,
                ']' => TokenType.RBRACKET, ';' => TokenType.SEMICOLON,
                ',' => TokenType.COMMA,  '{' => TokenType.LBRACE,
                '}' => TokenType.RBRACE,
                _ => throw new Exception($"Неизвестный односимвольный оператор '{c}'")
            };
            return new Token(t, val, line, col);
        }
    }
}

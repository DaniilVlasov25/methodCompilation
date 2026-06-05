# Методы компиляции

## 1) Список лексем с номерами лексем

| № | Название лексемы | Пример | Описание |
| --- | --- | --- | --- |
| 1 | ID | a, abc, x1 | Идентификатор (переменная или массив) |
| 2 | NUMBER | 123, 12.34 | Число (целое или вещественное) |
| 3 | PLUS | + | Сложение |
| 4 | MINUS | - | Вычитание |
| 5 | MUL | * | Умножение |
| 6 | DIV | / | Деление |
| 7 | POW | ^ | Возведения в квадрат / степень |
| 8 | ASSIGN | = | Присваивания |
| 9 | SEMICOLON | ; | Точка с запятой |
| 10 | LPAREN | ( | Левая круглая скобка |
| 11 | RPAREN | ) | Правая круглая скобка |
| 12 | LBRACKET | [ | Левая квадратная скобка |
| 13 | RBRACKET | ] | Правая квадратная скобка |
| 14 | LBRACE | { | Левая фигурная скобка |
| 15 | RBRACE | } | Правая фигурная скобка |
| 16 | COMMA | , | Запятая, разделитель элементов в массиве |
| 17 | LWR | < | Меньше |
| 18 | BGR | > | Больше |
| 19 | LWRE | <= | Меньше или равно |
| 20 | BGRE | >= | Больше или равно |
| 21 | EQ | == | Равно |
| 22 | NE | != | Не равно |
| 23 | IF | if | Ключевое слово if |
| 24 | ELSE | else | Ключевое слово else |
| 25 | WHILE | while | Ключевое слово while |
| 26 | INPUT | input | Ввод данных |
| 27 | PRINT | print | Вывод данных |
| 28 | ARRAY | array | Объявление массива |
| 29 | STRING | "Hello", "x = " | Строковый литерал |
| 30 | SQRT | sqrt | Функция вычисления квадратного корня |
| 31 | EOF | ┴ | Конец ввода |

### Классы входных символов

- `<б>` — Буква: a–z, A–Z
- `<ц>` — Цифра: 0–9
- `.` — Точка
- `<пр>` — Пробельные символы (пробел, табуляция, перевод строки)
- `^` — Знак возведения в степень
- `+ - * / ( ) [ ] ;` — Одиночные разделители и знаки операций
- `= ! < >` — Знаки, требующие проверки следующего символа
- `<">` — Кавычка: `"`
- `┴` — Конец ввода (EOF)
- `other` — Все остальные символы (ошибка)

### Состояния автомата

- **S** — Старт
- **I** — Идентификатор / Ключевое слово
- **N** — Число (целая часть)
- **F** — Число (дробная часть после точки)
- **A** — Проверка после `=` (одиночный `=` или `==`)
- **Q** — Чтение содержимого строкового литерала в кавычках
- **C** — Проверка после `!` (ожидание `=` для `!=`)
- **E** — Проверка после `<` (одиночный `<` или `<=`)
- **H** — Проверка после `>` (одиночный `>` или `>=`)
- **Z** — Финальное состояние (допуск лексемы)
- **Z\*** — Финальное состояние с возвратом одного символа назад в поток (i = i - 1)
- **ERR** — Ошибка лексического анализа

### Матрица переходов

| Входной символ (Строка) | S (Старт) | I (Имя) | N (Целое) | Q (Кавычка) | F (Дробь) | A (=) | C (!) | E (<) | H (>) |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `<б>` (Буква) | I | I | ERR | Q | ERR | Z* | ERR | Z* | Z* |
| `<ц>` (Цифра) | N | I | N | Q | F | Z* | ERR | Z* | Z* |
| `.` (Точка) | ERR | Z* | F | Q | ERR | Z* | ERR | Z* | Z* |
| `<">` | Q | Z* | Z* | Z | Z* | Z* | Z* | Z* | Z* |
| `<пр>` (Пробел) | S | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `+` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `-` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `*` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `/` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `^` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `,` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `(` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `)` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `[` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `]` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `{` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `}` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `;` | Z | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `=` | A | Z* | Z* | Q | Z* | Z (==) | Z (!=) | Z (<=) | Z (>=) |
| `!` | C | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `<` | E | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `>` | H | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |
| `┴` (EOF) | Z | Z* | Z* | ERR | Z* | Z* | ERR | Z* | Z* |
| `other` | ERR | Z* | Z* | Q | Z* | Z* | ERR | Z* | Z* |

### Семантические программы лексического автомата

- **0 (Нет действия)** — Просто переход в новое состояние.
- **1 (Накопить символ)** — Добавить текущий символ к буферу лексемы.
- **2 (Накопить и вернуть)** — Добавить символ к буферу, зафиксировать лексему и передать её синтаксическому анализатору.
- **3 (Вернуть без накопления)** — Вернуть текущий символ во входной поток. Зафиксировать лексему из буфера.
- **4 (Определить тип: ID или КС)** — Проверить буфер по таблице ключевых слов (if, while, input, print, else, sqrt). Если найдено — вернуть её номер (20–25), иначе вернуть ID (1).
- **5 (Зафиксировать NUMBER)** — Буфер содержит число — вернуть лексему NUMBER (2).
- **6 (Ошибка)** — Выдать сообщение о лексической ошибке.
- **7 (Пропустить пробел)** — Буфер не трогать. Если символ `\n` — увеличить счётчик строк.
- **8 (Зафиксировать STRING)** — Исключить из буфера внешние кавычки и вернуть лексему STRING.

| Из состояния | Вход | В состояние | Сем. программа | Смысл операции |
| --- | --- | --- | --- | --- |
| S | `<б>` | I | 1 | Начало идентификатора или ключевого слова — накопить символ |
| S | `<ц>` | N | 1 | Начало числа — накопить символ |
| S | `<пр>` | S | 7 | Пропустить пробел / перевод строки |
| S | `+ - * / ^ ( ) [ ] ; , {}` | Z | 2 | Односимвольная лексема — накопить и вернуть |
| S | `=` | A | 1 | Начало `=` или `==` — накопить |
| S | `!` | C | 1 | Начало `!=` — накопить |
| S | `<` | E | 1 | Начало `<` или `<=` — накопить |
| S | `>` | H | 1 | Начало `>` или `>=` — накопить |
| S | `"` | Q | 1 | Начало строки — накопить |
| I | `<б> <ц>` | I | 1 | Продолжение идентификатора — накопить |
| I | любой другой | Z* | 3 + 4 | Конец идентификатора — вернуть символ, определить тип (ID или ключевое слово) |
| N | `<ц>` | N | 1 | Продолжение целого числа — накопить |
| N | `.` | F | 1 | Встретили точку — начало дробной части числа, накопить |
| N | любой другой | Z* | 3 + 5 | Конец целого числа — вернуть символ, зафиксировать NUMBER |
| F | `<ц>` | F | 1 | Продолжение дробной части — накопить |
| F | любой другой | Z* | 3 + 5 | Конец вещественного числа — вернуть символ, зафиксировать NUMBER |
| A | `=` | Z | 2 | `= + =` → лексема `==` (EQ) — накопить и вернуть |
| A | другой | Z* | 3 | Просто `=` → лексема ASSIGN — вернуть символ, зафиксировать лексему |
| C | `=` | Z | 2 | `! + =` → лексема `!=` (NE) — накопить и вернуть |
| C | другой | ERR | 6 | Одиночный `!` без `=` — ошибка лексического анализа |
| E | `=` | Z | 2 | `< + =` → лексема `<=` (LWRE) — накопить и вернуть |
| E | другой | Z* | 3 | Просто `<` → лексема LWR — вернуть символ, зафиксировать лексему |
| H | `=` | Z | 2 | `> + =` → лексема `>=` (BGRE) — накопить и вернуть |
| H | другой | Z* | 3 | Просто `>` → лексема BGR — вернуть символ, зафиксировать лексему |
| Q | любой другой (кроме `"` и `┴`) | Q | 1 | Продолжение строки — накопить символ |
| Q | `"` | Z | 2 | Конец строки — пропустить закрывающую кавычку и зафиксировать STRING |
| Q | `┴` | ERR | 6 | Строка не закрыта — ошибка |

---

## 2) КС-грамматика языка, в которой лексемы суть терминалы

**Программа:**
```
program -> statement_list
```

**Список операторов:**
```
statement_list -> statement statement_list | ε
```

**Оператор:**
```
statement -> assignment | if_statement | while_statement | input_statement | write_statement | array_declaration
```

**Присваивание:**
```
assignment -> variable ASSIGN expression SEMICOLON
```

**Переменная (или элемент массива):**
```
variable -> ID | ID LBRACKET expression RBRACKET
```

**Объявление массива:**
```
array_declaration -> ARRAY ID LBRACKET expression RBRACKET SEMICOLON
                   | ARRAY ID LBRACKET expression RBRACKET ASSIGN array_literal SEMICOLON

array_literal -> LBRACKET element_list RBRACKET

element_list -> expression COMMA element_list | expression | ε
```

**Условный оператор:**
```
if_statement -> IF condition LBRACE statement_list RBRACE else_part

else_part -> ELSE LBRACE statement_list RBRACE | ε
```

**Оператор цикла:**
```
while_statement -> WHILE condition LBRACE statement_list RBRACE
```

**Оператор ввода:**
```
input_statement -> INPUT variable SEMICOLON
```

**Оператор вывода:**
```
write_statement -> PRINT expression SEMICOLON
```

**Условие:**
```
condition -> expression comp_op expression
```

**Операции сравнения:**
```
comp_op -> LWR | BGR | LWRE | BGRE | EQ | NE
```

**Выражение (низший приоритет: +, -):**
```
expression -> expression PLUS term | expression MINUS term | term
```

**Терм (средний приоритет: *, /):**
```
term -> term MUL factor | term DIV factor | factor
```

**Множитель (высокий приоритет: ^):**
```
factor -> factor POW primary | primary
```

**Первичное выражение (функции, скобки, операнды):**
```
primary -> NUMBER | variable | STRING | LPAREN expression RPAREN
         | SQRT LPAREN expression RPAREN | MINUS primary
```

---

## 3) КС-грамматика языка, преобразованная в нестрогую нормальную форму Грейбах

**Программа (program):**
```
program -> ID H ASSIGN expression SEMICOLON statement_list
program -> INPUT ID H SEMICOLON statement_list
program -> PRINT expression SEMICOLON statement_list
program -> IF condition LBRACE statement_list RBRACE else_part statement_list
program -> WHILE condition LBRACE statement_list RBRACE statement_list
program -> ARRAY ID LBRACKET expression RBRACKET SEMICOLON statement_list
program -> ARRAY ID LBRACKET expression RBRACKET ASSIGN array_literal SEMICOLON statement_list
```

**Список операторов:**
```
statement_list -> ID H ASSIGN expression SEMICOLON statement_list
statement_list -> INPUT ID H SEMICOLON statement_list
statement_list -> PRINT expression SEMICOLON statement_list
statement_list -> IF condition LBRACE statement_list1 RBRACE else_part statement_list2 | ε
statement_list -> WHILE condition LBRACE statement_list RBRACE statement_list | ε
statement_list -> ARRAY ID LBRACKET expression RBRACKET SEMICOLON statement_list
statement_list -> ARRAY ID LBRACKET expression RBRACKET ASSIGN array_literal SEMICOLON statement_list
statement_list -> ε
```

**Условный переход:**
```
else_part -> ELSE LBRACE statement_list RBRACE | ε
```

**Переменная и хвост массива:**
```
variable -> ID H
H -> LBRACKET expression RBRACKET | ε
```

**Условие:**
```
condition -> expression comp_op expression
```

**Операции сравнения:**
```
comp_op -> LWR | BGR | LWRE | BGRE | EQ | NE
```

**Выражение:**
```
expression -> NUMBER W V U
expression -> ID H W V U
expression -> STRING W V U
expression -> LPAREN expression RPAREN W V U
expression -> SQRT LPAREN expression RPAREN W V U
```

**Математические хвосты:**
```
U -> PLUS term U | MINUS term U | ε
V -> MUL factor V | DIV factor V | ε
W -> POW primary W | ε
```

**Терм:**
```
term -> NUMBER W V
term -> ID H W V
term -> STRING W V
term -> LPAREN expression RPAREN W V
term -> SQRT LPAREN expression RPAREN W V
```

**Множитель:**
```
factor -> NUMBER W
factor -> ID H W
factor -> STRING W
factor -> LPAREN expression RPAREN W
factor -> SQRT LPAREN expression RPAREN W
```

**Первичное выражение:**
```
primary -> NUMBER
primary -> ID H
primary -> STRING
primary -> LPAREN expression RPAREN
primary -> SQRT LPAREN expression RPAREN
```

---

## 4) Семантические действия для генерации ОПС

**Обозначения:**

- **□** — пустое действие (ничего не генерировать)
- **v** — имя/адрес переменной (ID)
- **k** — числовая константа (NUMBER)
- **s** — строковая константа (STRING)
- **i** — индексация одномерного массива
- **r** — чтение данных (INPUT → r)
- **w** — вывод данных (PRINT → w)
- **jf** — условный переход по лжи, **j** — безусловный переход, **m** — метка
- **^** и **sqrt** добавлены в систему атомов
- **alloc** — выделить память под массив (объявление массива)

| Правило КС-грамматики (НФГ) | Семантические действия (генерация ОПС) |
| --- | --- |
| **Программа и списки операторов** | |
| `program → ID H ASSIGN expression SEMICOLON statement_list` | Записать v(ID), сгенерировать H, сгенерировать expression, записать =, сгенерировать statement_list |
| `program → INPUT ID H SEMICOLON statement_list` | Записать v(ID), сгенерировать H, записать r, сгенерировать statement_list |
| `program → PRINT expression SEMICOLON statement_list` | Сгенерировать expression, записать w, сгенерировать statement_list |
| `program → IF condition LBRACE statement_list RBRACE else_part statement_list1` | Сгенерировать condition, jf m1, сгенерировать statement_list, j m2, m1, сгенерировать else_part, m2, сгенерировать statement_list1 |
| `program → WHILE condition LBRACE statement_list RBRACE statement_list1` | m1, сгенерировать condition, jf m2, сгенерировать statement_list, j m1, m2, сгенерировать statement_list1 |
| `program → ARRAY ID LBRACKET expression RBRACKET SEMICOLON statement_list` | Записать v(ID), сгенерировать expression, записать alloc, сгенерировать statement_list |
| `program → ARRAY ID LBRACKET expression RBRACKET ASSIGN array_literal SEMICOLON statement_list` | Записать v(ID), сгенерировать expression, записать alloc, сгенерировать array_literal для v(ID), сгенерировать statement_list |
| `statement_list → ID H ASSIGN expression SEMICOLON statement_list1` | Записать v(ID), сгенерировать H, сгенерировать expression, записать =, сгенерировать statement_list1 |
| `statement_list → INPUT ID H SEMICOLON statement_list1` | Записать v(ID), сгенерировать H, записать r, сгенерировать statement_list1 |
| `statement_list → PRINT expression SEMICOLON statement_list1` | Сгенерировать expression, записать w, сгенерировать statement_list1 |
| `statement_list → IF condition LBRACE statement_list1 RBRACE else_part statement_list2` | Сгенерировать condition, jf m1, сгенерировать statement_list, j m2, m1, сгенерировать else_part, m2, сгенерировать statement_list1 |
| `statement_list → WHILE condition LBRACE statement_list1 RBRACE statement_list2` | m1, сгенерировать condition, jf m2, сгенерировать statement_list1, j m1, m2, сгенерировать statement_list2 |
| `statement_list → ARRAY ID LBRACKET expression RBRACKET SEMICOLON statement_list1` | Записать v(ID), сгенерировать expression, записать alloc, сгенерировать statement_list1 |
| `statement_list → ARRAY ID LBRACKET expression RBRACKET ASSIGN array_literal SEMICOLON statement_list1` | Записать v(ID), сгенерировать expression, записать alloc, сгенерировать array_literal для v(ID), сгенерировать statement_list1 |
| `statement_list → ε` | □ |
| **Условные переходы** | |
| `else_part → ELSE LBRACE statement_list RBRACE` | Сгенерировать statement_list |
| `else_part → ε` | □ |
| **Хвост массива** | |
| `array_literal → LBRACKET element_list RBRACKET` | Сгенерировать element_list |
| `element_list → expression COMMA element_list` | Сгенерировать expression, запомнить для текущего индекса, продолжить |
| `element_list → expression` | Сгенерировать expression, записать для текущего индекса |
| `H → LBRACKET expression RBRACKET` | Сгенерировать expression, записать i |
| `H → ε` | □ |
| **Условие и операции сравнения** | |
| `condition → expression comp_op expression1` | Сгенерировать expression, сгенерировать expression1, сгенерировать comp_op |
| `comp_op → LWR` | Записать `<` |
| `comp_op → BGR` | Записать `>` |
| `comp_op → LWRE` | Записать `<=` |
| `comp_op → BGRE` | Записать `>=` |
| `comp_op → EQ` | Записать `==` |
| `comp_op → NE` | Записать `!=` |
| **Выражения и математические хвосты** | |
| `expression → NUMBER W V U` | Записать k(NUMBER), сгенерировать W, сгенерировать V, сгенерировать U |
| `expression → ID H W V U` | Записать v(ID), сгенерировать H, сгенерировать W, сгенерировать V, сгенерировать U |
| `expression → STRING W V U` | Записать s(STRING), сгенерировать W, сгенерировать V, сгенерировать U |
| `expression → LPAREN expression1 RPAREN W V U` | Сгенерировать expression1, сгенерировать W, сгенерировать V, сгенерировать U |
| `expression → SQRT LPAREN expression1 RPAREN W V U` | Сгенерировать expression1, записать sqrt, сгенерировать W, сгенерировать V, сгенерировать U |
| `U → PLUS term U1` | Сгенерировать term, записать +, сгенерировать U1 |
| `U → MINUS term U1` | Сгенерировать term, записать -, сгенерировать U1 |
| `U → ε` | □ |
| `V → MUL factor V1` | Сгенерировать factor, записать *, сгенерировать V1 |
| `V → DIV factor V1` | Сгенерировать factor, записать /, сгенерировать V1 |
| `V → ε` | □ |
| `W → POW primary W1` | Сгенерировать primary, записать ^, сгенерировать W1 |
| `W → ε` | □ |
| **Термы, множители и первичные выражения** | |
| `term → NUMBER W V` | Записать k(NUMBER), сгенерировать W, сгенерировать V |
| `term → ID H W V` | Записать v(ID), сгенерировать H, сгенерировать W, сгенерировать V |
| `term → STRING W V` | Записать s(STRING), сгенерировать W, сгенерировать V |
| `term → LPAREN expression RPAREN W V` | Сгенерировать expression, сгенерировать W, сгенерировать V |
| `term → SQRT LPAREN expression RPAREN W V` | Сгенерировать expression, записать sqrt, сгенерировать W, сгенерировать V |
| `factor → NUMBER W` | Записать k(NUMBER), сгенерировать W |
| `factor → ID H W` | Записать v(ID), сгенерировать H, сгенерировать W |
| `factor → STRING W` | Записать s(STRING), сгенерировать W |
| `factor → LPAREN expression RPAREN W` | Сгенерировать expression, сгенерировать W |
| `factor → SQRT LPAREN expression RPAREN W` | Сгенерировать expression, записать sqrt, сгенерировать W |
| `primary → NUMBER` | Записать k(NUMBER) |
| `primary → ID H` | Записать v(ID), сгенерировать H |
| `primary → STRING` | Записать s(STRING) |
| `primary → LPAREN expression RPAREN` | Сгенерировать expression |
| `primary → SQRT LPAREN expression RPAREN` | Сгенерировать expression, записать sqrt |

---

## 5) Список операций ОПС

Каждая операция является уникальной и обрабатывается интерпретатором как отдельная команда intermediate representation (промежуточного кода).

### Бинарные операции

- **`+` (сложение)**, **`-` (вычитание)**, **`*` (умножение)**, **`/` (деление)**: извлекают из стека два верхних операнда, выполняют соответствующее арифметическое действие и возвращают результат обратно в стек.
- **`^` (возведение в степень)**: извлекает из стека показатель степени, затем основание степени, вычисляет результат и кладёт его в стек.
- **`=` (присваивание)**: извлекает из стека вычисленное значение выражения и целевой адрес переменной (или физический адрес элемента массива), после чего производит запись этого значения в память.
- **`i` (индексация массива)**: извлекает из стека вычисленное значение индекса и базовый адрес массива, рассчитывает физический адрес конкретного элемента в памяти и помещает этот адрес в стек.
- **`<`**, **`>`**, **`<=`**, **`>=`**, **`==`**, **`!=`**: извлекают два операнда из стека, производят логическое сравнение и возвращают в стек 1 (истина) или 0 (ложь).

### Унарные операции

- **`sqrt`**: извлекает из вершины стека один операнд, вычисляет квадратный корень и возвращает результат обратно в стек.
- **`r` (чтение / input)**: извлекает из стека адрес переменной и запрашивает ввод числового значения с консоли, записывая полученные данные в эту ячейку памяти.
- **`w` (вывод / print)**: извлекает из стека верхнее значение (числовой результат или строковую константу STRING) и выводит его на экран.
- **`alloc`**: извлекает размер N и базовый адрес массива; резервирует N ячеек в Mem; записывает размер в ArraySize[имя].

### Операции переходов (управление потоком)

- **`j` (безусловный переход)**: извлекает из текста ОПС имя/адрес метки и переносит указатель выполнения интерпретатора на эту метку.
- **`jf` (условный переход по лжи)**: извлекает из стека логическое значение (результат вычисления условия). Если оно равно 0 (ложь) — осуществляет прыжок по указанной метке. Если 1 (истина) — переход игнорируется, выполнение продолжается линейно.
- **`m` (метка)**: фиксированный маркер в массиве ОПС, указывающий на конкретную команду или начало блока операторов — точка приземления для команд `j` и `jf`.

---

## 6) Формат ОПС и реализация интерпретатора

### 6.1) Формат ОПС

ОПС хранится в виде массива объектов (атомов), каждый из которых имеет тип и значение:

| Тип | Значение |
| --- | --- |
| `⟨CONST, value⟩` | числовое значение или строковое значение (текст литерала STRING) |
| `⟨VAR, name_index⟩` | индекс в таблице имён |
| `⟨CMD, op_code⟩` | код операции |
| `⟨LABEL, pc_index⟩` | позиция в массиве ОПС |

Операнды CONST и VAR помещаются на стек. Операции CMD извлекают аргументы со стека, выполняют действие и кладут результат обратно. Атом LABEL не выполняется — он служит точкой назначения для команд `j` и `jf`; его `pc_index` фиксируется в таблице меток при первом проходе.

**Инвариант команд перехода:** атомы `CMD(j)` и `CMD(jf)` **всегда** сопровождаются непосредственно следующим атомом типа LABEL. Нарушение инварианта является ошибкой генерации и приводит к неопределённому поведению интерпретатора.

### 6.2) Примеры ОПС

**Присваивание с индексацией массива и унарным минусом** — `y = a[x] * 2 + (-5);`
```
VAR(y)  VAR(a)  VAR(x)  CMD(i)  CONST(2)  CMD(*)  CONST(-5)  CMD(+)  CMD(=)
```
`VAR(a)` — база массива, `VAR(x)` — индекс, `CMD(i)` вычисляет физический адрес элемента.

**Цикл while** — `while x < 5 { x = x + 1; }`
```
LABEL(m1) VAR(x) CONST(5) CMD(<) CMD(jf) LABEL(m2) VAR(x) VAR(x) CONST(1) CMD(+) CMD(=) CMD(j) LABEL(m1) LABEL(m2)
```
`CMD(jf)` извлекает условие из стека. Если условие равно 0 (ложь) — переходит на метку из следующего атома LABEL. Если 1 (истина) — пропускает следующий атом и продолжает выполнение (PC = PC + 2).

**Условный оператор** — `if a < b { x = 1; } else { x = 2; }`
```
VAR(a) VAR(b) CMD(<) CMD(jf) LABEL(m1) VAR(x) CONST(1) CMD(=) CMD(j) LABEL(m2) LABEL(m1) VAR(x) CONST(2) CMD(=) LABEL(m2)
```

**Объявление массива** — `array a[5];`
```
VAR(a) CONST(5) CMD(alloc)
```

**Объявление массива с литералом** — `array a[3] = [10, 20, 30];`
```
VAR(a) CONST(3) CMD(alloc)
VAR(a) CONST(0) CMD(i) CONST(10) CMD(=)
VAR(a) CONST(1) CMD(i) CONST(20) CMD(=)
VAR(a) CONST(2) CMD(i) CONST(30) CMD(=)
```

**Динамический массив** — `array a[n];`
```
VAR(a) VAR(n) CMD(alloc)
```

**Вызов sqrt и оператор вывода** — `print sqrt(a + 1);`
```
VAR(a)  CONST(1)  CMD(+)  CMD(sqrt)  CMD(w)
```

**Оператор вывода строкового литерала** — `print "Result:";`
```
CONST("Result: ")  CMD(w)
```

### 6.3) Алгоритм интерпретации (стек-машина)

Интерпретатор использует счётчик команд PC, стек операндов Stack и таблицу памяти переменных Mem.

```
// Первый проход — заполнение таблицы меток
for i = 0 to length(OPS)-1:
    if OPS[i].type == LABEL:
        LabelTable[OPS[i].pc_index] = i

// Основной цикл интерпретации
PC = 0
while PC < length(OPS):
    item = OPS[PC]

    if item.type == CONST or item.type == VAR:
        Stack.push(item.value)
        PC = PC + 1

    else if item.type == LABEL:
        PC = PC + 1

    else if item.type == CMD:

        if item.op_code == j:
            next = OPS[PC + 1]
            if next.type != LABEL:
                RuntimeError("j: ожидается LABEL, получен " + next.type)
            PC = LabelTable[next.pc_index]

        else if item.op_code == jf:
            cond = Stack.pop()
            next = OPS[PC + 1]
            if next.type != LABEL:
                RuntimeError("jf: ожидается LABEL, получен " + next.type)
            if cond == 0:
                PC = LabelTable[next.pc_index]
            else:
                PC = PC + 2

        else if item.op_code == alloc:
            size = Stack.pop()
            base = Stack.pop()
            ArraySize[base] = size
            Mem[base] = allocate(size)
            PC = PC + 1

        else:
            args = Stack.pop(arity(item.op_code))
            result = Execute(item.op_code, args)
            if result != void:
                Stack.push(result)
            PC = PC + 1
```

Функция `arity` возвращает количество аргументов операции: 2 для бинарных (`+`, `-`, `*`, `/`, `^`, `=`, `i`, операций сравнения), 1 для унарных (`sqrt`, `r`, `w`). Операция `=` считывает из стека значение и адрес, записывает значение в `Mem[адрес]` и не возвращает результат на стек.

Операция `i` (индексация) дополнена проверкой границ: если `index >= ArraySize[base]`, интерпретатор выдаёт ошибку времени выполнения «index out of bounds».

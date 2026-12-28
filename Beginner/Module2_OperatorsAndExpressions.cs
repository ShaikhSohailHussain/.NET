// =====================================================================
//  MODULE 2: OPERATORS AND EXPRESSIONS  (for complete beginners)
// =====================================================================
//
//  HOW TO RUN THIS FILE
//    1. Install the .NET SDK: https://dotnet.microsoft.com/download
//    2. In a terminal:   dotnet new console -n Module2
//    3. Replace everything in Module2/Program.cs with this file.
//    4. In the Module2 folder, type:   dotnet run
//
//  WORDS YOU NEED
//    Operator   : a symbol that does a job, such as +  ==  &&
//    Operand    : the value the operator works on. In 5 + 3 they are 5 and 3.
//    Expression : anything that produces a value, such as 5 + 3 or age > 18
//    //         : a comment. The computer ignores it.
// =====================================================================

using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Always write decimals as 3.5 (not 3,5) so output matches.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Lesson01_Arithmetic.Run();
        Lesson02_Comparison.Run();
        Lesson03_Logical.Run();
        Lesson04_Assignment.Run();
        Lesson05_Conditional.Run();
        Lesson06_NullCoalescing.Run();
        Lesson07_NullConditional.Run();
        Lesson08_Precedence.Run();
    }
}

// =====================================================================
// 1. ARITHMETIC OPERATORS (doing maths)
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/arithmetic-operators
//
//   +  add        -  subtract     *  multiply
//   /  divide     %  remainder (what is left over after dividing)
//   ++ add one    -- subtract one
// =====================================================================
class Lesson01_Arithmetic
{
    public static void Run()
    {
        Console.WriteLine("--- 1. Arithmetic ---");

        int a = 17;
        int b = 5;

        Console.WriteLine(a + b);     // 22
        Console.WriteLine(a - b);     // 12
        Console.WriteLine(a * b);     // 85
        Console.WriteLine(a / b);     // 3    (whole numbers drop the rest)
        Console.WriteLine(a % b);     // 2    (17 = 3 x 5, remainder 2)
        Console.WriteLine(17.0 / 5);  // 3.4  (one decimal number is enough)

        // A common use of %: is a number even?
        Console.WriteLine(a % 2 == 0);    // False

        // ++ position matters.
        int n = 10;
        Console.WriteLine(n++);       // 10  (use the value, THEN add one)
        Console.WriteLine(n);         // 11
        Console.WriteLine(++n);       // 12  (add one FIRST, then use it)

        // With text, + joins instead of adding.
        Console.WriteLine("5" + 3);   // 53
    }
}

// =====================================================================
// 2. COMPARISON OPERATORS (asking questions)
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/comparison-operators
//       https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/equality-operators
//
// The answer is always a bool: True or False.
//   ==  equal          !=  not equal
//   >   greater than   <   less than
//   >=  greater/equal  <=  less/equal
// =====================================================================
class Lesson02_Comparison
{
    public static void Run()
    {
        Console.WriteLine("--- 2. Comparison ---");

        int age = 18;
        Console.WriteLine(age == 18);   // True
        Console.WriteLine(age != 18);   // False
        Console.WriteLine(age > 18);    // False
        Console.WriteLine(age >= 18);   // True
        Console.WriteLine(age < 30);    // True
        Console.WriteLine(age <= 17);   // False

        // Text comparison cares about capital letters.
        Console.WriteLine("cat" == "Cat");   // False
        Console.WriteLine(string.Equals("cat", "Cat",
            StringComparison.OrdinalIgnoreCase));   // True
    }
}

// =====================================================================
// 3. LOGICAL OPERATORS (combining yes/no answers)
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/boolean-logical-operators
//
//   &&  AND : True only if BOTH sides are true
//   ||  OR  : True if AT LEAST ONE side is true
//   !   NOT : flips True to False and False to True
//   ^   XOR : True if exactly ONE side is true
// =====================================================================
class Lesson03_Logical
{
    public static void Run()
    {
        Console.WriteLine("--- 3. Logical ---");

        bool hasMoney = true;
        bool shopOpen = false;

        Console.WriteLine(hasMoney && shopOpen);   // False
        Console.WriteLine(hasMoney || shopOpen);   // True
        Console.WriteLine(!shopOpen);              // True
        Console.WriteLine(hasMoney ^ shopOpen);    // True

        // "Short circuit": C# stops as soon as the answer is known.
        // Here x != 0 is False, so the division is never attempted.
        // Without this, dividing by zero would crash the program.
        int x = 0;
        bool safe = x != 0 && 10 / x > 1;
        Console.WriteLine(safe);                   // False
    }
}

// =====================================================================
// 4. ASSIGNMENT OPERATORS (putting values into variables)
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/assignment-operator
//
//   =    store a value
//   +=   add to it          -=  subtract from it
//   *=   multiply it        /=  divide it
//   %=   keep the remainder
// "x += 5" is a short way to write "x = x + 5".
// =====================================================================
class Lesson04_Assignment
{
    public static void Run()
    {
        Console.WriteLine("--- 4. Assignment ---");

        int money = 100;
        money += 50;   Console.WriteLine(money);   // 150
        money -= 30;   Console.WriteLine(money);   // 120
        money *= 2;    Console.WriteLine(money);   // 240
        money /= 4;    Console.WriteLine(money);   // 60
        money %= 7;    Console.WriteLine(money);   // 4

        string word = "Hi";
        word += " there";
        Console.WriteLine(word);                   // Hi there
    }
}

// =====================================================================
// 5. CONDITIONAL OPERATOR  ?:   (also called "ternary")
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/conditional-operator
//
// A one-line if/else that produces a value:
//     question ? valueIfTrue : valueIfFalse
// =====================================================================
class Lesson05_Conditional
{
    public static void Run()
    {
        Console.WriteLine("--- 5. Conditional ?: ---");

        int age = 15;
        string group = age >= 18 ? "Adult" : "Child";
        Console.WriteLine(group);                  // Child

        int items = 1;
        Console.WriteLine($"{items} item{(items == 1 ? "" : "s")}");  // 1 item

        // Tip: if you need several ?: inside each other, use if/else.
    }
}

// =====================================================================
// 6. NULL-COALESCING OPERATOR  ??  and  ??=
// Docs: https://learn.microsoft.com/dotnet/csharp/language-reference/operators/null-coalescing-operator
//
// "null" means "there is no value here".
//   a ?? b    gives a, but if a is null it gives b
//   a ??= b   puts b into a ONLY if a is null
// =====================================================================
class Lesson06_NullCoalescing
{
    public static void Run()
    {
        Console.WriteLine("--- 6. Null-coalescing ---");

        // string? means "a string that is allowed to be null".
        string? nickname = null;
        Console.WriteLine(nickname ?? "Guest");    // Guest
        Console.WriteLine(nickname == null);       // True (?? changed nothing)

        nickname ??= "Sam";                        // null, so store "Sam"
        Console.WriteLine(nickname);               // Sam

        nickname ??= "Alex";                       // not null, so no change
        Console.WriteLine(nickname);               // Sam
    }
}

// =====================================================================
// 7. NULL-CONDITIONAL OPERATOR  ?.  and  ?[]
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/null-operators
//
// Using something that is null crashes the program
// (NullReferenceException). ?. means:
// "continue only if this is not null, otherwise give back null".
// =====================================================================
class Lesson07_NullConditional
{
    public static void Run()
    {
        Console.WriteLine("--- 7. Null-conditional ---");

        string? name = null;
        int? length = name?.Length;         // No crash. length is null.
        Console.WriteLine(length == null);  // True

        // Often used together with ??
        Console.WriteLine(name?.Length ?? 0);      // 0

        name = "Lena";
        Console.WriteLine(name?.Length ?? 0);      // 4

        // ?[] does the same for lists and arrays.
        int[]? scores = null;
        Console.WriteLine(scores?[0] ?? -1);       // -1
    }
}

// =====================================================================
// 8. OPERATOR PRECEDENCE (which part is done first?)
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/#operator-precedence
//
// Simplified order, strongest first:
//   1. ( ) brackets
//   2. !  ++  --  (working on one value)
//   3. *  /  %
//   4. +  -
//   5. <  >  <=  >=
//   6. ==  !=
//   7. &&
//   8. ||
//   9. ??
//  10. ?:
//  11. =  +=  -=   (assignment comes last)
// TIP: when unsure, add brackets.
// =====================================================================
class Lesson08_Precedence
{
    public static void Run()
    {
        Console.WriteLine("--- 8. Precedence ---");

        Console.WriteLine(2 + 3 * 4);      // 14  (multiply first)
        Console.WriteLine((2 + 3) * 4);    // 20  (brackets first)

        // Same level: work from left to right.
        Console.WriteLine(20 / 4 * 5);     // 25

        // && is done before ||
        Console.WriteLine(true || false && false);     // True
        Console.WriteLine((true || false) && false);   // False

        int? bonus = null;
        Console.WriteLine(100 + bonus ?? 0);     // 0   (+ happens first!)
        Console.WriteLine(100 + (bonus ?? 0));   // 100
    }
}

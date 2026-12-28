// =====================================================================
//  C# BASICS FOR COMPLETE BEGINNERS
// =====================================================================
//
//  HOW TO RUN THIS FILE
//    1. Install the .NET SDK (free): https://dotnet.microsoft.com/download
//    2. In a terminal:   dotnet new console -n Basics
//    3. Open the "Basics" folder. Replace everything inside Program.cs
//       with the contents of this file.
//    4. In that folder, type:   dotnet run
//
//  HOW TO READ THIS FILE
//    * Lines starting with //  are comments. The computer ignores them.
//      They are notes for humans.
//    * A "class" is a container that groups related code.
//    * A "method" is a named list of instructions. Each class below has
//      a method called Run().
//    * Every instruction ends with a semicolon ;
//    * Curly braces { } mark where a block starts and ends.
//    * Console.WriteLine(...) prints a line of text on the screen.
//    * $"Age: {age}" puts the value of age inside the text.
//
//  TOPICS
//     1. Variables and constants        7. var keyword
//     2. Value types vs reference types 8. object data type
//     3. Number types                   9. Nullable value types
//     4. string and char               10. Type conversion
//     5. bool                          11. Implicit and explicit casting
//     6. DateTime and TimeSpan         12. Boxing and unboxing
// =====================================================================

using System;                  // Basic tools such as Console and DateTime
using System.Globalization;    // Rules for how numbers and dates are written

// This is where the program starts. It runs the lessons one by one.
class Program
{
    static void Main()
    {
        // Different countries write numbers differently (3.14 or 3,14).
        // "InvariantCulture" is a neutral, English-like style, so that
        // your screen matches the comments on any computer.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Lesson01_VariablesAndConstants.Run();
        Lesson02_ValueVsReferenceTypes.Run();
        Lesson03_NumberTypes.Run();
        Lesson04_StringAndChar.Run();
        Lesson05_Bool.Run();
        Lesson06_DateTimeAndTimeSpan.Run();
        Lesson07_VarKeyword.Run();
        Lesson08_ObjectType.Run();
        Lesson09_NullableValueTypes.Run();
        Lesson10_TypeConversion.Run();
        Lesson11_Casting.Run();
        Lesson12_BoxingAndUnboxing.Run();
    }
}

// =====================================================================
// 1. VARIABLES AND CONSTANTS
// Docs: https://learn.microsoft.com/dotnet/csharp/fundamentals/types/built-in-types
//       https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/const
//
// A VARIABLE is a labelled box that holds a value. You can change what
// is inside the box.
// A CONSTANT is a sealed box. You fill it once and can never change it.
// =====================================================================
class Lesson01_VariablesAndConstants
{
    public static void Run()
    {
        Console.WriteLine("--- 1. Variables and constants ---");

        // Pattern:   type  name  =  value;
        int age = 25;           // "int" means a whole number
        Console.WriteLine($"Age: {age}");              // Age: 25

        age = 26;               // Change the value (no "int" this time)
        Console.WriteLine($"Age next year: {age}");    // Age next year: 26

        // "const" makes a constant. Its value is fixed forever.
        const int DaysInWeek = 7;
        Console.WriteLine($"Days in a week: {DaysInWeek}");  // 7

        // DaysInWeek = 8;   // ERROR if you remove the // at the start

        // You can declare first and give a value later.
        // C# will not let you read it before it has a value.
        int score;
        score = 100;
        Console.WriteLine($"Score: {score}");          // Score: 100

        // Naming: start with a letter or _, no spaces.
        // C# is case sensitive: "age" and "Age" are different names.
    }
}

// =====================================================================
// 2. VALUE TYPES vs REFERENCE TYPES
// Docs: https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/value-types
//       https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/reference-types
//
// VALUE TYPE: the variable holds the data itself.
//   Copying it is like photocopying a page: two separate pages.
//   Examples: int, double, bool, char, DateTime, any "struct".
//
// REFERENCE TYPE: the variable holds the ADDRESS of the data.
//   Copying it is like sharing the link to an online document:
//   two links, ONE document.
//   Examples: any "class", arrays, string, object.
// =====================================================================
class Lesson02_ValueVsReferenceTypes
{
    // A tiny class of our own, so it is a reference type.
    class Person
    {
        public string Name = "";
    }

    public static void Run()
    {
        Console.WriteLine("--- 2. Value vs reference types ---");

        // Value type
        int a = 10;
        int b = a;          // b gets its OWN COPY of 10
        b = 99;             // Changing b does not touch a
        Console.WriteLine($"a = {a}, b = {b}");        // a = 10, b = 99

        // Reference type
        Person first = new Person();   // "new" creates an object
        first.Name = "Anna";
        Person second = first;         // Copies the address, not the person
        second.Name = "Ben";           // Changes the one shared object
        Console.WriteLine($"{first.Name}, {second.Name}");   // Ben, Ben

        // Giving "second" a brand new object does not affect "first".
        second = new Person();
        second.Name = "Cara";
        Console.WriteLine($"{first.Name}, {second.Name}");   // Ben, Cara

        // NOTE: string is a reference type, but it cannot be changed
        // after creation, so it feels like a value type (see lesson 4).
    }
}

// =====================================================================
// 3. NUMBER TYPES: int, long, short, decimal, double, float
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types
//       https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types
//
// WHOLE numbers (no decimal point):
//   short  : small   (-32,768 to 32,767)
//   int    : normal  (about -2.1 billion to 2.1 billion)  <- usual choice
//   long   : huge    (about -9.2 to 9.2 quintillion)
//
// Numbers WITH a decimal point:
//   float   : about 6-9 digits of precision,   ends with f
//   double  : about 15-17 digits               <- usual choice
//   decimal : 28-29 digits, ends with m        <- use for MONEY
// =====================================================================
class Lesson03_NumberTypes
{
    public static void Run()
    {
        Console.WriteLine("--- 3. Number types ---");

        short floors = 120;
        int cityPeople = 3700000;
        long worldPeople = 8000000000L;    // L means "this is a long"

        float temperature = 36.6f;         // f means "this is a float"
        double pi = 3.141592653589793;
        decimal price = 19.99m;            // m means "money-style decimal"

        Console.WriteLine($"{floors}, {cityPeople}, {worldPeople}");
        Console.WriteLine($"{temperature}, {pi}, {price}");

        // Every number type knows its own limits.
        Console.WriteLine($"Largest int: {int.MaxValue}");  // 2147483647

        // SURPRISE 1: whole number divided by whole number drops the rest.
        Console.WriteLine(7 / 2);          // 3
        Console.WriteLine(7 / 2.0);        // 3.5
        Console.WriteLine(7 % 2);          // 1   (% gives the remainder)

        // SURPRISE 2: double stores many decimals only approximately.
        Console.WriteLine(0.1 + 0.2 == 0.3);       // False
        Console.WriteLine(0.1m + 0.2m == 0.3m);    // True

        // SURPRISE 3: going past the limit "wraps around" silently.
        int big = int.MaxValue;
        big = big + 1;
        Console.WriteLine(big);            // -2147483648
    }
}

// =====================================================================
// 4. STRING AND CHAR
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/strings/
//       https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/char
//
// char   = ONE character, in single quotes:   'A'
// string = text (zero or more characters), in double quotes:  "Apple"
// =====================================================================
class Lesson04_StringAndChar
{
    public static void Run()
    {
        Console.WriteLine("--- 4. string and char ---");

        char grade = 'A';
        string name = "Maria";
        Console.WriteLine($"{name} got an {grade}");   // Maria got an A

        // Joining text
        string greeting = "Hello, " + name;
        Console.WriteLine(greeting);                   // Hello, Maria

        // Useful tools
        Console.WriteLine(name.Length);                // 5
        Console.WriteLine(name.ToUpper());             // MARIA
        Console.WriteLine(name.Contains("ar"));        // True
        Console.WriteLine(name.Replace("M", "D"));     // Daria

        // Counting starts at 0, not 1!
        Console.WriteLine(name[0]);                    // M
        Console.WriteLine(name[4]);                    // a

        // A string can never be changed. Tools return a NEW string.
        name.ToUpper();                 // Result is thrown away
        Console.WriteLine(name);        // Maria  (unchanged)

        // Special characters: \n = new line, \" = a quote mark
        Console.WriteLine("Line one\nShe said \"Hi\"");
    }
}

// =====================================================================
// 5. BOOL
// Docs: https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool
//
// A bool is a yes/no answer. It can only be true or false.
// =====================================================================
class Lesson05_Bool
{
    public static void Run()
    {
        Console.WriteLine("--- 5. bool ---");

        int age = 20;
        bool hasTicket = true;

        // A comparison produces a bool.
        //   ==  equal        !=  not equal
        //   >   greater      <   smaller
        //   >=  at least     <=  at most
        bool isAdult = age >= 18;
        Console.WriteLine($"Adult? {isAdult}");        // Adult? True

        // Combine them:  && = AND,   || = OR,   ! = NOT
        bool canEnter = isAdult && hasTicket;
        Console.WriteLine($"Can enter? {canEnter}");   // Can enter? True
        Console.WriteLine(!hasTicket);                 // False

        // "if" uses a bool to decide what to do.
        if (canEnter)
        {
            Console.WriteLine("Welcome!");             // This line runs
        }
        else
        {
            Console.WriteLine("Sorry.");
        }

        // = gives a value.   == asks "are these equal?"
    }
}

// =====================================================================
// 6. DATETIME AND TIMESPAN
// Docs: https://learn.microsoft.com/dotnet/api/system.datetime
//       https://learn.microsoft.com/dotnet/api/system.timespan
//
// DateTime = a point in time   ("28 December 2026 at 09:30")
// TimeSpan = a length of time  ("3 days and 2 hours")
// =====================================================================
class Lesson06_DateTimeAndTimeSpan
{
    public static void Run()
    {
        Console.WriteLine("--- 6. DateTime and TimeSpan ---");

        // Order: year, month, day, hour, minute, second
        DateTime meeting = new DateTime(2026, 12, 28, 9, 30, 0);
        Console.WriteLine(meeting.ToString("yyyy-MM-dd HH:mm"));
        Console.WriteLine(meeting.DayOfWeek);          // Monday
        // In the format above: MM = month, mm = minutes.

        // The current date and time of your computer:
        Console.WriteLine($"Now: {DateTime.Now}");     // Changes every run

        // Adding returns a NEW value. The original stays the same.
        DateTime nextWeek = meeting.AddDays(7);
        Console.WriteLine(nextWeek.ToString("yyyy-MM-dd"));  // 2027-01-04

        // Date minus date gives a TimeSpan.
        DateTime newYear = new DateTime(2027, 1, 1);
        TimeSpan wait = newYear - meeting;
        Console.WriteLine($"{wait.Days} days, {wait.Hours} hours");
        // 3 days, 14 hours
        Console.WriteLine(wait.TotalHours);            // 86.5
        // .Hours is only the hours PART. .TotalHours is everything.

        // You can also create a TimeSpan directly.
        TimeSpan movie = TimeSpan.FromMinutes(135);
        Console.WriteLine(movie);                      // 02:15:00
    }
}

// =====================================================================
// 7. THE var KEYWORD
// Docs: https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/implicitly-typed-local-variables
//
// "var" means: "Compiler, work out the type from the value."
// The type is still fixed. It is only shorter to write.
// =====================================================================
class Lesson07_VarKeyword
{
    public static void Run()
    {
        Console.WriteLine("--- 7. var ---");

        var count = 5;            // int
        var city = "Berlin";      // string
        var height = 1.75;        // double

        // GetType() tells you the real type.
        Console.WriteLine(count.GetType().Name);       // Int32 (= int)
        Console.WriteLine(city.GetType().Name);        // String
        Console.WriteLine(height.GetType().Name);      // Double

        // count = "five";   // ERROR: count is an int forever
        // var x;            // ERROR: no value, so no type to work out

        // var only works for variables inside methods (local variables).
        // Tip: use it when the type is obvious from the right-hand side.
    }
}

// =====================================================================
// 8. THE object DATA TYPE
// Docs: https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/reference-types
//
// "object" is the parent of all C# types, so an object variable can
// hold almost anything. The downside: C# no longer knows what is inside,
// so you must check before using it.
// =====================================================================
class Lesson08_ObjectType
{
    public static void Run()
    {
        Console.WriteLine("--- 8. object ---");

        object thing = 42;
        Console.WriteLine(thing.GetType().Name);       // Int32

        thing = "Now I am text";
        Console.WriteLine(thing.GetType().Name);       // String

        // int n = thing.Length;   // ERROR: object has no "Length"

        // "is" checks the type and, if it matches, gives it a name.
        if (thing is string text)
        {
            Console.WriteLine($"Length: {text.Length}");  // Length: 13
        }

        // Prefer a specific type whenever you know it.
    }
}

// =====================================================================
// 9. NULLABLE VALUE TYPES
// Docs: https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/nullable-value-types
//
// "null" means "no value at all". A normal int cannot be null.
// Add ? after the type to allow it:  int?
// Example: a form where the person did not enter their age.
// That is different from entering 0.
// =====================================================================
class Lesson09_NullableValueTypes
{
    public static void Run()
    {
        Console.WriteLine("--- 9. Nullable value types ---");

        int? age = null;
        Console.WriteLine(age.HasValue);               // False

        // ??  means "if the left side is null, use the right side"
        Console.WriteLine(age ?? -1);                  // -1

        age = 30;
        if (age.HasValue)
        {
            Console.WriteLine(age.Value);              // 30
        }

        // Reading .Value while it is null crashes the program,
        // so always check first.
        DateTime? deliveredOn = null;    // Not delivered yet
        Console.WriteLine(deliveredOn == null);        // True
    }
}

// =====================================================================
// 10. TYPE CONVERSION
// Docs: https://learn.microsoft.com/dotnet/csharp/fundamentals/types/conversions
//
// Changing a value from one type to another, for example the TEXT "25"
// into the NUMBER 25. Keyboard input always arrives as text.
// =====================================================================
class Lesson10_TypeConversion
{
    public static void Run()
    {
        Console.WriteLine("--- 10. Type conversion ---");

        // Text to number: Parse (crashes if the text is not a number)
        int a = int.Parse("25");
        Console.WriteLine(a + 1);                      // 26

        // TryParse is the safe way. It answers true or false.
        // "out int result" is where the number is put.
        bool worked = int.TryParse("hello", out int result);
        Console.WriteLine($"{worked}, {result}");      // False, 0

        // The Convert class converts between many types.
        double d = Convert.ToDouble("3.5");
        Console.WriteLine(d);                          // 3.5
        // Convert ROUNDS. Exact halves go to the nearest EVEN number.
        Console.WriteLine(Convert.ToInt32(2.5));       // 2
        Console.WriteLine(Convert.ToInt32(3.5));       // 4

        // Number to text
        string s = 100.ToString();
        Console.WriteLine(s + 1);                      // 1001 (joined text!)
    }
}

// =====================================================================
// 11. IMPLICIT AND EXPLICIT CASTING
// Docs: https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/numeric-conversions
//
// IMPLICIT: automatic. Used when the value fits in the new type,
//           like pouring a small glass into a big bucket.
// EXPLICIT: you write (type) yourself. You are saying "I accept that
//           something may be lost", like pouring a bucket into a glass.
// =====================================================================
class Lesson11_Casting
{
    public static void Run()
    {
        Console.WriteLine("--- 11. Casting ---");

        // Implicit
        int small = 100;
        long bigger = small;        // int fits inside long
        double real = small;        // int can become double
        Console.WriteLine($"{bigger}, {real}");        // 100, 100

        // Explicit
        double price = 9.99;
        int whole = (int)price;     // Cuts off decimals. No rounding!
        Console.WriteLine(whole);                      // 9

        int large = 40000;
        short tiny = unchecked((short)large);   // Too big for short
        Console.WriteLine(tiny);                       // -25536 (wrong!)

        // "checked" makes C# raise an error instead of giving nonsense.
        // "try / catch" handles that error so the program keeps going.
        try
        {
            short safe = checked((short)large);
            Console.WriteLine(safe);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Too big for a short!");  // This line runs
        }
    }
}

// =====================================================================
// 12. BOXING AND UNBOXING
// Docs: https://learn.microsoft.com/dotnet/csharp/programming-guide/types/boxing-and-unboxing
//
// BOXING: putting a value type (like int) inside an object.
//         It happens automatically. A COPY is wrapped in a "box".
// UNBOXING: taking it out again. You must write the exact type.
// =====================================================================
class Lesson12_BoxingAndUnboxing
{
    public static void Run()
    {
        Console.WriteLine("--- 12. Boxing and unboxing ---");

        int number = 10;
        object box = number;        // Boxing: a copy goes into the box
        number = 50;                // The copy in the box does not change
        Console.WriteLine($"{number}, {box}");         // 50, 10

        int opened = (int)box;      // Unboxing
        Console.WriteLine(opened);                     // 10

        try
        {
            long wrong = (long)box;     // The box holds an int, not a long
            Console.WriteLine(wrong);
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("Wrong type!");          // This line runs
        }

        long right = (int)box;      // Unbox to int first, then widen
        Console.WriteLine(right);                      // 10

        // Boxing uses extra memory and time. In large loops, use a
        // List<int> (no boxing) rather than a list of objects.
    }
}

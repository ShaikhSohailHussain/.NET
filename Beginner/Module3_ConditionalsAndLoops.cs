// =====================================================================
//  MODULE 3: CONDITIONAL STATEMENTS AND LOOPS  (for complete beginners)
// =====================================================================
//
//  HOW TO RUN THIS FILE
//    1. Install the .NET SDK: https://dotnet.microsoft.com/download
//    2. In a terminal:   dotnet new console -n Module3
//    3. Replace everything in Module3/Program.cs with this file.
//    4. In the Module3 folder, type:   dotnet run
//
//  THE BIG IDEA
//    Normally the computer runs your lines from top to bottom.
//    CONDITIONS let it CHOOSE which lines to run.
//    LOOPS let it REPEAT lines.
// =====================================================================

using System;

class Program
{
    static void Main()
    {
        Lesson01_IfElse.Run();
        Lesson02_NestedIf.Run();
        Lesson03_Switch.Run();
        Lesson04_ForLoop.Run();
        Lesson05_ForeachLoop.Run();
        Lesson06_WhileLoop.Run();
        Lesson07_DoWhileLoop.Run();
        Lesson08_BreakAndContinue.Run();
        Lesson09_Return.Run();
    }
}

// =====================================================================
// 1. if, else if, else
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/selection-statements
//
// "If it rains, take an umbrella. Else if it is sunny, take a hat.
//  Else, take nothing."
// C# checks from the top and runs only the FIRST block that is true.
// =====================================================================
class Lesson01_IfElse
{
    public static void Run()
    {
        Console.WriteLine("--- 1. if / else if / else ---");

        int marks = 72;

        if (marks >= 90)
        {
            Console.WriteLine("Grade A");
        }
        else if (marks >= 70)
        {
            Console.WriteLine("Grade B");      // This line runs
        }
        else if (marks >= 50)
        {
            Console.WriteLine("Grade C");      // Also true, but skipped
        }
        else
        {
            Console.WriteLine("Fail");
        }

        // Order matters: put the strictest test first.
        // "else if" and "else" are optional.
    }
}

// =====================================================================
// 2. NESTED if (an if inside another if)
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/selection-statements
//
// The inner question is asked only when the outer answer is yes.
// =====================================================================
class Lesson02_NestedIf
{
    public static void Run()
    {
        Console.WriteLine("--- 2. Nested if ---");

        int age = 25;
        bool hasLicence = false;

        if (age >= 18)
        {
            if (hasLicence)
            {
                Console.WriteLine("You may drive.");
            }
            else
            {
                Console.WriteLine("Get a licence first.");   // This runs
            }
        }
        else
        {
            Console.WriteLine("Too young to drive.");
        }

        // Too many levels are hard to read. Often && can replace them.
    }
}

// =====================================================================
// 3. switch
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/selection-statements
//
// Good when ONE value is compared with many possibilities.
// =====================================================================
class Lesson03_Switch
{
    public static void Run()
    {
        Console.WriteLine("--- 3. switch ---");

        int day = 6;

        switch (day)
        {
            case 1:
                Console.WriteLine("Monday");
                break;                      // "stop, leave the switch"
            case 6:
            case 7:                         // Two cases share one action
                Console.WriteLine("Weekend");    // This runs
                break;
            default:                        // Runs if nothing matched
                Console.WriteLine("Another day");
                break;
        }

        // A shorter form that gives back a value: "switch expression".
        // _ means "anything else".
        int temperature = 30;
        string feeling = temperature switch
        {
            < 10 => "Cold",
            < 25 => "Mild",
            _    => "Hot"
        };
        Console.WriteLine(feeling);         // Hot
    }
}

// =====================================================================
// 4. for LOOP
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements
//
// Use it when you know HOW MANY TIMES to repeat.
//     for (start; keep going while true; step after each round)
// =====================================================================
class Lesson04_ForLoop
{
    public static void Run()
    {
        Console.WriteLine("--- 4. for ---");

        // i starts at 1. Repeat while i <= 3. Add 1 after each round.
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Round {i}");     // Round 1, 2, 3
        }

        // Counting backwards
        for (int i = 3; i > 0; i--)
        {
            Console.WriteLine(i);                // 3, 2, 1
        }

        // A loop inside a loop: the inner one finishes each time.
        for (int row = 1; row <= 3; row++)
        {
            for (int star = 1; star <= row; star++)
            {
                Console.Write("*");              // Write = no new line
            }
            Console.WriteLine();                 // Now start a new line
        }
    }
}

// =====================================================================
// 5. foreach LOOP
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements
//
// "For each item in this collection, do something."
// =====================================================================
class Lesson05_ForeachLoop
{
    public static void Run()
    {
        Console.WriteLine("--- 5. foreach ---");

        // An array is a row of values of the same type.
        string[] fruits = { "Apple", "Banana", "Mango" };

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);       // Apple, Banana, Mango
        }

        // A string is a collection of characters.
        foreach (char letter in "Hi")
        {
            Console.WriteLine(letter);      // H, i
        }

        // You cannot assign a new value to "fruit" inside the loop.
    }
}

// =====================================================================
// 6. while LOOP
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/statements/iteration
//
// "While this is true, keep repeating." The test comes FIRST, so the
// block may run zero times.
// =====================================================================
class Lesson06_WhileLoop
{
    public static void Run()
    {
        Console.WriteLine("--- 6. while ---");

        int battery = 3;
        while (battery > 0)
        {
            Console.WriteLine($"Battery: {battery}");   // 3, 2, 1
            battery--;       // Without this the loop would never end!
        }

        while (battery > 0)  // False at once, so nothing is printed
        {
            Console.WriteLine("You will not see this.");
        }
    }
}

// =====================================================================
// 7. do-while LOOP
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements
//
// The test comes LAST, so the block ALWAYS runs at least once.
// =====================================================================
class Lesson07_DoWhileLoop
{
    public static void Run()
    {
        Console.WriteLine("--- 7. do-while ---");

        int number = 10;
        do
        {
            Console.WriteLine($"Number is {number}");   // Runs once
            number++;
        }
        while (number < 5);      // Note the semicolon here

        // Typical use: show a menu, then ask "again?"
    }
}

// =====================================================================
// 8. break AND continue
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements
//
//   break    : leave the loop completely
//   continue : skip the rest of THIS round, go to the next one
// =====================================================================
class Lesson08_BreakAndContinue
{
    public static void Run()
    {
        Console.WriteLine("--- 8. break and continue ---");

        for (int i = 1; i <= 10; i++)
        {
            if (i == 2)
            {
                continue;        // Skip printing 2
            }
            if (i == 5)
            {
                break;           // Stop the whole loop at 5
            }
            Console.WriteLine(i);    // 1, 3, 4
        }

        // In nested loops, break leaves only the closest loop.
    }
}

// =====================================================================
// 9. return
// Docs: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements
//
// "return" ends the method at once. It can also hand a value back to
// the code that called the method.
// =====================================================================
class Lesson09_Return
{
    // "int" before the name: this method gives back a whole number.
    static int Add(int a, int b)
    {
        return a + b;
    }

    // "void" means: gives back nothing. "return;" just leaves early.
    static void Greet(string name)
    {
        if (name == "")
        {
            return;                          // Nobody to greet
        }
        Console.WriteLine($"Hello {name}");
    }

    // return also ends any loop inside the method.
    static int FindPosition(int[] numbers, int wanted)
    {
        for (int i = 0; i < numbers.Length; i++)   // Positions start at 0
        {
            if (numbers[i] == wanted)
            {
                return i;                    // Found: stop right here
            }
        }
        return -1;                           // A common "not found" signal
    }

    public static void Run()
    {
        Console.WriteLine("--- 9. return ---");

        int total = Add(4, 6);
        Console.WriteLine(total);            // 10

        Greet("");                           // Prints nothing
        Greet("Tom");                        // Hello Tom

        int[] values = { 8, 15, 23 };
        Console.WriteLine(FindPosition(values, 15));   // 1
        Console.WriteLine(FindPosition(values, 99));   // -1
    }
}

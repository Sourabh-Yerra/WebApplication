using System;

class Program
{
    static void Main(string[] args)
    {
        bool keepRunning = true;

        while (keepRunning)
        {
            double result = Calculate();  // Call reusable method and get result
            Console.WriteLine("The result is: " + result);

            Console.WriteLine("\nDo you want to calculate again? (y/n):");
            string input = Console.ReadLine();

            if (input.ToLower() != "y")
            {
                keepRunning = false;
            }
        }

        Console.WriteLine("Goodbye!");
    }

    // ---------------- REUSABLE CALCULATE() METHOD ----------------
    static double Calculate()
    {
        double num1 = ReadNumber("Enter your first number:");
        double num2 = ReadNumber("Enter your second number:");

        Console.WriteLine("Choose an operation (+, -, *, /):");
        string op = Console.ReadLine();

        double result = 0;

        switch (op)
        {
            case "+":
                result = num1 + num2;
                break;

            case "-":
                result = num1 - num2;
                break;

            case "*":
                result = num1 * num2;
                break;

            case "/":
                if (num2 != 0)
                    result = num1 / num2;
                else
                    Console.WriteLine("Cannot divide by zero.");
                break;

            default:
                Console.WriteLine("Invalid operator.");
                break;
        }

        return result;  // Return the calculation
    }

    // ----------- SAFE INPUT FUNCTION (Prevents Crashes) ----------
    static double ReadNumber(string message)
    {
        Console.WriteLine(message);
        string input = Console.ReadLine();

        double number;

        while (!double.TryParse(input, out number))
        {
            Console.WriteLine("Invalid number, please try again:");
            input = Console.ReadLine();
        }

        return number;
    }
}

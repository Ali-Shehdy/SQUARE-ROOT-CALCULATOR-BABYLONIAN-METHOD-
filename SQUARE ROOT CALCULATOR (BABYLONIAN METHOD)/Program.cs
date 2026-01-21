

using System; // For Console
using System.Globalization; // For NumberStyles

class Program
{
    //Constant from the task
    const double MaxAllowedError = 0.001; // max error 
    const int MaxIterations = 100; // max iterations allowed

    static void Main()
    {
        // Program introduction for the user
        Console.WriteLine("Square Root Cal (babilion meth..) - not build in sqrt");
        Console.WriteLine("Formula: x =0.5 * (prev + Y/prev");
        Console.WriteLine();

        bool again = true; // control variable for  loop

        while (again) // Main loop
        {
            // Step one : Ask for User  input
            double y = ReadNonNegativeRealNumber("Enter a real Number Y (>=0): ");

            // Step two: Initialistation + special case
            if (y == 0)
            {
                Console.WriteLine("Square root of 0 = 0");
                Console.WriteLine("Number of iterations = 0");
                Console.WriteLine();
            }

            else
            {
                // initial estimate for the square root
                double squareRoot = InitialGuess(y);
                double previousSquareRoot = squareRoot;

                int iterations = 0; // iteration counter
                double error = double.MaxValue; // initial error set to max value

                // Step 3rd and 4th: iteration + cheaking
                while (error > MaxAllowedError && iterations < MaxIterations)
                {
                    previousSquareRoot = squareRoot; // store previous estimate

                    // prevent division by zero (extra safety)
                    if (previousSquareRoot == 0)
                        previousSquareRoot = 1;

                    // Babylonian formula
                    squareRoot = 0.5 * (previousSquareRoot + y / previousSquareRoot);

                    // Calculate absolute error
                    error = Math.Abs(squareRoot * squareRoot - y);

                    iterations++; // Increment iteration counter

                }

                // Step 5th: Display final result
                Console.WriteLine($"Square root of {y} = {squareRoot}");
                Console.WriteLine($"Number of Iterations = {iterations}");
                Console.WriteLine($"Final absolute error = {error}");
                Console.WriteLine();
            }

            // Step 7th: Ask if user is done or continue
            Console.Write("Compute another square root? (y/n): ");
            string input = (Console.ReadLine() ?? "").Trim();

            again = input.Equals("y", StringComparison.OrdinalIgnoreCase);
            Console.WriteLine();
        }

        // Program end message

        Console.WriteLine("Done.");
    }

    // Step 6th: input validation and user feedback
    static double ReadNonNegativeRealNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(input)) // Reject empty input

            {
                Console.WriteLine("Error: input cannot be empty.");
                continue;
            }

            // Allow both comma and dot as decimal separators
            input = input.Trim().Replace(',', '.');

            // Try to parse the input as a double
            if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double y))
            {
                Console.WriteLine("Error: please enter a valid real number (e.g., 25 or 3.14).");
                continue;
            }

            // Reject NaN or Infinity values
            if (double.IsNaN(y) || double.IsInfinity(y))
            {
                Console.WriteLine("Error: please enter a finite number (not NaN/Infinity).");
                continue;
            }

            if (y < 0)         // Reject negative numbers

            {
                Console.WriteLine("Error: cannot calculate square root of a negative real number.");
                continue;
            }

            return y;
        }
    }

    // Step 2nd: initial guess from the brief
    static double InitialGuess(double y)
    {
        // For Y < 1 the digits rule is unclear, so we start with 1 (simple & works fine).
        if (y < 1)
            return 1;

        long intPart = (long)y;

        // Count digits in the integer part
        int digits = 0;
        while (intPart > 0)
        {
            digits++;
            intPart /= 10;
        }

        // 10^(digits-1)
        double guess = 1;
        for (int i = 1; i < digits; i++)
            guess *= 10;

        return guess;
    }
}
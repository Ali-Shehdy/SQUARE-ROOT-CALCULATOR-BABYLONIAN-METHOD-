============================================================
        SQUARE ROOT CALCULATOR (BABYLONIAN METHOD)
        Software Development Placement – Pre-Interview Task
============================================================

Author: ALI SHEHDY
Student Email: E4337126@live.tees.ac.uk
University: Teesside University
Department: AI and Computer Science / 2nd Year

Language: C#
Application Type: Console Application
Method Used: Babylonian (Iterative) Square Root Algorithm
الگوریتم بابِلیِ تکرارشونده برای محاسبهٔ جذر

------------------------------------------------------------
                        PROJECT OVERVIEW
------------------------------------------------------------

This application calculates the square root of a real number
without using any built-in square root functions.

Instead, it uses the Babylonian method, which repeatedly
improves an estimate using the formula:::
    x = 0.5 × (previous + Y / previous)

The program continues iterating until:
• The absolute error is less than or equal to 0.001
  OR
• The maximum number of iterations (100) is reached


------------------------------------------------------------
                     HOW THE PROGRAM WORKS
------------------------------------------------------------

1. User Input
   - The user is prompted to enter a real number Y (Y ≥ 0)

2. Initialisation
   - Maximum allowed error = 0.001
   - Maximum iterations = 100
   - Initial square root estimate:
       10^(number of digits in Y − 1)
     (For Y < 1, the initial guess starts at 1)

3. Iteration
   - The Babylonian formula is applied repeatedly
   - Each new estimate improves the accuracy

4. Check
   - The absolute error |estimate² − Y| is calculated
   - Iteration continues until error is small enough
     or iteration limit is reached

5. Output
   - Displays:
       • The original input value (Y)
       • The calculated square root
       • Number of iterations used
       • Final absolute error

6. Error Handling
   - Input validation and clear feedback are provided

7. Repeat
   - User is asked if they want to calculate another value


------------------------------------------------------------
                 HOW I DEBUGGED THE PROGRAM
------------------------------------------------------------

I tested the program with:

• Simple values:
  - Y = 0  → result = 0
  - Y = 1  → result ≈ 1
  - Y = 4  → result ≈ 2
  - Y = 100 → result ≈ 10

• Edge cases:
  - Blank input
  - Non-numeric input (letters/symbols)
  - Negative numbers
  - Very small decimal numbers

During development, I temporarily printed intermediate
values (current estimate and error) to check convergence,
then removed these once the program was stable.


------------------------------------------------------------
         POSSIBLE ERRORS & HOW THEY ARE HANDLED
------------------------------------------------------------

• Empty input
  → User is prompted again with an error message

• Invalid number (letters, symbols)
  → Input is rejected and user is asked again

• Negative number
  → Program explains that square root of a negative
    number is not defined for real numbers

• NaN or Infinity
  → Input is rejected with clear feedback

• Division by zero (very unlikely)
  → Safeguard resets the value to avoid a crash


------------------------------------------------------------
                 HOW TO RUN THE PROGRAM
------------------------------------------------------------

1. Open the project in Visual Studio
2. Build the solution
3. Run the application
4. Follow the on-screen prompts

Alternatively (CLI):
    dotnet run


------------------------------------------------------------
                         NOTES
------------------------------------------------------------

• No built-in square root functions were used
• Code prioritises clarity and correctness
• The structure and comments reflect a student-level
  implementation while following good programming practice


------------------------------------------------------------
                     END OF README
============================================================
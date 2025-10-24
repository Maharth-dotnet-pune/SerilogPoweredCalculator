using System;
using Serilog;

namespace SerilogCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
           
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            Log.Information("Calculator started.");

            try
            {
                Console.Write("Enter first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Log.Information("First number entered: {Num1}", num1);

                Console.Write("Enter second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                Log.Information("Second number entered: {Num2}", num2);

                Console.Write("Enter operator (+, -, *, /): ");
                string op = Console.ReadLine();
                Log.Information("Operator entered: {Operator}", op);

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
                        if (num2 == 0)
                        {
                            throw new DivideByZeroException("Cannot divide by zero.");
                        }
                        result = num1 / num2;
                        break;
                    default:
                        throw new InvalidOperationException("Invalid operator.");
                }

                Console.WriteLine($"Result: {result}");
                Log.Information("Calculation successful: {Num1} {Op} {Num2} = {Result}", num1, op, num2, result);
            }
            catch (FormatException ex)
            {
                Log.Error(ex, "Invalid number format entered.");
                Console.WriteLine("Error: Please enter valid numeric values.");
            }
            catch (DivideByZeroException ex)
            {
                Log.Error(ex, "Attempted division by zero.");
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unexpected error occurred.");
                Console.WriteLine("An unexpected error occurred. Please try again.");
            }
            finally
            {
                Log.Information("Calculator ended.");
                Log.CloseAndFlush();
            }
        }
    }
}

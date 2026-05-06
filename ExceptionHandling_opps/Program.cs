using System;
class Program
{

    //What is the exception handling in C#?

//An exception is an error that occurs during the execution of a program. Exception handling in C# is a mechanism to handle these errors gracefully without crashing the program.
//It allows developers to write code that can catch and handle exceptions,
//providing a way to respond to errors and maintain the flow of the application.

//example : dividing by zero, ialid input, file not found, etc.


//Exception handling allows us to:
//1. Catch and handle exceptions: We can catch specific exceptions and provide appropriate responses, such as displaying error messages or logging the error details.
//2 to show meaning error message to user instead of crashing the program.
//3. Prevent application from crashing: By handling exceptions, we can prevent the application from crashing and allow it to continue running, even when an error occurs.





// in exception handling we have 4 keywords:
//1. try: The code that may throw an exception is placed inside a try block.
//2. catch: If an exception occurs in the try block, it is caught by a catch block, where we can handle the exception.
//3. finally: always code runs whether an exception occurs or not. It is used to clean up resources, such as closing files or releasing database connections.
//4. throw: It is used to manually throw an exception when a specific condition is met.
    

   static void Main(string[] args)
    {
        


        Console.WriteLine(" Exception handling demo example:");


        try
        {



            Console.Write("Enter a number:");
            int num1 = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Enter another number:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            //mannually throwing an exception if num2 is zero to avoid division by zero error

            if(num2 == 0)
            {
                throw new DivideByZeroException("Second number cannot be zero");
            }

            int result = num1 / num2;
            Console.WriteLine($"Result: {result}");

        }
        catch (FormatException ex)
        {
            Console.WriteLine("Input format is incorrect. Please enter valid numbers.");
            Console.WriteLine($"Error details: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Cannot divide by zero. Please enter a non-zero second number.");
            Console.WriteLine($"Error details: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred.");
            Console.WriteLine($"Error details: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("thANks for this calculaor. This block will always execute, regardless of exceptions.");
        }
   }

}
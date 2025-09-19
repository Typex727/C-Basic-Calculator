// Simple Calculator in C# by Andres Rodriguez 09/18/2025

Console.WriteLine("Welcome to the Andres Rodriguez Calculator!");
Console.WriteLine("1. Sum\n2. Subtract\n3. Multiply\n4. Divide");
Console.WriteLine("Enter operation number: ");

int userInput = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter first number: ");
int num1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter second number: ");
int num2 = Convert.ToInt32(Console.ReadLine());

switch (userInput)
{
    case 1:
        Console.WriteLine($"The sum of {num1} and {num2} is: {num1 + num2}");
        break;
    case 2:
        Console.WriteLine($"The difference of {num1} and {num2} is: {num1 - num2}");
        break;
    case 3:
        Console.WriteLine($"The product of {num1} and {num2} is: {num1 * num2}");
        break;
    case 4:
        if (num2 != 0)
        {
            if (num1 % num2 != 0)
            {
                Console.WriteLine($"The quotient of {num1} and {num2} is: {num1 / (double)num2}");
            }
            else
            {
                Console.WriteLine($"The quotient of {num1} and {num2} is: {num1 / num2}");
            }
        }
        else
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
        }
        break;
    default:
        Console.WriteLine("Invalid operation number.");
        break;
}
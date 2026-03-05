//1

Console.Write("Enter the first number: ");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter the second number: ");
double num2 = Convert.ToDouble(Console.ReadLine());

if (num1 == num2)
{
    Console.WriteLine("The numbers are equal.");
}
else if (num1 > num2)
{
    Console.WriteLine("The first number is greater than the second.");
}
else
{
    Console.WriteLine("The first number is less than the second.");
}

//2

Console.Write("Enter a number: ");
double num3 = Convert.ToDouble(Console.ReadLine());

if (num3 > 5 && num3 < 10)
{
    Console.WriteLine("The number is greater than 5 and less than 10");
}
else
{
    Console.WriteLine("Unknown number");
}

//3

Console.Write("Enter a number: ");
double num4 = Convert.ToDouble(Console.ReadLine());

if (num4 == 5 || num4 == 10)
{
    Console.WriteLine("The number is either 5 or 10");
}
else
{
    Console.WriteLine("Unknown number");
}

//4

Console.Write("Enter the deposit amount: ");
double deposit = Convert.ToDouble(Console.ReadLine());

double interest;

if (deposit < 100)
{
    interest = 0.05;
}
else if (deposit >= 100 && deposit <= 200)
{
    interest = 0.07;
}
else
{
    interest = 0.10;
}

double total = deposit + (deposit * interest);
Console.WriteLine($"The final amount including interest is: {total}");

//5

Console.Write("Enter the deposit amount: ");
double deposit2 = Convert.ToDouble(Console.ReadLine());

double interest2;
double bonus = 15;

if (deposit < 100)
{
    interest2 = 0.05;
}
else if (deposit >= 100 && deposit <= 200)
{
    interest2 = 0.07;
}
else
{
    interest2 = 0.10;
}

double finalAmount = deposit + (deposit * interest2) + bonus;
Console.WriteLine($"The final amount including interest is: {finalAmount}");

//6

Console.WriteLine("Enter operation number: 1.Addition 2.Subtraction 3.Multiplication");
int operation = Convert.ToInt32(Console.ReadLine());

switch (operation)
{
    case 1:
        Console.WriteLine("Addition");
        break;
    case 2:
        Console.WriteLine("Subtraction");
        break;
    case 3:
        Console.WriteLine("Multiplication");
        break;
    default:
        Console.WriteLine("Operation is undefined");
        break;
}

//7

Console.WriteLine("Enter operation number: 1.Addition 2.Subtraction 3.Multiplication");
int operation2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter first number: ");
double a7 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter second number: ");
double b7 = Convert.ToDouble(Console.ReadLine());

switch (operation)
{
    case 1:
        Console.WriteLine($"Result: {a7 + b7}");
        break;
    case 2:
        Console.WriteLine($"Result: {a7 - b7}");
        break;
    case 3:
        Console.WriteLine($"Result: {a7 * b7}");
        break;
    default:
        Console.WriteLine("Operation is undefined");
        break;
}
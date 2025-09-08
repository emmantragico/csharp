Console.Write("Enter radius: ");
double radius = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Choose: A=Area, P=Perimeter, X=Exit");
char choice = Char.ToUpper(Console.ReadKey().KeyChar);
Console.WriteLine();

double pi = 3.1416; 

if (choice == 'A')
{
    double area = pi * radius * radius;
    Console.WriteLine("Area = " + area);
}
else if (choice == 'P')
{
    double perimeter = 2 * pi * radius;
    Console.WriteLine("Perimeter = " + perimeter);
}
else if (choice == 'X')
{
    Console.WriteLine("Exiting program...");
}
else
{
    Console.WriteLine("Invalid choice.");
}

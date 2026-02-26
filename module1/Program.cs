namespace Module_1_review;

class Program
{
    // Circle
    public static double CalculateArea(double radius)
    {
        return Math.PI * radius * radius;
    }
    // Triangle
    public static double CalculateTriangleArea(double baseLength, double height)
    {
        return (baseLength * height) / 2.0;
    }
    // Rectangle
    public static double CalculateRectangleArea(double length, double width)
    {
        return length * width;
    }
    // Square
    public static double CalculateSquareArea(double side)
    {
        return side * side;
    }




    static void Main(string[] args)
    {
        //Console.WriteLine(CalculateArea(5));
        //Console.WriteLine(CalculateArea(10));
        //Console.WriteLine(CalculateArea(15));
        //Console.WriteLine(CalculateTriangleArea(7.5, 3.2));
        //Console.WriteLine(CalculateTriangleArea(12, 6.7));
        //Console.WriteLine(CalculateTriangleArea(20, 13));
        //Console.WriteLine(CalculateRectangleArea(10, 4));
        //Console.WriteLine(CalculateRectangleArea(24, 12));
        //Console.WriteLine(CalculateRectangleArea(100, 42));
        //Console.WriteLine(CalculateSquareArea(5));
        //Console.WriteLine(CalculateSquareArea(10));
        //Console.WriteLine(CalculateSquareArea(15));

        //Circle input
        // Console.Write("Enter radius for circle: ");
        //double radius = double.Parse(Console.ReadLine());
        // Console.WriteLine(CalculateArea(radius));

        //Triangle Input
        // Console.Write("Enter baseLength: ");
        // double baseLength = double.Parse(Console.ReadLine());
        // Console.Write("Enter height: ");
        // double height = double.Parse(Console.ReadLine());
        // Console.WriteLine(CalculateTriangleArea(baseLength, height));

        //Rectangle input
        // Console.Write("Enter length: ");
        // double length = double.Parse(Console.ReadLine());
        // Console.Write("Enter width: ");
        // double width = double.Parse(Console.ReadLine());
        // Console.WriteLine(CalculateRectangleArea(length, width));

        //Square input
        //Console.Write("Enter side for square: ");
        //Console.WriteLine(CalculateSquareArea(double.Parse(Console.ReadLine())));
        
        string again;   

        do
        {
        Console.WriteLine("Choose a shape:");
        Console.WriteLine("1 - Circle");
        Console.WriteLine("2 - Triangle");
        Console.WriteLine("3 - Rectangle");
        Console.WriteLine("4 - Square");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1) // Circle
        {
            Console.Write("Enter radius: ");
            double radius = double.Parse(Console.ReadLine());
            Console.WriteLine(CalculateArea(radius));
        }
        else if (choice == 2) // Triangle
        {
            Console.Write("Enter baseLength: ");
            double baseLength = double.Parse(Console.ReadLine());
            Console.Write("Enter height: ");
            double height = double.Parse(Console.ReadLine());
            Console.WriteLine(CalculateTriangleArea(baseLength, height));
        }
        else if (choice == 3) // Rectangle
        {
            Console.Write("Enter length: ");
            double length = double.Parse(Console.ReadLine());
            Console.Write("Enter width: ");
            double width = double.Parse(Console.ReadLine());
            Console.WriteLine(CalculateRectangleArea(length, width));
        }
        else if (choice == 4) // Square
        {
            Console.Write("Enter side: ");
            double side = double.Parse(Console.ReadLine());
            Console.WriteLine(CalculateSquareArea(side));
        }
        else
        {
            Console.WriteLine("Invalid choice");
        }

        Console.Write("\nCalculate another shape? (y/n): ");
        again = Console.ReadLine().ToLower();

    } while (again == "y");   // Loop repeats only if user types "y"

    Console.WriteLine("Goodbye!");
    }



}
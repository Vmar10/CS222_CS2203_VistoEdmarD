using System;

class Pentagon
{
    private double sideLength;
    public Pentagon(double sideLength)
    {
        this.sideLength = sideLength;
    }
     public double GetPerimeter()
    {
        return 5 * sideLength;
    }

    public double GetArea()
    {
        return (5 * Math.Pow(sideLength, 2)) / (4 * Math.Tan(Math.PI / 5));
    }

    void Display()
    {
        Console.WriteLine($"Side length: {sideLength}");
        Console.WriteLine($"Perimeter: {GetPerimeter():F3}");
        Console.WriteLine($"Area: {GetArea():F3}");
    }

    static void Main(string[] args)
    {
       Pentagon pentagon1 = new Pentagon(0);
        Console.WriteLine("Pentagon p1");
        Console.WriteLine("----------------------------------------");
        pentagon1.Display();
        Pentagon pentagon2 = new Pentagon(5);
        Console.WriteLine();
        Console.WriteLine("Pentagon p2");
        Console.WriteLine("----------------------------------------"); 
        pentagon2.Display();


    }
}

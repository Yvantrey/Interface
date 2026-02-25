using UnityEngine;

public class Circle : IShape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public double CalculateArea()
    {
        return 3.14 * radius * radius;
    }

    public double CalculatePerimeter()
    {
        return 2 * 3.14 * radius;
    }

    public void DisplayInfo()
    {
        Debug.Log("Circle Area: " + CalculateArea());
        Debug.Log("Circle Perimeter: " + CalculatePerimeter());
    }
}
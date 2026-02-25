using UnityEngine;

public class Trapezium : IShape
{
    private double sideA;
    private double sideB;
    private double sideC;
    private double sideD;
    private double height;

    public Trapezium(double a, double b, double c, double d, double height)
    {
        sideA = a;
        sideB = b;
        sideC = c;
        sideD = d;
        this.height = height;
    }

    public double CalculateArea()
    {
        return 0.5 * (sideA + sideB) * height;
    }

    public double CalculatePerimeter()
    {
        return sideA + sideB + sideC + sideD;
    }

    public void DisplayInfo()
    {
        Debug.Log("Trapezium Area: " + CalculateArea());
        Debug.Log("Trapezium Perimeter: " + CalculatePerimeter());
    }
}
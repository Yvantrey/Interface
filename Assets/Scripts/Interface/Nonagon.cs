using UnityEngine;

public class Nonagon : IShape
{
    private double sideLength;

    public Nonagon(double sideLength)
    {
        this.sideLength = sideLength;
    }

    public double CalculateArea()
    {
        // Simplified formula for regular nonagon
        return (9 * sideLength * sideLength) / (4 * Mathf.Tan(Mathf.PI / 9));
    }

    public double CalculatePerimeter()
    {
        return 9 * sideLength;
    }

    public void DisplayInfo()
    {
        Debug.Log("Nonagon Area: " + CalculateArea());
        Debug.Log("Nonagon Perimeter: " + CalculatePerimeter());
    }
}
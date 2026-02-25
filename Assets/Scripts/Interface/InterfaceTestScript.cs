using UnityEngine;

public class InterfaceTestScript : MonoBehaviour
{
    void Start()
    {
        // Create objects
        IShape circle = new Circle(5);
        IShape trapezium = new Trapezium(4, 6, 3, 3, 5);
        IShape nonagon = new Nonagon(4);

        // Call methods
        circle.DisplayInfo();
        trapezium.DisplayInfo();
        nonagon.DisplayInfo();
    }
}
using System;

namespace lesson_24;

public static class CalcShape
{
    public static void CalcCircleArea(double radius)
    {
        System.Console.WriteLine(3.14 * (radius * radius));
    }
    public static void CalcCirclePerimeter(double radius)
    {
        System.Console.WriteLine(2 * 3.14 * radius);
    }
    public static void CalcRectangleArea(double length, double width)
    {
        System.Console.WriteLine(length * width);
    }
    public static void CalcRectanglePerimeter(double length, double width)
    {
        System.Console.WriteLine(2 * (length + width));
    }
    public static void CalcTriangleArea(double base1, double height)
    {
        System.Console.WriteLine(0.5 * base1 * height);
    }
    public static void CalcTrianglePerimeter(double side1, double side2, double side3)
    {
        System.Console.WriteLine(side1 + side2 + side3);
    }
}

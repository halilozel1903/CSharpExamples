var rectangle = new Rectangle(5.1, 4.2);
Console.WriteLine($"{rectangle.Length} x {rectangle.Width} = {rectangle.Area:F2}"); // 21.42

try
{
    _ = new Rectangle(-1, 2);
}
catch (ArgumentOutOfRangeException error)
{
    Console.WriteLine($"Not a rectangle: {error.ParamName}");
}

class Rectangle
{
    public Rectangle(double length, double width)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        Length = length;
        Width = width;
    }

    // Without a setter, a rectangle cannot change after it was made.
    public double Length { get; }
    public double Width { get; }
    public double Area => Length * Width;
}

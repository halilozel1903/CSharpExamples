int a = 58;
int b = 12;

Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
Console.WriteLine($"{a} / {b} = {a / b}"); // 4, because dividing integers drops the fraction.
Console.WriteLine($"{a} % {b} = {a % b}"); // 10, the remainder.
Console.WriteLine($"{a} / {b} = {(double)a / b:F2}");

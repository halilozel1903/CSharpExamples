double exact = 19.93;

// A cast to int drops the fraction. It does not round.
Console.WriteLine((int)exact); // 19
Console.WriteLine((int)Math.Round(exact)); // 20

// `checked` throws when the value does not fit, instead of giving a wrong number.
long large = 3_000_000_000;
try
{
    Console.WriteLine(checked((int)large));
}
catch (OverflowException)
{
    Console.WriteLine($"{large} does not fit in an int.");
}

// Text needs parsing, not a cast.
if (int.TryParse("1903", out int year))
{
    Console.WriteLine(year + 1); // 1904
}

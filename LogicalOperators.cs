// && is true when both sides are true, || when at least one side is, and ! turns the value around.
foreach (bool a in new[] { false, true })
{
    foreach (bool b in new[] { false, true })
    {
        Console.WriteLine($"a = {a,-5} b = {b,-5} a && b = {a && b,-5} a || b = {a || b,-5} !a = {!a}");
    }
}

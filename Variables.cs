// The type comes first. `var` lets the compiler find it.
short a = 10;
int b = 20;
double c = a + b;
var name = "Halil";
Console.WriteLine($"a = {a}, b = {b}, c = {c}, name = {name}");

// A constant can never change.
const int DaysInAWeek = 7;
Console.WriteLine($"{DaysInAWeek} days in a week");

// The size of each type in bytes, and its largest value.
Console.WriteLine($"byte    {sizeof(byte),2}  {byte.MaxValue}");
Console.WriteLine($"short   {sizeof(short),2}  {short.MaxValue}");
Console.WriteLine($"int     {sizeof(int),2}  {int.MaxValue}");
Console.WriteLine($"long    {sizeof(long),2}  {long.MaxValue}");
Console.WriteLine($"float   {sizeof(float),2}  {float.MaxValue}");
Console.WriteLine($"double  {sizeof(double),2}  {double.MaxValue}");
Console.WriteLine($"decimal {sizeof(decimal),2}  {decimal.MaxValue}");
Console.WriteLine($"char    {sizeof(char),2}  one UTF-16 code unit");

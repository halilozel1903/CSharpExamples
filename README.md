# C# Examples

[![CI](https://github.com/halilozel1903/CSharpExamples/actions/workflows/ci.yml/badge.svg)](https://github.com/halilozel1903/CSharpExamples/actions/workflows/ci.yml)

Nine short programs that show the basics of C#. Each file is a complete program.

| Example | What it shows |
| --- | --- |
| [HelloWorld](HelloWorld.cs) | Printing a line |
| [Variables](Variables.cs) | Types, `var` and constants |
| [ArithmeticOperators](ArithmeticOperators.cs) | Calculating, integer division and the remainder |
| [RelationalOperators](RelationalOperators.cs) | Comparing numbers with `if` and `else` |
| [LogicalOperators](LogicalOperators.cs) | `&&`, `||` and `!` in a truth table |
| [Cast](Cast.cs) | Casting, rounding, overflow and parsing |
| [SizeOf](SizeOf.cs) | The size and range of the number types |
| [CircleArea](CircleArea.cs) | Calculating with `Math.PI` |
| [Rectangle](Rectangle.cs) | A class with a constructor and read-only properties |

<img src="docs/screenshots/output.png" width="562" alt="Terminal with the output of dotnet run LogicalOperators.cs">

## Run

You need the [.NET SDK](https://dotnet.microsoft.com/download) 10 or newer, which can run a single file without a project:

```sh
dotnet run HelloWorld.cs
```

CI runs every example.

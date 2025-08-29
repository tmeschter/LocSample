// See https://aka.ms/new-console-template for more information
using AlphaLib;
using BetaLib;
using System.Globalization;

Console.WriteLine("Hello, World!");

if (args.Length == 0)
{
    Console.WriteLine("Expected usage: LocSample.exe <locale>");
    Console.WriteLine("Example: LocSample.exe fr-FR");
    Console.WriteLine("Example: LocSample.exe ja");
    return -1;
}

var desiredCulture = CultureInfo.GetCultureInfo(args[0]);
CultureInfo.CurrentUICulture = desiredCulture;
CultureInfo.CurrentCulture = desiredCulture;

// Needed to get the Japanese output to display correctly.
Console.OutputEncoding = System.Text.Encoding.UTF8;

Sandwich sandwich = new Sandwich();
Hello hello = new Hello();

Console.WriteLine($"'Sandwich' in {desiredCulture.Name}: {sandwich.GetText()}");
Console.WriteLine($"'Hello' in {desiredCulture.Name}: {hello.GetText()}");

return 0;
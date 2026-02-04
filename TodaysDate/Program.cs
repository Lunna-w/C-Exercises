// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System.Runtime.CompilerServices;

Console.WriteLine("Today's date!");

DateTime todaysDate = DateTime.Now;
Console.WriteLine($"Current Date: {todaysDate:dddd, d MMMM yyyy}");

Console.Write("Press any key to exit ...");
Console.ReadKey();
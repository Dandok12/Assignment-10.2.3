using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] cities = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };

        Console.Write("Input starting character for the string: ");
        char start = Console.ReadKey().KeyChar;
        Console.WriteLine();
        Console.Write("Input ending character for the string: ");
        char end = Console.ReadKey().KeyChar;
        Console.WriteLine();

        var result = from city in cities
                     where (city[0] == start || city[0] == start - 32 || city[0] == start + 32)
                        && (city[city.Length - 1] == end || city[city.Length - 1] == end - 32 || city[city.Length - 1] == end + 32)
                     select city;

        foreach (var city in result)
            Console.WriteLine($"\nThe city starting with {start} and ending with {end} is: {city}");
    }
}
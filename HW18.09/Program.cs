using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        //1
        Console.WriteLine("Numbers separated by space:");
        string input = Console.ReadLine();

        List<int> list = input.Split(' ')
                              .Select(int.Parse)
                              .ToList();

        int numberCount = list.AsParallel()
                              .Distinct()
                              .Count();

        Console.WriteLine($"Unique numbers: {numberCount}");

        //2
        Console.WriteLine("Numbers separated by space:");
        string numberConsole = Console.ReadLine();

        List<int> numbers = numberConsole.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                         .Select(int.Parse)
                                         .ToList();

        var increasingSequences = GetIncreasingSequences(numbers);
        var longestIncreasing = increasingSequences.AsParallel()
                                                   .OrderByDescending(seq => seq.Count)
                                                   .FirstOrDefault();

        Console.WriteLine($"Longest increasing: {longestIncreasing?.Count ?? 0}");
        Console.WriteLine("Sequence: " + string.Join(" ", longestIncreasing ?? new List<int>()));

        var positiveSequences = GetPositiveSequences(numbers);
        var longestPositive = positiveSequences.AsParallel()
                                               .OrderByDescending(seq => seq.Count)
                                               .FirstOrDefault();

        Console.WriteLine($"\nLongest positive: {longestPositive?.Count ?? 0}");
        Console.WriteLine("Sequence: " + string.Join(" ", longestPositive ?? new List<int>()));
    }

    static List<List<int>> GetIncreasingSequences(List<int> numbers)
    {
        var result = new List<List<int>>();
        var current = new List<int>();

        foreach (var num in numbers)
        {
            if (current.Count == 0 || num > current.Last())
            {
                current.Add(num);
            }
            else
            {
                if (current.Count > 1)
                    result.Add(new List<int>(current));
                current.Clear();
                current.Add(num);
            }
        }

        if (current.Count > 1)
            result.Add(current);

        return result;
    }

    static List<List<int>> GetPositiveSequences(List<int> numbers)
    {
        var result = new List<List<int>>();
        var current = new List<int>();

        foreach (var num in numbers)
        {
            if (num > 0)
            {
                current.Add(num);
            }
            else
            {
                if (current.Count > 0)
                    result.Add(new List<int>(current));
                current.Clear();
            }
        }

        if (current.Count > 0)
            result.Add(current);

        return result;
    }
}
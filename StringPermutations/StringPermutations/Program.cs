using System;
using System.Collections.Generic;

namespace StringPermutations.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty.");
                return;
            }

            var permutations = new List<string>();
            GeneratePermutations(input.ToCharArray(), 0, permutations);

            Console.WriteLine($"\nPermutations ({permutations.Count}):");
            foreach (var permutation in permutations)
            {
                Console.WriteLine(permutation);
            }
        }

        static void GeneratePermutations(char[] chars, int index, List<string> result)
        {
            if (index == chars.Length - 1)
            {
                result.Add(new string(chars));
                return;
            }

            for (int i = index; i < chars.Length; i++)
            {
                Swap(chars, index, i);
                GeneratePermutations(chars, index + 1, result);
                Swap(chars, index, i); // backtrack
            }
        }

        static void Swap(char[] chars, int i, int j)
        {
            if (i == j) return;

            char temp = chars[i];
            chars[i] = chars[j];
            chars[j] = temp;
        }
    }
}
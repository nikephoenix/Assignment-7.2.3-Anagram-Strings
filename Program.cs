// See https://aka.ms/new-console-template for more information

/*Given two strings s and t, return true if t is an anagram of s, and false otherwise.

An Anagram is a word or phrase formed by rearranging the letters of a different word or phrase, typically using all the original letters exactly once.

Example 1:

Input: s = "anagram", t = "nagaram"

Output: true

Example 2:

Input: s = "rat", t = "car"

Output: false*/


using System;

public class AnagramStrings
{
    public static void Main()
    {
        Console.Write("Enter first string: ");
        string s = Console.ReadLine();

        Console.Write("Enter second string: ");
        string t = Console.ReadLine();

        bool result = IsAnagram(s, t);
        Console.WriteLine("Are the two strings anagrams? " + result);
    }

    public static bool IsAnagram(string s, string t)
    {
       // Step 1: If lengths differ, they can't be anagrams
        if (s.Length != t.Length)
            return false;

        // Step 2: Dictionary to track character frequency
        Dictionary<char, int> charFrequency = new Dictionary<char, int>();

        // Step 3: Count frequency of each character in s
        foreach (char c in s)
        {
            if (charFrequency.ContainsKey(c))
                charFrequency[c]++;
            else
                charFrequency[c] = 1;
        }

        // Step 4: Decrement frequency for each character in t
        foreach (char c in t)
        {
            if (charFrequency.ContainsKey(c))
                charFrequency[c]--;
            else
                return false; // Character in t not in s
        }

        // Step 5: Verify all values are zero
        return charFrequency.Values.All(v => v == 0);
    }
}
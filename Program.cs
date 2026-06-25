// ============================================================
//  WEEK 1 — Arrays, Strings & Complexity
//  Study Plan: 45 min/day  |  Implement → Test → Understand
// ============================================================

using System;
using System.Collections.Generic;
using System.Text;

// ────────────────────────────────────────────────────────────
//  DAY 1 — Big O Notation (Monday)
//  Goal: Recognize complexity by reading code, not memorizing
// ────────────────────────────────────────────────────────────
class Day1_BigO
{
    // O(1) — constant: always same number of steps
    public static int GetFirst(int[] arr) => arr[0];

    // O(n) — linear: steps grow with input size
    public static int FindMax(int[] arr)
    {
        int max = arr[0];
        foreach (int n in arr)           // n iterations
            if (n > max) max = n;
        return max;
    }

    // O(n²) — quadratic: nested loops
    public static bool HasDuplicateNaive(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
            for (int j = i + 1; j < arr.Length; j++)  // n * n
                if (arr[i] == arr[j]) return true;
        return false;
    }

    // O(log n) — logarithmic: halve the problem each step
    public static int BinarySearchBasic(int[] sorted, int target)
    {
        int lo = 0, hi = sorted.Length - 1;
        while (lo <= hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (sorted[mid] == target) return mid;
            else if (sorted[mid] < target) lo = mid + 1;
            else hi = mid - 1;
        }
        return -1;
    }

    // ── DRILL: Identify the Big O of these 5 snippets ──────
    // Write your answer as a comment next to each one.

    static void DrillA(int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
            sum += arr[i];
        // Big O: O(n)
    }

    static void DrillB(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
            for (int j = 0; j < arr.Length; j++)
                Console.WriteLine(arr[i] + arr[j]);
        // Big O: O(n²)
    }

    static void DrillC(int n)
    {
        while (n > 1)
            n /= 2;
        // Big O: O(1)
    }

    static void DrillD(int[] arr)
    {
        Console.WriteLine(arr[arr.Length / 2]);
        // Big O: O(1)
    }

    static void DrillE(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            int sum = 0;
            for (int j = 0; j <= i; j++)
                sum += arr[j];
            Console.WriteLine(sum);
        }
        // Big O: O(n²)
    }
}


// ────────────────────────────────────────────────────────────
//  DAY 2 — C# Arrays & Lists (Tuesday)
//  Implement 3 problems. Focus on clean C# idioms.
// ────────────────────────────────────────────────────────────
class Day2_ArraysLists
{
    // Problem 1: Reverse an array IN-PLACE (no new array)
    // Input:  [1, 2, 3, 4, 5]
    // Output: [5, 4, 3, 2, 1]
    // Complexity target: O(n) time, O(1) space
    public static void ReverseInPlace(int[] arr)
    {
        int left = 0, right = arr.Length - 1;
        while (left < right)
        {
            // TODO: swap arr[left] and arr[right], then move pointers
            int temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;
            left++;
            right--;
        }

        Array.Reverse(arr);
    }

    // Problem 2: Find max AND min in one pass
    // Input:  [3, 1, 7, 2, 9, 4]
    // Output: max=9, min=1
    // Constraint: only loop through once (O(n))
    public static (int max, int min) FindMaxMin(int[] arr)
    {
        int max = arr[0];
        int min = arr[0];
        // TODO: loop once, update both max and min
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] >= max)
            {
                max = arr[i];
            }
            if (arr[i] <= min)
            {
                min = arr[i];
            }
        }
        return (max, min);
    }

    // Problem 3: Count duplicates
    // Input:  [1, 2, 3, 2, 4, 1, 5]
    // Output: {1: 2 times, 2: 2 times}  ← only items that appear >1
    // Use Dictionary<int,int> to count frequencies
    public static Dictionary<int, int> CountDuplicates(int[] arr)
    {
        var freq = new Dictionary<int, int>();
        // TODO: count each number, then filter where count > 1
        foreach (int number in arr)
        {
            freq[number] = freq.GetValueOrDefault(number, 0) + 1;
        }
        return freq.Where(f => f.Value > 1).ToDictionary(f => f.Key, f => f.Value);
    }

    // ── BONUS: List<T> vs Array ─────────────────────────────
    // Run this to see the difference in behavior:
    public static void ArrayVsListDemo()
    {
        // Array: fixed size, faster access
        int[] fixedArr = new int[5];
        fixedArr[0] = 10;

        // List<T>: dynamic size, slightly more overhead
        var list = new List<int> { 10, 20, 30 };
        list.Add(40);       // grows automatically
        list.Remove(20);    // O(n) — has to shift elements
        list.RemoveAt(0);   // O(n) — same

        Console.WriteLine($"Array length: {fixedArr.Length}");
        Console.WriteLine($"List count: {list.Count}");
    }
}


// ────────────────────────────────────────────────────────────
//  DAY 3 — Two Pointer Technique (Wednesday)
//  Key insight: avoid O(n²) nested loops by moving 2 pointers
// ────────────────────────────────────────────────────────────
class Day3_TwoPointer
{
    // Problem 1: Is Palindrome?
    // Input:  "racecar" → true  |  "hello" → false
    // Rule: compare chars from both ends, move inward
    // Complexity: O(n) time, O(1) space
    public static bool IsPalindrome(string s)
    {
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            // TODO: if chars don't match → return false
            // else move both pointers inward
            if (!s[left].Equals(s[right]))
            {
                return false;
            }
            else
            {
                left++;
                right--;
            }

        }
        return true;
    }

    // Problem 2: Two Sum on SORTED array
    // Input: arr=[2,7,11,15], target=9
    // Output: [0, 1]  (index 0 + index 1 = 9)
    // Rule: use two pointers, NOT nested loops
    // Complexity: O(n) — beat the O(n²) naive approach
    public static int[] TwoSumSorted(int[] arr, int target)
    {
        int left = 0, right = arr.Length - 1;
        while (left < right)
        {
            int sum = arr[left] + arr[right];
            if (sum == target)
                return new[] { left, right };
            else if (sum < target)
                left++;   // need bigger sum → move left right
            else
                right--;  // need smaller sum → move right left
        }
        return new[] { -1, -1 }; // not found
    }

    // Problem 3: Remove duplicates from SORTED array in-place
    // Input:  [1, 1, 2, 3, 3, 4]
    // Output: [1, 2, 3, 4, _, _]  return count=4
    // Rule: don't use extra space (no new array or List)
    public static int RemoveDuplicatesSorted(int[] arr)
    {
        if (arr.Length == 0) return 0;
        int slow = 0;
        for (int fast = 1; fast < arr.Length; fast++)
        {
            // TODO: if arr[fast] != arr[slow], move slow forward
            // and copy arr[fast] to arr[slow]
            if (arr[fast] != arr[slow])
            {
                slow++;
                arr[slow] = arr[fast];
                
            }
        }
        return slow + 1; // length of unique part
    }
}


// ────────────────────────────────────────────────────────────
//  DAY 4 — String Manipulation (Thursday)
//  Practice C# string methods + common interview patterns
// ────────────────────────────────────────────────────────────
class Day4_Strings
{
    // Problem 1: Count vowels
    // Input:  "Hello World"
    // Output: 3  (e, o, o)
    public static int CountVowels(string s)
    {
        string vowels = "aeiouAEIOU";
        int count = 0;
        // TODO: loop through s, check if each char is in vowels
        return count;
    }

    // Problem 2: Reverse words in a sentence
    // Input:  "Hello World from Thailand"
    // Output: "Thailand from World Hello"
    // Hint: Split(" ") → Reverse → Join(" ")
    public static string ReverseWords(string s)
    {
        // TODO: split, reverse array, rejoin
        return "";
    }

    // Problem 3: Check anagram
    // Input:  "listen", "silent" → true
    // Input:  "hello", "world"  → false
    // Two words are anagrams if they have the same chars with same counts
    public static bool IsAnagram(string a, string b)
    {
        if (a.Length != b.Length) return false;
        var freq = new Dictionary<char, int>();
        // TODO:
        // 1. count chars in a (increment)
        // 2. count chars in b (decrement)
        // 3. check all values in freq == 0
        return true;
    }

    // Problem 4: Run-length compression
    // Input:  "aabcccdd"
    // Output: "a2b1c3d2"
    // Rule: only compress if result is shorter; otherwise return original
    public static string Compress(string s)
    {
        if (s.Length == 0) return s;
        var sb = new StringBuilder();
        int i = 0;
        while (i < s.Length)
        {
            char current = s[i];
            int count = 0;
            // TODO: count consecutive same chars, then append char+count
            i += count;
        }
        string result = sb.ToString();
        return result.Length < s.Length ? result : s;
    }
}


// ────────────────────────────────────────────────────────────
//  DAY 5 — Sliding Window (Friday)
//  Key insight: reuse previous computation, don't recalculate
// ────────────────────────────────────────────────────────────
class Day5_SlidingWindow
{
    // Problem 1: Max sum subarray of fixed size k
    // Input:  arr=[2,1,5,1,3,2], k=3
    // Output: 9  (subarray [5,1,3])
    // Naive O(n*k): re-sum every window → too slow
    // Sliding O(n): add new element, remove old element
    public static int MaxSumSubarrayK(int[] arr, int k)
    {
        if (arr.Length < k) return -1;

        // Build first window
        int windowSum = 0;
        for (int i = 0; i < k; i++)
            windowSum += arr[i];

        int maxSum = windowSum;

        // Slide: add next, remove first of previous window
        for (int i = k; i < arr.Length; i++)
        {
            // TODO: windowSum = windowSum + arr[i] - arr[i - k]
            // update maxSum if windowSum > maxSum
        }
        return maxSum;
    }

    // Problem 2: Longest substring WITHOUT repeating characters
    // Input:  "abcabcbb"
    // Output: 3  ("abc")
    // Input:  "bbbbb"
    // Output: 1  ("b")
    // Use variable-size window + HashSet to track current chars
    public static int LongestUniqueSubstring(string s)
    {
        var seen = new HashSet<char>();
        int left = 0, maxLen = 0;

        for (int right = 0; right < s.Length; right++)
        {
            // If s[right] already in window → shrink from left
            while (seen.Contains(s[right]))
            {
                seen.Remove(s[left]);
                left++;
            }
            // TODO: add s[right] to seen, update maxLen
        }
        return maxLen;
    }

    // Problem 3: Minimum size subarray sum (BONUS)
    // Input:  arr=[2,3,1,2,4,3], target=7
    // Output: 2  (subarray [4,3])
    // Find smallest window where sum >= target
    public static int MinSizeSubarraySum(int[] arr, int target)
    {
        int left = 0, sum = 0, minLen = int.MaxValue;
        for (int right = 0; right < arr.Length; right++)
        {
            sum += arr[right];
            while (sum >= target)
            {
                // TODO: update minLen, shrink window from left
                sum -= arr[left];
                left++;
            }
        }
        return minLen == int.MaxValue ? 0 : minLen;
    }
}


// ────────────────────────────────────────────────────────────
//  DAY 6 — Saturday HackerRank Sprint
//  Solve these 3 problems on HackerRank (timed: 60 min total)
// ────────────────────────────────────────────────────────────

// Problem links to search on HackerRank:
// 1. "Arrays - DS"                    → Easy   (20 min)
// 2. "Designer PDF Viewer"            → Easy   (20 min)  
// 3. "Repeated String"                → Easy   (20 min)
//
// Rules for the sprint:
// - Set a timer. Move on after 20 min even if stuck.
// - Write solution in C# (HackerRank supports it)
// - After submitting, read top-voted solutions to compare approach
// - Write a 2-line note: "What I did" / "What I missed"

// ────────────────────────────────────────────────────────────
//  TEST RUNNER — verify your implementations
// ────────────────────────────────────────────────────────────
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Week 1 Tests ===\n");

        // Day 1
        int[] sortedArr = { 1, 3, 5, 7, 9 };
        Console.WriteLine($"[D1] BinarySearch 7 → idx {Day1_BigO.BinarySearchBasic(sortedArr, 7)} (expect 3)");
        Console.WriteLine($"[D1] FindMax → {Day1_BigO.FindMax(sortedArr)} (expect 9)");

        // Day 2
        int[] dupeArr = { 1, 2, 3, 2, 4, 1, 5 };
        var dupes = Day2_ArraysLists.CountDuplicates(dupeArr);
        Console.WriteLine($"[D2] Duplicates found: {dupes.Count} unique keys (expect 2)");

        // Day 3
        Console.WriteLine($"[D3] IsPalindrome 'racecar' → {Day3_TwoPointer.IsPalindrome("racecar")} (expect True)");
        Console.WriteLine($"[D3] IsPalindrome 'hello'   → {Day3_TwoPointer.IsPalindrome("hello")} (expect False)");
        var twoSum = Day3_TwoPointer.TwoSumSorted(new[] { 2, 7, 11, 15 }, 9);
        Console.WriteLine($"[D3] TwoSum → [{twoSum[0]},{twoSum[1]}] (expect [0,1])");

        // Day 4
        Console.WriteLine($"[D4] CountVowels 'Hello World' → {Day4_Strings.CountVowels("Hello World")} (expect 3)");
        Console.WriteLine($"[D4] IsAnagram 'listen','silent' → {Day4_Strings.IsAnagram("listen", "silent")} (expect True)");
        Console.WriteLine($"[D4] Compress 'aabcccdd' → {Day4_Strings.Compress("aabcccdd")} (expect a2b1c3d2)");

        // Day 5
        Console.WriteLine($"[D5] MaxSumK=[2,1,5,1,3,2] k=3 → {Day5_SlidingWindow.MaxSumSubarrayK(new[] { 2, 1, 5, 1, 3, 2 }, 3)} (expect 9)");
        Console.WriteLine($"[D5] LongestUnique 'abcabcbb' → {Day5_SlidingWindow.LongestUniqueSubstring("abcabcbb")} (expect 3)");

        Console.WriteLine("\nFill in the TODOs and all tests should pass!");
    }
}

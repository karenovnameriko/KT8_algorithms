using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace KT8_algorithms;

class Program
{
    const long MOD = 1_000_000_007;
    
    static void Main(string[] args)
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    // Задача 1. Динамическое программирование:
    // для каждой платформы храним минимальную стоимость достижения.
    static void Task1()
    {
        long[] h = { 30, 10, 60, 10, 60, 50 };
        int n = h.Length;

        long[] dp = new long[n];
        dp[0] = 0;
        dp[1] = Math.Abs(h[1] - h[0]);

        for (int i = 2; i < n; i++)
        {
            long one = dp[i - 1] + Math.Abs(h[i] - h[i - 1]);
            long two = dp[i - 2] + Math.Abs(h[i] - h[i - 2]);

            dp[i] = Math.Min(one, two);
        }

        Console.WriteLine("Задача 1: " + dp[n - 1]);
    }

    // Задача 2. 0/1 Knapsack:
    // каждый предмет можно взять только один раз.
    static void Task2()
    {
        int capacity = 7;

        int[] weights = { 3, 4, 2, 5 };
        long[] values = { 4, 5, 3, 8 };

        long[] dp = new long[capacity + 1];

        for (int i = 0; i < weights.Length; i++)
        {
            for (int w = capacity; w >= weights[i]; w--)
            {
                dp[w] = Math.Max(
                    dp[w],
                    dp[w - weights[i]] + values[i]
                );
            }
        }

        Console.WriteLine("Задача 2: " + dp[capacity]);
    }

    // Задача 3. LCS:
    // находим длину наибольшей общей подпоследовательности двух строк.
    static void Task3()
    {
        string s = "abcde";
        string t = "ace";

        int[,] dp = new int[s.Length + 1, t.Length + 1];

        for (int i = 1; i <= s.Length; i++)
        {
            for (int j = 1; j <= t.Length; j++)
            {
                if (s[i - 1] == t[j - 1])
                {
                    dp[i, j] = dp[i - 1, j - 1] + 1;
                }
                else
                {
                    dp[i, j] = Math.Max(
                        dp[i - 1, j],
                        dp[i, j - 1]
                    );
                }
            }
        }

        Console.WriteLine("Задача 3: " + dp[s.Length, t.Length]);
    }

    // Задача 4. Unbounded Knapsack:
    // каждый тип груза можно использовать неограниченное количество раз.
    // При одинаковой прибыли выбираем меньшее количество грузов.
    static void Task4()
    {
        int capacity = 10;

        int[] weights = { 3, 4, 2 };
        long[] profits = { 5, 7, 3 };

        long[] dp = new long[capacity + 1];
        int[] count = new int[capacity + 1];

        Array.Fill(dp, long.MinValue);
        Array.Fill(count, int.MaxValue);

        dp[0] = 0;
        count[0] = 0;

        for (int w = 1; w <= capacity; w++)
        {
            for (int i = 0; i < weights.Length; i++)
            {
                if (w < weights[i])
                    continue;

                int previous = w - weights[i];

                if (dp[previous] == long.MinValue)
                    continue;

                long newProfit = dp[previous] + profits[i];
                int newCount = count[previous] + 1;

                if (newProfit > dp[w] ||
                    (newProfit == dp[w] && newCount < count[w]))
                {
                    dp[w] = newProfit;
                    count[w] = newCount;
                }
            }
        }

        Console.WriteLine("Задача 4:");

        if (dp[capacity] == long.MinValue)
            Console.WriteLine("-1");
        else
            Console.WriteLine($"{dp[capacity]} {count[capacity]}");
    }

    // Задача 5. LIS + Fenwick Tree:
    // храним максимальную длину возрастающей подпоследовательности
    // и количество способов получить эту длину.
    static void Task5()
    {
        int[] a = { 1, 3, 5, 4, 7 };

        int[] sorted = a.Distinct().OrderBy(x => x).ToArray();
        int n = sorted.Length;

        int[] lengths = new int[n + 1];
        long[] counts = new long[n + 1];

        for (int i = 0; i < a.Length; i++)
        {
            int rank = Array.BinarySearch(sorted, a[i]) + 1;

            (int length, long count) = Query(
                rank - 1, lengths, counts
            );

            if (length == 0)
                count = 1;

            Update(
                rank,
                length + 1,
                count,
                lengths,
                counts
            );
        }

        (int answerLength, long answerCount) =
            Query(n, lengths, counts);

        Console.WriteLine(
            $"Задача 5: {answerLength} {answerCount}"
        );
    }

    static (int Length, long Count) Query(
        int index,
        int[] lengths,
        long[] counts)
    {
        int bestLength = 0;
        long bestCount = 0;

        while (index > 0)
        {
            if (lengths[index] > bestLength)
            {
                bestLength = lengths[index];
                bestCount = counts[index];
            }
            else if (lengths[index] == bestLength)
            {
                bestCount = (bestCount + counts[index]) % MOD;
            }

            index -= index & -index;
        }

        return (bestLength, bestCount);
    }

    static void Update(
        int index,
        int length,
        long count,
        int[] lengths,
        long[] counts)
    {
        while (index < lengths.Length)
        {
            if (length > lengths[index])
            {
                lengths[index] = length;
                counts[index] = count;
            }
            else if (length == lengths[index])
            {
                counts[index] = (counts[index] + count) % MOD;
            }

            index += index & -index;
        }
    }

    // Задача 6. Shortest Common Supersequence:
    // строим кратчайшую общую надпоследовательность,
    // при равной длине выбираем лексикографически меньший символ.
    static void Task6()
    {
        string s = "abac";
        string t = "cab";

        int n = s.Length;
        int m = t.Length;

        int[,] dp = new int[n + 1, m + 1];

        for (int i = n; i >= 0; i--)
            dp[i, m] = n - i;

        for (int j = m; j >= 0; j--)
            dp[n, j] = m - j;

        for (int i = n - 1; i >= 0; i--)
        {
            for (int j = m - 1; j >= 0; j--)
            {
                if (s[i] == t[j])
                {
                    dp[i, j] = 1 + dp[i + 1, j + 1];
                }
                else
                {
                    dp[i, j] = 1 + Math.Min(
                        dp[i + 1, j],
                        dp[i, j + 1]
                    );
                }
            }
        }

        StringBuilder result = new StringBuilder();

        int x = 0;
        int y = 0;

        while (x < n && y < m)
        {
            if (s[x] == t[y])
            {
                result.Append(s[x]);
                x++;
                y++;
            }
            else if (dp[x + 1, y] < dp[x, y + 1])
            {
                result.Append(s[x]);
                x++;
            }
            else if (dp[x + 1, y] > dp[x, y + 1])
            {
                result.Append(t[y]);
                y++;
            }
            else if (s[x] < t[y])
            {
                result.Append(s[x]);
                x++;
            }
            else
            {
                result.Append(t[y]);
                y++;
            }
        }

        while (x < n)
            result.Append(s[x++]);

        while (y < m)
            result.Append(t[y++]);

        Console.WriteLine("Задача 6: " + result);
    }
}

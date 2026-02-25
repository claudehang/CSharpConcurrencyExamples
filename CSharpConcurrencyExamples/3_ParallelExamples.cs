using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Demonstrates Parallel programming for CPU-bound work
/// Key Points:
/// - Parallel.For/ForEach for data parallelism
/// - PLINQ (Parallel LINQ) for parallel queries
/// - ParallelOptions for controlling degree of parallelism
/// - Thread-safe operations in parallel loops
/// </summary>
public static class ParallelExamples
{
    public static void RunExamples()
    {
        Console.WriteLine("\n=== PARALLEL PROGRAMMING EXAMPLES ===\n");

        // Example 1: Parallel.For
        Console.WriteLine("1. Parallel.For:");
        ParallelForExample();

        // Example 2: Parallel.ForEach
        Console.WriteLine("\n2. Parallel.ForEach:");
        ParallelForEachExample();

        // Example 3: PLINQ
        Console.WriteLine("\n3. PLINQ (Parallel LINQ):");
        PlinqExample();

        // Example 4: Controlling parallelism
        Console.WriteLine("\n4. Controlling Degree of Parallelism:");
        ParallelOptionsExample();

        // Example 5: Thread-safe aggregation
        Console.WriteLine("\n5. Thread-Safe Aggregation:");
        ThreadSafeAggregation();
    }

    private static void ParallelForExample()
    {
        Console.WriteLine("Processing array in parallel...");
        var numbers = Enumerable.Range(1, 10).ToArray();
        var results = new int[numbers.Length];

        var startTime = DateTime.Now;

        // Parallel.For processes iterations in parallel
        Parallel.For(0, numbers.Length, i =>
        {
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Processing index {i}");
            Thread.Sleep(200); // Simulate work
            results[i] = numbers[i] * numbers[i];
        });

        var elapsed = (DateTime.Now - startTime).TotalMilliseconds;
        Console.WriteLine($"Results: [{string.Join(", ", results)}]");
        Console.WriteLine($"Completed in {elapsed}ms");
    }

    private static void ParallelForEachExample()
    {
        var files = new[] { "file1.txt", "file2.txt", "file3.txt", "file4.txt" };

        Console.WriteLine("Processing files in parallel...");

        Parallel.ForEach(files, file =>
        {
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Processing {file}");
            Thread.Sleep(500); // Simulate file processing
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Completed {file}");
        });

        Console.WriteLine("All files processed!");
    }

    private static void PlinqExample()
    {
        var numbers = Enumerable.Range(1, 1000).ToArray();

        Console.WriteLine("Finding prime numbers using PLINQ...");
        var startTime = DateTime.Now;

        // Sequential LINQ
        var sequentialPrimes = numbers.Where(IsPrime).ToList();
        var sequentialTime = (DateTime.Now - startTime).TotalMilliseconds;

        // Parallel LINQ
        startTime = DateTime.Now;
        var parallelPrimes = numbers
            .AsParallel()
            .Where(IsPrime)
            .ToList();
        var parallelTime = (DateTime.Now - startTime).TotalMilliseconds;

        Console.WriteLine($"Found {sequentialPrimes.Count} primes");
        Console.WriteLine($"Sequential: {sequentialTime}ms");
        Console.WriteLine($"Parallel: {parallelTime}ms");
        Console.WriteLine($"Speedup: {sequentialTime / parallelTime:F2}x");

        // PLINQ with ordering
        Console.WriteLine("\nPLINQ with ordering:");
        var orderedResults = Enumerable.Range(1, 10)
            .AsParallel()
            .AsOrdered() // Maintain order
            .Select(x =>
            {
                Thread.Sleep(100);
                return x * x;
            })
            .ToList();

        Console.WriteLine($"Ordered results: [{string.Join(", ", orderedResults)}]");
    }

    private static void ParallelOptionsExample()
    {
        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 2 // Limit to 2 threads
        };

        Console.WriteLine("Limited to 2 parallel threads:");
        Parallel.For(0, 6, options, i =>
        {
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Processing {i}");
            Thread.Sleep(500);
        });

        Console.WriteLine("\nDefault parallelism (uses all cores):");
        Parallel.For(0, 6, i =>
        {
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Processing {i}");
            Thread.Sleep(500);
        });
    }

    private static void ThreadSafeAggregation()
    {
        var numbers = Enumerable.Range(1, 100).ToArray();

        // Wrong way - race condition!
        int unsafeSum = 0;
        Parallel.ForEach(numbers, num =>
        {
            unsafeSum += num; // NOT thread-safe!
        });
        Console.WriteLine($"Unsafe sum (incorrect): {unsafeSum}");

        // Right way 1 - Using lock
        int safeSum = 0;
        object lockObj = new object();
        Parallel.ForEach(numbers, num =>
        {
            lock (lockObj)
            {
                safeSum += num;
            }
        });
        Console.WriteLine($"Safe sum with lock: {safeSum}");

        // Right way 2 - Using Interlocked
        int interlockedSum = 0;
        Parallel.ForEach(numbers, num =>
        {
            Interlocked.Add(ref interlockedSum, num);
        });
        Console.WriteLine($"Safe sum with Interlocked: {interlockedSum}");

        // Right way 3 - Using thread-local storage (best performance)
        int threadLocalSum = 0;
        Parallel.ForEach(
            numbers,
            () => 0, // Initialize thread-local storage
            (num, state, localSum) => localSum + num, // Accumulate locally
            localSum => Interlocked.Add(ref threadLocalSum, localSum) // Combine results
        );
        Console.WriteLine($"Safe sum with thread-local: {threadLocalSum}");

        // Right way 4 - Using PLINQ
        var plinqSum = numbers.AsParallel().Sum();
        Console.WriteLine($"PLINQ sum: {plinqSum}");

        Console.WriteLine($"Expected sum: {numbers.Sum()}");
    }

    private static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        var boundary = (int)Math.Floor(Math.Sqrt(number));
        for (int i = 3; i <= boundary; i += 2)
        {
            if (number % i == 0) return false;
        }

        return true;
    }
}

using System;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Demonstrates async/await fundamentals
/// Key Points:
/// - async methods return Task or Task<T>
/// - await suspends execution until the task completes
/// - async/await doesn't create threads (it's about asynchronous operations)
/// - Execution continues on a captured context (unless ConfigureAwait(false))
/// </summary>
public static class AsyncAwaitExamples
{
    public static async Task RunExamples()
    {
        Console.WriteLine("\n=== ASYNC/AWAIT EXAMPLES ===\n");

        // Example 1: Basic async/await
        Console.WriteLine("1. Basic Async/Await:");
        await BasicAsyncAwait();

        // Example 2: Async with return value
        Console.WriteLine("\n2. Async with Return Value:");
        var result = await GetDataAsync();
        Console.WriteLine($"Result: {result}");

        // Example 3: Multiple async operations in sequence
        Console.WriteLine("\n3. Sequential Async Operations:");
        await SequentialOperations();

        // Example 4: Multiple async operations in parallel
        Console.WriteLine("\n4. Parallel Async Operations:");
        await ParallelOperations();

        // Example 5: ConfigureAwait
        Console.WriteLine("\n5. ConfigureAwait(false):");
        await ConfigureAwaitExample();
    }

    // Basic async method
    private static async Task BasicAsyncAwait()
    {
        Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Starting operation...");

        // Simulate async I/O operation (e.g., file read, HTTP request)
        await Task.Delay(1000); // Delays without blocking the thread

        Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Operation completed!");
    }

    // Async method with return value
    private static async Task<string> GetDataAsync()
    {
        Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Fetching data...");
        await Task.Delay(1500);
        return "Data retrieved successfully";
    }

    // Sequential execution - operations wait for each other
    private static async Task SequentialOperations()
    {
        var startTime = DateTime.Now;

        var result1 = await FetchFromDatabase(1);
        var result2 = await FetchFromDatabase(2);
        var result3 = await FetchFromDatabase(3);

        var elapsed = (DateTime.Now - startTime).TotalSeconds;
        Console.WriteLine($"Results: {result1}, {result2}, {result3}");
        Console.WriteLine($"Sequential execution took: {elapsed:F2}s");
    }

    // Parallel execution - operations run concurrently
    private static async Task ParallelOperations()
    {
        var startTime = DateTime.Now;

        // Start all tasks at once
        var task1 = FetchFromDatabase(1);
        var task2 = FetchFromDatabase(2);
        var task3 = FetchFromDatabase(3);

        // Wait for all to complete
        var results = await Task.WhenAll(task1, task2, task3);

        var elapsed = (DateTime.Now - startTime).TotalSeconds;
        Console.WriteLine($"Results: {string.Join(", ", results)}");
        Console.WriteLine($"Parallel execution took: {elapsed:F2}s");
    }

    // ConfigureAwait(false) - don't capture context (useful in libraries)
    private static async Task ConfigureAwaitExample()
    {
        Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Before await");

        // ConfigureAwait(false) means we don't need to resume on the original context
        await Task.Delay(500).ConfigureAwait(false);

        Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] After await with ConfigureAwait(false)");
        Console.WriteLine("Note: Thread ID may differ - we didn't capture the synchronization context");
    }

    // Helper method simulating database fetch
    private static async Task<string> FetchFromDatabase(int id)
    {
        await Task.Delay(1000); // Simulate I/O delay
        return $"Record-{id}";
    }
}

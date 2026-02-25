using System;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Demonstrates Task Parallel Library (TPL) features
/// Key Points:
/// - Task represents an asynchronous operation
/// - Task.Run() queues work on the thread pool
/// - Task.WhenAll/WhenAny for coordinating multiple tasks
/// - Task.FromResult for creating already-completed tasks
/// - Task continuations with ContinueWith
/// </summary>
public static class TaskExamples
{
    public static async Task RunExamples()
    {
        Console.WriteLine("\n=== TASK PARALLEL LIBRARY EXAMPLES ===\n");

        // Example 1: Task.Run for CPU-bound work
        Console.WriteLine("1. Task.Run for CPU-Bound Work:");
        await TaskRunExample();

        // Example 2: Task.WhenAll - wait for all tasks
        Console.WriteLine("\n2. Task.WhenAll:");
        await TaskWhenAllExample();

        // Example 3: Task.WhenAny - wait for first completion
        Console.WriteLine("\n3. Task.WhenAny:");
        await TaskWhenAnyExample();

        // Example 4: Task continuations
        Console.WriteLine("\n4. Task Continuations:");
        await TaskContinuationExample();

        // Example 5: Task.FromResult
        Console.WriteLine("\n5. Task.FromResult:");
        await TaskFromResultExample();

        // Example 6: Exception handling
        Console.WriteLine("\n6. Exception Handling:");
        await TaskExceptionHandling();
    }

    private static async Task TaskRunExample()
    {
        Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Main thread");

        // Task.Run offloads work to thread pool
        var result = await Task.Run(() =>
        {
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Computing on thread pool");
            Thread.Sleep(1000); // Simulate CPU work
            return CalculateFibonacci(20);
        });

        Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] Result: {result}");
    }

    private static async Task TaskWhenAllExample()
    {
        var tasks = new List<Task<int>>
        {
            ComputeAsync("Task1", 1000, 10),
            ComputeAsync("Task2", 1500, 20),
            ComputeAsync("Task3", 800, 30)
        };

        // Wait for all tasks to complete
        int[] results = await Task.WhenAll(tasks);

        Console.WriteLine($"All tasks completed. Results: {string.Join(", ", results)}");
    }

    private static async Task TaskWhenAnyExample()
    {
        var tasks = new List<Task<string>>
        {
            SimulateApiCall("API-1", 2000),
            SimulateApiCall("API-2", 1000),
            SimulateApiCall("API-3", 1500)
        };

        // Wait for the first task to complete
        var completedTask = await Task.WhenAny(tasks);
        var result = await completedTask;

        Console.WriteLine($"First to complete: {result}");
        Console.WriteLine("Other tasks are still running in background...");
    }

    private static async Task TaskContinuationExample()
    {
        var task = Task.Run(() =>
        {
            Console.WriteLine("Step 1: Initial computation");
            Thread.Sleep(1000);
            return 42;
        });

        // ContinueWith adds a continuation
        var continuation = task.ContinueWith(previousTask =>
        {
            var result = previousTask.Result;
            Console.WriteLine($"Step 2: Processing result {result}");
            return result * 2;
        });

        var finalResult = await continuation;
        Console.WriteLine($"Final result: {finalResult}");
    }

    private static async Task TaskFromResultExample()
    {
        // Returns an already-completed task (useful for caching)
        var cachedTask = GetCachedDataAsync("user123");
        var result = await cachedTask;
        Console.WriteLine($"Got cached result: {result}");
    }

    private static async Task TaskExceptionHandling()
    {
        try
        {
            // Start multiple tasks, one will fail
            var tasks = new List<Task>
            {
                Task.Run(() => { Thread.Sleep(1000); Console.WriteLine("Task 1 succeeded"); }),
                Task.Run(() => { Thread.Sleep(500); throw new InvalidOperationException("Task 2 failed!"); }),
                Task.Run(() => { Thread.Sleep(1500); Console.WriteLine("Task 3 succeeded"); })
            };

            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            // Task.WhenAll throws the first exception
            Console.WriteLine($"Caught exception: {ex.Message}");
        }

        // To handle all exceptions
        Console.WriteLine("\nHandling all exceptions:");
        var moreTasks = new List<Task>
        {
            Task.Run(() => throw new ArgumentException("Error 1")),
            Task.Run(() => throw new InvalidOperationException("Error 2"))
        };

        try
        {
            await Task.WhenAll(moreTasks);
        }
        catch
        {
            // Check each task for exceptions
            foreach (var task in moreTasks)
            {
                if (task.Exception != null)
                {
                    foreach (var innerEx in task.Exception.InnerExceptions)
                    {
                        Console.WriteLine($"Task exception: {innerEx.Message}");
                    }
                }
            }
        }
    }

    // Helper methods
    private static int CalculateFibonacci(int n)
    {
        if (n <= 1) return n;
        return CalculateFibonacci(n - 1) + CalculateFibonacci(n - 2);
    }

    private static async Task<int> ComputeAsync(string name, int delay, int result)
    {
        Console.WriteLine($"{name} started");
        await Task.Delay(delay);
        Console.WriteLine($"{name} completed");
        return result;
    }

    private static async Task<string> SimulateApiCall(string apiName, int delay)
    {
        await Task.Delay(delay);
        return $"{apiName} responded after {delay}ms";
    }

    private static Task<string> GetCachedDataAsync(string key)
    {
        // Return already-completed task (no actual async work)
        return Task.FromResult($"Cached data for {key}");
    }
}

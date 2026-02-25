using System;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Demonstrates common concurrency pitfalls and solutions
/// Key Points:
/// - Deadlocks and how to avoid them
/// - Race conditions
/// - Async void (don't use it!)
/// - Not using ConfigureAwait in libraries
/// - Blocking async code with .Result or .Wait()
/// </summary>
public static class PitfallsExamples
{
    public static async Task RunExamples()
    {
        Console.WriteLine("\n=== COMMON PITFALLS & SOLUTIONS ===\n");

        // Example 1: Deadlock (commented out to prevent hanging)
        Console.WriteLine("1. Deadlock Scenario (demonstration):");
        DeadlockExplanation();

        // Example 2: Race condition
        Console.WriteLine("\n2. Race Condition:");
        await RaceConditionExample();

        // Example 3: Async void pitfall
        Console.WriteLine("\n3. Async Void Pitfall:");
        AsyncVoidPitfall();

        // Example 4: Blocking async code
        Console.WriteLine("\n4. Blocking Async Code:");
        BlockingAsyncCodePitfall();

        // Example 5: Proper exception handling
        Console.WriteLine("\n5. Exception Handling:");
        await ExceptionHandlingExample();
    }

    private static void DeadlockExplanation()
    {
        Console.WriteLine("Deadlock occurs when two operations wait for each other:");
        Console.WriteLine(@"
// WRONG - This deadlocks in UI/ASP.NET contexts:
var result = SomeAsyncMethod().Result; // Blocks calling thread

SomeAsyncMethod() tries to resume on the blocked thread -> DEADLOCK!

Solutions:
1. Use await instead of .Result/.Wait()
2. Use ConfigureAwait(false) in library code
3. Don't mix sync and async code
");

        // Demonstrate the safe way
        Console.WriteLine("Safe approach:");
        var result = GetDataSafelyAsync().GetAwaiter().GetResult();
        Console.WriteLine($"Result: {result}");
    }

    private static async Task<string> GetDataSafelyAsync()
    {
        // ConfigureAwait(false) prevents deadlock
        await Task.Delay(100).ConfigureAwait(false);
        return "Data retrieved safely";
    }

    private static async Task RaceConditionExample()
    {
        Console.WriteLine("Race condition with shared state:");

        // WRONG - race condition
        int counter = 0;
        var tasks = Enumerable.Range(0, 1000).Select(_ =>
            Task.Run(() => counter++) // NOT thread-safe!
        );
        await Task.WhenAll(tasks);
        Console.WriteLine($"Unsafe counter: {counter} (should be 1000, but often less!)");

        // RIGHT - thread-safe
        int safeCounter = 0;
        var safeTasks = Enumerable.Range(0, 1000).Select(_ =>
            Task.Run(() => Interlocked.Increment(ref safeCounter))
        );
        await Task.WhenAll(safeTasks);
        Console.WriteLine($"Safe counter: {safeCounter} (always 1000)");
    }

    private static void AsyncVoidPitfall()
    {
        Console.WriteLine("async void is dangerous (except for event handlers):");
        Console.WriteLine(@"
// WRONG:
async void ProcessData() // Can't await, exceptions not caught
{
    await Task.Delay(100);
    throw new Exception(); // Crashes the app!
}

// RIGHT:
async Task ProcessDataAsync() // Can be awaited, exceptions propagate
{
    await Task.Delay(100);
    throw new Exception(); // Caught by caller
}
");

        Console.WriteLine("The only valid use case for async void is event handlers:");
        Console.WriteLine("private async void Button_Click(object sender, EventArgs e)");
    }

    private static void BlockingAsyncCodePitfall()
    {
        Console.WriteLine("Blocking async code can cause deadlocks and thread pool starvation:");
        Console.WriteLine(@"
// WRONG approaches:
var result1 = asyncMethod().Result;       // Blocks thread
var result2 = asyncMethod().GetAwaiter().GetResult(); // Also blocks
Task.WaitAll(asyncMethod());             // Blocks thread

// RIGHT approaches:
var result = await asyncMethod();        // Async all the way
");

        // Demonstrate thread pool starvation
        Console.WriteLine("\nDemonstrating better approach:");
        RunAsyncProperlyAsync().Wait(); // Only OK in console app Main
    }

    private static async Task RunAsyncProperlyAsync()
    {
        var result = await FetchDataAsync();
        Console.WriteLine($"Result: {result}");
    }

    private static async Task<string> FetchDataAsync()
    {
        await Task.Delay(500);
        return "Data fetched";
    }

    private static async Task ExceptionHandlingExample()
    {
        Console.WriteLine("Proper exception handling in async code:");

        // Example 1: Single task
        try
        {
            await FailingTaskAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Caught exception: {ex.Message}");
        }

        // Example 2: Multiple tasks - only first exception is thrown
        Console.WriteLine("\nMultiple tasks with WhenAll:");
        try
        {
            await Task.WhenAll(
                FailingTaskAsync("Task1"),
                FailingTaskAsync("Task2"),
                Task.Delay(100)
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"First exception caught: {ex.Message}");
        }

        // Example 3: Catching all exceptions
        Console.WriteLine("\nCatching all exceptions:");
        var tasks = new[]
        {
            FailingTaskAsync("A"),
            FailingTaskAsync("B"),
            FailingTaskAsync("C")
        };

        var allTasks = Task.WhenAll(tasks);
        try
        {
            await allTasks;
        }
        catch
        {
            if (allTasks.Exception != null)
            {
                foreach (var ex in allTasks.Exception.InnerExceptions)
                {
                    Console.WriteLine($"  Exception: {ex.Message}");
                }
            }
        }
    }

    private static async Task FailingTaskAsync(string? name = null)
    {
        await Task.Delay(100);
        throw new InvalidOperationException($"Task {name ?? "default"} failed!");
    }
}

using System;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Demonstrates cancellation patterns using CancellationToken
/// Key Points:
/// - CancellationTokenSource creates cancellation tokens
/// - Pass tokens to async operations for cooperative cancellation
/// - Check token.IsCancellationRequested periodically
/// - token.ThrowIfCancellationRequested() throws OperationCanceledException
/// - Linked tokens for hierarchical cancellation
/// - Timeout-based cancellation
/// </summary>
public static class CancellationExamples
{
    public static async Task RunExamples()
    {
        Console.WriteLine("\n=== CANCELLATION TOKEN EXAMPLES ===\n");

        // Example 1: Basic cancellation
        Console.WriteLine("1. Basic Cancellation:");
        await BasicCancellationExample();

        // Example 2: Cancellation with timeout
        Console.WriteLine("\n2. Cancellation with Timeout:");
        await TimeoutCancellationExample();

        // Example 3: Linked cancellation tokens
        Console.WriteLine("\n3. Linked Cancellation Tokens:");
        await LinkedTokensExample();

        // Example 4: Cancellation callback
        Console.WriteLine("\n4. Cancellation Callbacks:");
        await CancellationCallbackExample();
    }

    private static async Task BasicCancellationExample()
    {
        var cts = new CancellationTokenSource();

        // Start a long-running task
        var task = LongRunningOperation(cts.Token);

        // Cancel after 2 seconds
        await Task.Delay(2000);
        Console.WriteLine("Requesting cancellation...");
        cts.Cancel();

        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation was cancelled");
        }

        cts.Dispose();
    }

    private static async Task TimeoutCancellationExample()
    {
        // Automatically cancel after timeout
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

        try
        {
            await DownloadDataAsync("https://example.com", cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Download timed out after 3 seconds");
        }
    }

    private static async Task LinkedTokensExample()
    {
        // Create a parent cancellation source
        using var parentCts = new CancellationTokenSource();

        // Create a child token that cancels when either parent cancels or after 5 seconds
        using var childCts = CancellationTokenSource.CreateLinkedTokenSource(
            parentCts.Token,
            new CancellationTokenSource(5000).Token
        );

        var task1 = WorkerAsync("Worker1", childCts.Token);
        var task2 = WorkerAsync("Worker2", childCts.Token);

        // Cancel parent after 2 seconds
        await Task.Delay(2000);
        Console.WriteLine("Cancelling all workers via parent token...");
        parentCts.Cancel();

        try
        {
            await Task.WhenAll(task1, task2);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("All workers cancelled");
        }
    }

    private static async Task CancellationCallbackExample()
    {
        using var cts = new CancellationTokenSource();

        // Register a callback when cancellation is requested
        using var registration = cts.Token.Register(() =>
        {
            Console.WriteLine("Cancellation callback: Cleanup resources");
        });

        var task = ProcessDataAsync(cts.Token);

        await Task.Delay(1500);
        cts.Cancel();

        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Processing cancelled");
        }
    }

    // Helper methods
    private static async Task LongRunningOperation(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            // Check for cancellation
            token.ThrowIfCancellationRequested();

            Console.WriteLine($"Working... step {i}/10");
            await Task.Delay(500, token);
        }

        Console.WriteLine("Operation completed!");
    }

    private static async Task DownloadDataAsync(string url, CancellationToken token)
    {
        Console.WriteLine($"Downloading from {url}...");

        for (int i = 0; i < 100; i++)
        {
            if (token.IsCancellationRequested)
            {
                Console.WriteLine("Download cancelled by user");
                token.ThrowIfCancellationRequested();
            }

            // Simulate download progress
            await Task.Delay(100, token);

            if (i % 10 == 0)
            {
                Console.WriteLine($"Progress: {i}%");
            }
        }

        Console.WriteLine("Download completed!");
    }

    private static async Task WorkerAsync(string name, CancellationToken token)
    {
        try
        {
            while (true)
            {
                token.ThrowIfCancellationRequested();
                Console.WriteLine($"[{name}] Working...");
                await Task.Delay(500, token);
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"[{name}] Stopped");
            throw;
        }
    }

    private static async Task ProcessDataAsync(CancellationToken token)
    {
        try
        {
            for (int i = 1; i <= 5; i++)
            {
                token.ThrowIfCancellationRequested();
                Console.WriteLine($"Processing batch {i}...");
                await Task.Delay(500, token);
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Cleaning up...");
            throw;
        }
    }
}

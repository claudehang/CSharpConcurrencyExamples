using System;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Demonstrates thread synchronization primitives
/// Key Points:
/// - lock statement for mutual exclusion
/// - Monitor for advanced locking
/// - Semaphore/SemaphoreSlim for limiting concurrent access
/// - Mutex for cross-process synchronization
/// - ReaderWriterLockSlim for reader-writer scenarios
/// </summary>
public static class SynchronizationExamples
{
    public static async Task RunExamples()
    {
        Console.WriteLine("\n=== SYNCHRONIZATION EXAMPLES ===\n");

        // Example 1: lock statement
        Console.WriteLine("1. Lock Statement:");
        await LockExample();

        // Example 2: Monitor
        Console.WriteLine("\n2. Monitor:");
        MonitorExample();

        // Example 3: SemaphoreSlim
        Console.WriteLine("\n3. SemaphoreSlim:");
        await SemaphoreExample();

        // Example 4: ReaderWriterLockSlim
        Console.WriteLine("\n4. ReaderWriterLockSlim:");
        ReaderWriterLockExample();

        // Example 5: Interlocked
        Console.WriteLine("\n5. Interlocked Operations:");
        InterlockedExample();
    }

    private static async Task LockExample()
    {
        var counter = new ThreadSafeCounter();

        // Start multiple tasks that increment the counter
        var tasks = new List<Task>();
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (int j = 0; j < 1000; j++)
                {
                    counter.Increment();
                }
            }));
        }

        await Task.WhenAll(tasks);
        Console.WriteLine($"Final counter value: {counter.Value} (expected: 10000)");
    }

    private static void MonitorExample()
    {
        var queue = new ProducerConsumerQueue();

        // Producer task
        var producer = Task.Run(() =>
        {
            for (int i = 1; i <= 5; i++)
            {
                queue.Enqueue(i);
                Console.WriteLine($"[Producer] Enqueued: {i}");
                Thread.Sleep(500);
            }
        });

        // Consumer tasks
        var consumer1 = Task.Run(() =>
        {
            for (int i = 0; i < 3; i++)
            {
                var item = queue.Dequeue();
                Console.WriteLine($"[Consumer1] Dequeued: {item}");
            }
        });

        var consumer2 = Task.Run(() =>
        {
            for (int i = 0; i < 2; i++)
            {
                var item = queue.Dequeue();
                Console.WriteLine($"[Consumer2] Dequeued: {item}");
            }
        });

        Task.WaitAll(producer, consumer1, consumer2);
    }

    private static async Task SemaphoreExample()
    {
        // Allow maximum 3 concurrent operations
        var semaphore = new SemaphoreSlim(3, 3);

        var tasks = new List<Task>();
        for (int i = 1; i <= 8; i++)
        {
            int taskId = i;
            tasks.Add(Task.Run(async () =>
            {
                Console.WriteLine($"[Task {taskId}] Waiting to enter...");
                await semaphore.WaitAsync();

                try
                {
                    Console.WriteLine($"[Task {taskId}] Entered! (Active: {4 - semaphore.CurrentCount})");
                    await Task.Delay(2000); // Simulate work
                    Console.WriteLine($"[Task {taskId}] Leaving...");
                }
                finally
                {
                    semaphore.Release();
                }
            }));
        }

        await Task.WhenAll(tasks);
    }

    private static void ReaderWriterLockExample()
    {
        var cache = new ThreadSafeCache();

        // Multiple readers
        var readers = Enumerable.Range(1, 5).Select(i =>
            Task.Run(() =>
            {
                var value = cache.Read("key1");
                Console.WriteLine($"[Reader {i}] Read: {value}");
            })
        ).ToList();

        // Single writer
        var writer = Task.Run(() =>
        {
            Thread.Sleep(100); // Let readers start first
            cache.Write("key1", "Updated Value");
            Console.WriteLine("[Writer] Updated key1");
        });

        Task.WaitAll(readers.Concat(new[] { writer }).ToArray());
    }

    private static void InterlockedExample()
    {
        long counter = 0;

        // Start multiple threads incrementing the counter
        var tasks = Enumerable.Range(0, 10).Select(_ =>
            Task.Run(() =>
            {
                for (int i = 0; i < 10000; i++)
                {
                    Interlocked.Increment(ref counter);
                }
            })
        ).ToArray();

        Task.WaitAll(tasks);
        Console.WriteLine($"Final counter: {counter} (expected: 100000)");

        // Compare and swap
        long value = 100;
        long result = Interlocked.CompareExchange(ref value, 200, 100);
        Console.WriteLine($"CompareExchange: original={result}, new value={value}");
    }
}

// Helper classes
class ThreadSafeCounter
{
    private readonly object _lock = new object();
    private int _value;

    public int Value => _value;

    public void Increment()
    {
        lock (_lock)
        {
            _value++;
        }
    }
}

class ProducerConsumerQueue
{
    private readonly Queue<int> _queue = new Queue<int>();
    private readonly object _lock = new object();

    public void Enqueue(int item)
    {
        lock (_lock)
        {
            _queue.Enqueue(item);
            Monitor.Pulse(_lock); // Signal waiting threads
        }
    }

    public int Dequeue()
    {
        lock (_lock)
        {
            while (_queue.Count == 0)
            {
                Monitor.Wait(_lock); // Wait until item available
            }

            return _queue.Dequeue();
        }
    }
}

class ThreadSafeCache
{
    private readonly Dictionary<string, string> _cache = new Dictionary<string, string>
    {
        ["key1"] = "Initial Value"
    };
    private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

    public string Read(string key)
    {
        _lock.EnterReadLock();
        try
        {
            Thread.Sleep(500); // Simulate read operation
            return _cache.TryGetValue(key, out var value) ? value : "Not found";
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public void Write(string key, string value)
    {
        _lock.EnterWriteLock();
        try
        {
            Thread.Sleep(1000); // Simulate write operation
            _cache[key] = value;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }
}

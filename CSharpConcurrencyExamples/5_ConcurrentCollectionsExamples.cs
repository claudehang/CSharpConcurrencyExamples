using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Demonstrates thread-safe concurrent collections
/// Key Points:
/// - ConcurrentDictionary for thread-safe key-value pairs
/// - ConcurrentQueue for FIFO operations
/// - ConcurrentStack for LIFO operations
/// - ConcurrentBag for unordered collections
/// - BlockingCollection for producer-consumer scenarios
/// </summary>
public static class ConcurrentCollectionsExamples
{
    public static void RunExamples()
    {
        Console.WriteLine("\n=== CONCURRENT COLLECTIONS EXAMPLES ===\n");

        // Example 1: ConcurrentDictionary
        Console.WriteLine("1. ConcurrentDictionary:");
        ConcurrentDictionaryExample();

        // Example 2: ConcurrentQueue
        Console.WriteLine("\n2. ConcurrentQueue:");
        ConcurrentQueueExample();

        // Example 3: ConcurrentBag
        Console.WriteLine("\n3. ConcurrentBag:");
        ConcurrentBagExample();

        // Example 4: BlockingCollection
        Console.WriteLine("\n4. BlockingCollection:");
        BlockingCollectionExample();
    }

    private static void ConcurrentDictionaryExample()
    {
        var dict = new ConcurrentDictionary<string, int>();

        // Multiple threads adding/updating values
        var tasks = Enumerable.Range(1, 5).Select(i =>
            Task.Run(() =>
            {
                // AddOrUpdate - atomic add or update
                dict.AddOrUpdate(
                    key: $"key{i % 3}",
                    addValue: 1,
                    updateValueFactory: (key, oldValue) => oldValue + 1
                );

                // GetOrAdd - atomic get or add
                var value = dict.GetOrAdd($"key{i}", i * 10);
                Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] key{i} = {value}");

                // TryUpdate - conditional update
                dict.TryUpdate($"key{i % 3}", 100, 2);
            })
        ).ToArray();

        Task.WaitAll(tasks);

        Console.WriteLine("\nFinal dictionary contents:");
        foreach (var kvp in dict.OrderBy(x => x.Key))
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }
    }

    private static void ConcurrentQueueExample()
    {
        var queue = new ConcurrentQueue<string>();

        // Multiple producers
        var producers = Enumerable.Range(1, 3).Select(i =>
            Task.Run(() =>
            {
                for (int j = 1; j <= 3; j++)
                {
                    var item = $"Item-{i}-{j}";
                    queue.Enqueue(item);
                    Console.WriteLine($"[Producer {i}] Enqueued: {item}");
                    Thread.Sleep(100);
                }
            })
        ).ToArray();

        // Multiple consumers
        var consumers = Enumerable.Range(1, 2).Select(i =>
            Task.Run(() =>
            {
                Thread.Sleep(200); // Let producers start
                for (int j = 0; j < 4; j++)
                {
                    if (queue.TryDequeue(out string? item))
                    {
                        Console.WriteLine($"[Consumer {i}] Dequeued: {item}");
                    }
                    else
                    {
                        Console.WriteLine($"[Consumer {i}] Queue was empty");
                    }
                    Thread.Sleep(150);
                }
            })
        ).ToArray();

        Task.WaitAll(producers.Concat(consumers).ToArray());
        Console.WriteLine($"\nRemaining items in queue: {queue.Count}");
    }

    private static void ConcurrentBagExample()
    {
        var bag = new ConcurrentBag<int>();

        // Multiple threads adding items
        Parallel.For(0, 10, i =>
        {
            bag.Add(i);
            Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Added: {i}");
        });

        Console.WriteLine($"\nTotal items in bag: {bag.Count}");

        // Taking items
        while (bag.TryTake(out int item))
        {
            Console.Write($"{item} ");
        }
        Console.WriteLine();
    }

    private static void BlockingCollectionExample()
    {
        // Bounded blocking collection (max 5 items)
        var collection = new BlockingCollection<int>(boundedCapacity: 5);

        // Producer task
        var producer = Task.Run(() =>
        {
            try
            {
                for (int i = 1; i <= 10; i++)
                {
                    collection.Add(i); // Blocks if collection is full
                    Console.WriteLine($"[Producer] Added: {i} (Count: {collection.Count})");
                    Thread.Sleep(300);
                }
            }
            finally
            {
                collection.CompleteAdding(); // Signal no more items
            }
        });

        // Consumer task
        var consumer = Task.Run(() =>
        {
            try
            {
                // GetConsumingEnumerable blocks until items available
                foreach (var item in collection.GetConsumingEnumerable())
                {
                    Console.WriteLine($"[Consumer] Processing: {item}");
                    Thread.Sleep(500); // Slow consumer
                }
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("[Consumer] Collection completed");
            }
        });

        Task.WaitAll(producer, consumer);
        Console.WriteLine("Producer-Consumer completed");
    }
}

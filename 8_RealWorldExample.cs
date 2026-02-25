using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpConcurrencyExamples;

/// <summary>
/// Real-world example: Concurrent web scraper
/// Demonstrates:
/// - SemaphoreSlim for rate limiting
/// - ConcurrentBag for thread-safe results
/// - CancellationToken for graceful shutdown
/// - Async/await for I/O operations
/// - Progress reporting
/// </summary>
public static class RealWorldExample
{
    public static async Task RunWebScraperExample()
    {
        Console.WriteLine("\n=== REAL-WORLD EXAMPLE: WEB SCRAPER ===\n");

        var urls = new[]
        {
            "https://example.com/page1",
            "https://example.com/page2",
            "https://example.com/page3",
            "https://example.com/page4",
            "https://example.com/page5",
            "https://example.com/page6",
            "https://example.com/page7",
            "https://example.com/page8"
        };

        var scraper = new WebScraper(maxConcurrency: 3);

        using var cts = new CancellationTokenSource();

        // Cancel if user presses Ctrl+C (not functional in this demo)
        Console.WriteLine("Starting scraper (max 3 concurrent requests)...\n");

        try
        {
            var results = await scraper.ScrapeUrlsAsync(urls, cts.Token);

            Console.WriteLine("\n=== SCRAPING COMPLETED ===");
            Console.WriteLine($"Total URLs processed: {results.Count}");
            Console.WriteLine($"Successful: {results.Count(r => r.Success)}");
            Console.WriteLine($"Failed: {results.Count(r => !r.Success)}");

            Console.WriteLine("\nResults:");
            foreach (var result in results)
            {
                var status = result.Success ? "✓" : "✗";
                Console.WriteLine($"  {status} {result.Url}: {result.Title ?? result.Error}");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nScraping cancelled by user");
        }
    }
}

public class WebScraper
{
    private readonly SemaphoreSlim _semaphore;
    private readonly int _maxConcurrency;

    public WebScraper(int maxConcurrency = 5)
    {
        _maxConcurrency = maxConcurrency;
        _semaphore = new SemaphoreSlim(maxConcurrency);
    }

    public async Task<List<ScrapedResult>> ScrapeUrlsAsync(
        IEnumerable<string> urls,
        CancellationToken cancellationToken = default)
    {
        var results = new ConcurrentBag<ScrapedResult>();
        var urlList = urls.ToList();
        int completed = 0;
        int total = urlList.Count;

        async Task ProcessUrl(string url)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var result = await ScrapeUrlAsync(url, cancellationToken);
                results.Add(result);

                var currentCompleted = Interlocked.Increment(ref completed);
                Console.WriteLine($"[{currentCompleted}/{total}] {url} - {(result.Success ? "Success" : "Failed")}");
            }
            finally
            {
                _semaphore.Release();
            }
        }

        var tasks = urlList.Select(ProcessUrl);
        await Task.WhenAll(tasks);

        return results.ToList();
    }


    private async Task<ScrapedResult> ScrapeUrlAsync(
        string url,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Simulate HTTP request
            await Task.Delay(Random.Shared.Next(500, 2000), cancellationToken);

            // Simulate random failures (20% chance)
            if (Random.Shared.NextDouble() < 0.2)
            {
                throw new HttpRequestException("Connection timeout");
            }

            // Simulate parsing HTML
            await Task.Delay(200, cancellationToken);

            return new ScrapedResult
            {
                Url = url,
                Success = true,
                Title = $"Page Title for {url.Split('/').Last()}",
                Duration = stopwatch.Elapsed
            };
        }
        catch (Exception ex)
        {
            return new ScrapedResult
            {
                Url = url,
                Success = false,
                Error = ex.Message,
                Duration = stopwatch.Elapsed
            };
        }
    }
}

public class ScrapedResult
{
    public string Url { get; set; } = "";
    public bool Success { get; set; }
    public string? Title { get; set; }
    public string? Error { get; set; }
    public TimeSpan Duration { get; set; }
}

# C# Concurrency Quick Reference

## 🎯 When to Use What

### Async/Await (I/O-Bound Operations)
```csharp
// Use for: HTTP requests, file I/O, database queries
async Task<string> FetchDataAsync()
{
    await httpClient.GetStringAsync(url);  // Doesn't block thread
    return result;
}
```

### Task.Run (CPU-Bound Operations)
```csharp
// Use for: Heavy computation, image processing
var result = await Task.Run(() =>
{
    // CPU-intensive work on thread pool
    return ComputeFibonacci(40);
});
```

### Parallel.For/ForEach (Data Parallelism)
```csharp
// Use for: Processing collections in parallel
Parallel.ForEach(items, item =>
{
    ProcessItem(item);  // Runs on multiple threads
});
```

### PLINQ (Parallel LINQ)
```csharp
// Use for: Parallel queries on collections
var primes = numbers
    .AsParallel()
    .Where(IsPrime)
    .ToList();
```

## 🔒 Thread Synchronization

### lock (Simple Mutual Exclusion)
```csharp
private object _lock = new object();

lock (_lock)
{
    // Thread-safe code
    counter++;
}
```

### SemaphoreSlim (Limit Concurrency)
```csharp
var semaphore = new SemaphoreSlim(3);  // Max 3 concurrent

await semaphore.WaitAsync();
try { /* Work */ }
finally { semaphore.Release(); }
```

### Interlocked (Atomic Operations)
```csharp
// Thread-safe increment
Interlocked.Increment(ref counter);

// Compare and swap
Interlocked.CompareExchange(ref value, newValue, expected);
```

### ReaderWriterLockSlim (Many Readers, Few Writers)
```csharp
lock.EnterReadLock();
try { /* Read */ }
finally { lock.ExitReadLock(); }

lock.EnterWriteLock();
try { /* Write */ }
finally { lock.ExitWriteLock(); }
```

## 📦 Concurrent Collections

```csharp
// Thread-safe dictionary
var dict = new ConcurrentDictionary<string, int>();
dict.AddOrUpdate(key, 1, (k, v) => v + 1);

// Thread-safe queue (FIFO)
var queue = new ConcurrentQueue<int>();
queue.Enqueue(item);
queue.TryDequeue(out int result);

// Thread-safe stack (LIFO)
var stack = new ConcurrentStack<int>();

// Thread-safe bag (unordered)
var bag = new ConcurrentBag<int>();

// Producer-consumer with blocking
var collection = new BlockingCollection<int>();
collection.Add(item);  // Blocks if full
foreach (var item in collection.GetConsumingEnumerable())
{
    // Blocks until items available
}
```

## 🛑 Cancellation

```csharp
// Create cancellation source
var cts = new CancellationTokenSource();

// Pass token to async methods
await LongRunningAsync(cts.Token);

// Cancel after timeout
var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

// Cancel manually
cts.Cancel();

// Check for cancellation
token.ThrowIfCancellationRequested();

// Linked tokens
var childCts = CancellationTokenSource.CreateLinkedTokenSource(
    parentToken, timeoutToken);
```

## ⚡ Task Coordination

```csharp
// Wait for all tasks
await Task.WhenAll(task1, task2, task3);

// Wait for first task
var first = await Task.WhenAny(task1, task2, task3);

// Return already-completed task
return Task.FromResult(cachedValue);

// Task continuation
task.ContinueWith(t => Console.WriteLine(t.Result));
```

## ⚠️ Common Pitfalls

### ❌ DON'T: Use async void
```csharp
// WRONG - exceptions crash the app
async void ProcessData() { }

// RIGHT - exceptions can be caught
async Task ProcessDataAsync() { }

// EXCEPTION: Event handlers must be async void
private async void Button_Click(object sender, EventArgs e) { }
```

### ❌ DON'T: Block on async code
```csharp
// WRONG - can cause deadlocks
var result = asyncMethod().Result;
var result = asyncMethod().GetAwaiter().GetResult();
Task.WaitAll(asyncMethod());

// RIGHT - async all the way
var result = await asyncMethod();
```

### ❌ DON'T: Forget ConfigureAwait in libraries
```csharp
// Library code should use ConfigureAwait(false)
await Task.Delay(100).ConfigureAwait(false);
```

### ❌ DON'T: Have race conditions
```csharp
// WRONG - race condition
Parallel.For(0, 1000, i => counter++);

// RIGHT - use Interlocked or lock
Parallel.For(0, 1000, i => Interlocked.Increment(ref counter));
```

## 📊 Performance Guidelines

### Sequential vs Parallel
```csharp
// Sequential - 3 seconds total
await Task.Delay(1000);
await Task.Delay(1000);
await Task.Delay(1000);

// Parallel - 1 second total
await Task.WhenAll(
    Task.Delay(1000),
    Task.Delay(1000),
    Task.Delay(1000)
);
```

### CPU-Bound vs I/O-Bound
```csharp
// CPU-bound - use Task.Run or Parallel
await Task.Run(() => HeavyComputation());
Parallel.ForEach(items, item => Process(item));

// I/O-bound - use async/await (no Task.Run needed!)
await httpClient.GetAsync(url);
await File.ReadAllTextAsync(path);
```

## 🎓 Best Practices Checklist

- ✅ Use async/await for I/O operations
- ✅ Use Parallel/PLINQ for CPU-bound data processing
- ✅ Always pass CancellationToken to long-running operations
- ✅ Use concurrent collections instead of locking regular ones
- ✅ Use SemaphoreSlim for rate limiting
- ✅ Use Interlocked for simple atomic operations
- ✅ Return Task/Task&lt;T&gt;, not async void
- ✅ Use ConfigureAwait(false) in library code
- ✅ Handle exceptions in async code properly
- ✅ Don't mix blocking (.Result/.Wait) with async code

## 🧪 Testing for Thread Safety

```csharp
// Run operation multiple times in parallel
int counter = 0;
var tasks = Enumerable.Range(0, 1000).Select(_ =>
    Task.Run(() => counter++)  // Race condition!
);
await Task.WhenAll(tasks);
Console.WriteLine(counter);  // Often < 1000 = BUG!
```

## 📚 Learning Path

1. **Start with**: Async/Await basics
2. **Then learn**: Task Parallel Library (TPL)
3. **Add**: Thread synchronization (lock, SemaphoreSlim)
4. **Use**: Concurrent collections
5. **Master**: Cancellation patterns
6. **Avoid**: Common pitfalls
7. **Practice**: Real-world scenarios

Run the example project to see all concepts in action!

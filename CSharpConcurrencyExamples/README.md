# C# Concurrency Examples

A comprehensive learning project covering all major concurrency concepts in C# with practical, runnable examples.

## 📚 What You'll Learn

### 1. Async/Await Basics
- How async/await works fundamentally
- Sequential vs parallel async operations
- ConfigureAwait and synchronization contexts
- When to use async/await vs other approaches

### 2. Task Parallel Library (TPL)
- Creating and managing Tasks
- Task.Run for CPU-bound work
- Task.WhenAll and Task.WhenAny
- Task continuations
- Exception handling in tasks

### 3. Parallel Programming
- Parallel.For and Parallel.ForEach
- PLINQ (Parallel LINQ)
- Controlling parallelism with ParallelOptions
- Thread-safe aggregation patterns

### 4. Thread Synchronization
- lock statement for mutual exclusion
- Monitor for advanced locking
- SemaphoreSlim for limiting concurrency
- ReaderWriterLockSlim for reader-writer scenarios
- Interlocked operations

### 5. Concurrent Collections
- ConcurrentDictionary
- ConcurrentQueue and ConcurrentStack
- ConcurrentBag
- BlockingCollection for producer-consumer patterns

### 6. Cancellation Tokens
- CancellationTokenSource and CancellationToken
- Cooperative cancellation
- Timeout-based cancellation
- Linked cancellation tokens
- Cancellation callbacks

### 7. Common Pitfalls & Solutions
- Deadlock scenarios and prevention
- Race conditions
- Why async void is dangerous
- Don't block async code with .Result or .Wait()
- Proper exception handling in async code

### 8. Real-World Example
- Concurrent web scraper demonstrating:
  - Rate limiting with SemaphoreSlim
  - Thread-safe result collection
  - Cancellation support
  - Progress reporting

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK (or .NET 6.0+)
- Any IDE or text editor

---

### Running the Examples

#### Option 1: Terminal (Quickest)

```bash
cd CSharpConcurrencyExamples/CSharpConcurrencyExamples
dotnet run
```

The program presents an interactive menu — type a number (1–8) and press Enter to run each example. Type `0` to exit.

**Other useful commands:**
```bash
# Build without running
dotnet build

# Run the already-compiled binary directly (skips build step, faster)
./bin/Debug/net9.0/CSharpConcurrencyExamples.exe
```

---

#### Option 2: VS Code

1. Install the [C# Dev Kit extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)
2. Open the root folder: `File → Open Folder → CSharpConcurrencyExamples`
3. Run without debugging: **Ctrl+F5**
4. Run with debugger: **F5**

VS Code auto-detects the `.csproj`. The integrated terminal becomes interactive so you can type menu choices.

---

#### Option 3: Visual Studio

1. `File → Open → Project/Solution`
2. Select `CSharpConcurrencyExamples.csproj`
3. Run without debugging: **Ctrl+F5**
4. Run with debugger: **F5**

---

### Debugging

#### Setting Breakpoints

Place breakpoints directly in any example file:

| File | What it covers |
|------|----------------|
| `1_AsyncAwaitExamples.cs` | async/await patterns |
| `2_TaskExamples.cs` | Task creation, continuations |
| `3_ParallelExamples.cs` | `Parallel.For`, PLINQ |
| `4_SynchronizationExamples.cs` | lock, Monitor, Mutex, SemaphoreSlim |
| `5_ConcurrentCollectionsExamples.cs` | ConcurrentDictionary, ConcurrentQueue |
| `6_CancellationExamples.cs` | CancellationToken |
| `7_PitfallsExamples.cs` | Deadlocks, race conditions |
| `8_RealWorldExample.cs` | Async web scraper |

#### Debugger Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Step over | `F10` |
| Step into | `F11` |
| Step out | `Shift+F11` |
| Continue | `F5` |
| Toggle breakpoint | `F9` |

#### Tips for Debugging Async & Concurrent Code

- **Visual Studio**: Open `Debug → Windows → Tasks` to see all active async tasks at runtime.
- **VS Code**: The **Call Stack** panel shows async frames — look for entries labeled `[Async]`.
- **Race conditions** show up as non-deterministic `Console.WriteLine` output. Run the same example multiple times — if output order changes, there's a concurrency bug.
- To skip the menu and jump straight into one example while developing, temporarily replace the `switch` block in `Program.cs` with a direct call, e.g.:
  ```csharp
  await AsyncAwaitExamples.RunExamples();
  ```

## 📖 Key Concepts Summary

### Async vs Parallel
- **Async/Await**: For I/O-bound operations (network, file, database). Doesn't create threads.
- **Parallel**: For CPU-bound operations. Uses multiple threads for data parallelism.

### When to Use What

| Scenario | Use |
|----------|-----|
| Web API calls | async/await |
| File I/O | async/await |
| Database queries | async/await |
| Image processing | Parallel.For/PLINQ |
| Data transformation | Parallel.For/PLINQ |
| Limiting concurrency | SemaphoreSlim |
| Producer-consumer | BlockingCollection |
| Cancellation | CancellationToken |

### Thread Safety

**Not Thread-Safe:**
- Regular collections (List, Dictionary)
- Simple variables (int, string)
- Most .NET classes

**Thread-Safe:**
- Concurrent collections (ConcurrentDictionary, etc.)
- Interlocked operations
- Operations within lock blocks
- Immutable types

## 🎯 Best Practices

1. **Async all the way**: Don't mix sync and async code
2. **Use ConfigureAwait(false)** in library code
3. **Never use async void** (except event handlers)
4. **Don't block async code** with .Result or .Wait()
5. **Always pass CancellationToken** to long-running operations
6. **Use concurrent collections** instead of locking regular collections
7. **Prefer SemaphoreSlim** over counting semaphores for async code
8. **Use Interlocked** for simple atomic operations

## 📝 Code Structure

```
CSharpConcurrencyExamples/
├── Program.cs                          # Main menu
├── 1_AsyncAwaitExamples.cs            # async/await fundamentals
├── 2_TaskExamples.cs                  # Task Parallel Library
├── 3_ParallelExamples.cs              # Parallel programming
├── 4_SynchronizationExamples.cs       # Thread synchronization
├── 5_ConcurrentCollectionsExamples.cs # Thread-safe collections
├── 6_CancellationExamples.cs          # Cancellation patterns
├── 7_PitfallsExamples.cs              # Common mistakes
└── 8_RealWorldExample.cs              # Web scraper demo
```

## 🔍 Example Code Highlights

### Sequential vs Parallel Async Operations

```csharp
// Sequential - takes 3 seconds
var result1 = await FetchFromDatabase(1); // 1s
var result2 = await FetchFromDatabase(2); // 1s
var result3 = await FetchFromDatabase(3); // 1s

// Parallel - takes 1 second
var task1 = FetchFromDatabase(1);
var task2 = FetchFromDatabase(2);
var task3 = FetchFromDatabase(3);
var results = await Task.WhenAll(task1, task2, task3);
```

### Thread-Safe Counter

```csharp
// Wrong
int counter = 0;
Parallel.For(0, 1000, i => counter++); // Race condition!

// Right
int counter = 0;
Parallel.For(0, 1000, i => Interlocked.Increment(ref counter));
```

### Rate Limiting with Semaphore

```csharp
var semaphore = new SemaphoreSlim(3); // Max 3 concurrent
await semaphore.WaitAsync();
try
{
    await DoWorkAsync();
}
finally
{
    semaphore.Release();
}
```

## 📚 Further Reading

- [Async/await best practices](https://docs.microsoft.com/en-us/archive/msdn-magazine/2013/march/async-await-best-practices-in-asynchronous-programming)
- [Task Parallel Library](https://docs.microsoft.com/en-us/dotnet/standard/parallel-programming/task-parallel-library-tpl)
- [Thread synchronization](https://docs.microsoft.com/en-us/dotnet/standard/threading/overview-of-synchronization-primitives)
- [Concurrent collections](https://docs.microsoft.com/en-us/dotnet/standard/collections/thread-safe/)

## 🤝 Contributing

Feel free to add more examples or improve existing ones!

## 📄 License

This is an educational project - use freely for learning purposes.

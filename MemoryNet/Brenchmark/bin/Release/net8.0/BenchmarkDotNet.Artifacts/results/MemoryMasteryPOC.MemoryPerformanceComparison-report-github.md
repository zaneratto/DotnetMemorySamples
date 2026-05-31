```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i5-7200U CPU 2.50GHz (Max: 2.71GHz) (Kaby Lake), 1 CPU, 4 logical and 2 physical cores
.NET SDK 9.0.313
  [Host]     : .NET 8.0.26 (8.0.26, 8.0.2626.16921), X64 RyuJIT x86-64-v3 [AttachedDebugger]
  DefaultJob : .NET 8.0.26 (8.0.26, 8.0.2626.16921), X64 RyuJIT x86-64-v3


```
| Method                   | Mean      | Error     | StdDev    | Median    | Gen0     | Allocated |
|------------------------- |----------:|----------:|----------:|----------:|---------:|----------:|
| HeapClassAllocation      | 52.407 μs | 0.5218 μs | 0.4357 μs | 52.392 μs | 153.0151 |  240000 B |
| StackStructAllocation    |  3.648 μs | 0.0727 μs | 0.1612 μs |  3.581 μs |        - |         - |
| UnsafePointerPerformance |  5.963 μs | 0.0386 μs | 0.0342 μs |  5.961 μs |        - |         - |
| ArrayPoolUsage           |  4.562 μs | 0.0341 μs | 0.0285 μs |  4.561 μs |        - |       1 B |

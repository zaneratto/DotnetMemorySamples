using System;
using System.Buffers;
using System.Runtime.InteropServices;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace MemoryMasteryPOC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Executa o benchmark para gerar resultados comparativos impecáveis
            BenchmarkRunner.Run<MemoryPerformanceComparison>();
        }
    }

    [MemoryDiagnoser] // Adiciona métricas de GC ao resultado
    public class MemoryPerformanceComparison
    {
        private const int Size = 10000;

        // --- CENÁRIO 1: CLASSE (HEAP) ---
        [Benchmark]
        public int HeapClassAllocation()
        {
            int sum = 0;
            for (int i = 0; i < Size; i++)
            {
                var obj = new DataPoint { Value = i }; // Milhares de alocações na Heap
                sum += obj.Value;
            }
            return sum;
        }

        // --- CENÁRIO 2: STRUCT (STACK/OPTIMIZED) ---
        [Benchmark]
        public int StackStructAllocation()
        {
            int sum = 0;
            for (int i = 0; i < Size; i++)
            {
                DataStruct obj = new DataStruct { Value = i }; // Alocado na Stack (zero GC)
                sum += obj.Value;
            }
            return sum;
        }

        // --- CENÁRIO 3: UNSAFE (POINTERS) ---
        [Benchmark]
        public unsafe int UnsafePointerPerformance()
        {
            int* array = stackalloc int[Size]; // Aloca array diretamente na Stack
            int sum = 0;
            for (int i = 0; i < Size; i++)
            {
                *(array + i) = i; // Acesso direto via ponteiro
                sum += *(array + i);
            }
            return sum;
        }

        // --- CENÁRIO 4: ARRAYPOOL (REUSO DE MEMÓRIA) ---
        [Benchmark]
        public int ArrayPoolUsage()
        {
            // Aluga um array do pool em vez de criar um novo
            int[] poolArray = ArrayPool<int>.Shared.Rent(Size);
            int sum = 0;
            try
            {
                for (int i = 0; i < Size; i++)
                {
                    poolArray[i] = i;
                    sum += poolArray[i];
                }
            }
            finally
            {
                ArrayPool<int>.Shared.Return(poolArray); // Devolve para o pool
            }
            return sum;
        }
    }

    public class DataPoint { public int Value { get; set; } }
    public struct DataStruct { public int Value { get; set; } }
}
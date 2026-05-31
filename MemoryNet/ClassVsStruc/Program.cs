using System;
using System.Diagnostics;

namespace MemoryBenchmark
{
    class Program
    {
        // Limite de iterações para o benchmark (10 milhões de criações)
        private const int Iteracoes = 10_000_000;

        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("=====================================================================");
            Console.WriteLine("        BENCHMARK DE PERFORMANCE: CLASSE (HEAP) VS STRUCT (STACK)    ");
            Console.WriteLine("=====================================================================");
            Console.WriteLine($"Executando {Iteracoes:N0} iterações para cada cenário...\n");

            // Força uma limpeza prévia para garantir que o ambiente esteja neutro
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // --- CENÁRIO A: CLASSES (HEAP) ---
            ExecutarCenarioClasses();

            Console.WriteLine("\n---------------------------------------------------------------------\n");

            // Força nova limpeza antes de iniciar o cenário das Structs
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // --- CENÁRIO B: STRUCTS (STACK) ---
            ExecutarCenarioStructs();
        }

        static void ExecutarCenarioClasses()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[CENÁRIO A] Instanciando CLASSES (Alocação na Heap)");
            Console.ResetColor();

            // Rastreamento de métricas iniciais
            long memoriaInicial = GC.GetAllocatedBytesForCurrentThread();
            int coletasIniciaisGen0 = GC.CollectionCount(0);

            Stopwatch cronometro = Stopwatch.StartNew();

            // LOOP DE ALTA FREQUÊNCIA COM CLASSE
            for (int i = 0; i < Iteracoes; i++)
            {
                // Cada "new" de uma classe aloca um cabeçalho de objeto de 24 bytes + dados na Heap
                PlayerClass player = new PlayerClass(i, 10.5 + i, 20.5 - i);

                // Simula um consumo rápido do dado para o compilador não otimizar e remover o loop
                if (player.Id == -1) Console.WriteLine(player.X);
            }

            cronometro.Stop();

            // Rastreamento de métricas finais
            long memoriaFinal = GC.GetAllocatedBytesForCurrentThread();
            int coletasFinaisGen0 = GC.CollectionCount(0);

            long bytesAlocados = memoriaFinal - memoriaInicial;
            int totalColetasGen0 = coletasFinaisGen0 - coletasIniciaisGen0;

            Console.WriteLine($"-> Tempo decorrido: {cronometro.ElapsedMilliseconds} ms");
            Console.WriteLine($"-> Memória alocada na Heap: {bytesAlocados:N0} bytes (aprox. {bytesAlocados / 1024 / 1024} MB)");
            Console.WriteLine($"-> Coletas do Garbage Collector (Gen 0): {totalColetasGen0} vezes");
        }

        static void ExecutarCenarioStructs()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[CENÁRIO B] Instanciando STRUCTS (Alocação na Stack)");
            Console.ResetColor();

            // Rastreamento de métricas iniciais
            long memoriaInicial = GC.GetAllocatedBytesForCurrentThread();
            int coletasIniciaisGen0 = GC.CollectionCount(0);

            Stopwatch cronometro = Stopwatch.StartNew();

            // LOOP DE ALTA FREQUÊNCIA COM STRUCT
            for (int i = 0; i < Iteracoes; i++)
            {
                // Structs locais dentro de métodos vivem estritamente na Stack. Custo de alocação = zero.
                PlayerStruct player = new PlayerStruct(i, 10.5 + i, 20.5 - i);

                // Simula um consumo rápido do dado para o compilador não otimizar e remover o loop
                if (player.Id == -1) Console.WriteLine(player.X);
            }

            cronometro.Stop();

            // Rastreamento de métricas finais
            long memoriaFinal = GC.GetAllocatedBytesForCurrentThread();
            int coletasFinaisGen0 = GC.CollectionCount(0);

            long bytesAlocados = memoriaFinal - memoriaInicial;
            int totalColetasGen0 = coletasFinaisGen0 - coletasIniciaisGen0;

            Console.WriteLine($"-> Tempo decorrido: {cronometro.ElapsedMilliseconds} ms");
            Console.WriteLine($"-> Memória alocada na Heap: {bytesAlocados:N0} bytes (0 MB)");
            Console.WriteLine($"-> Coletas do Garbage Collector (Gen 0): {totalColetasGen0} vezes");
        }
    }

    #region ESTRUTURAS DE DADOS PARA COMPARATIVO

    // Reference Type: Sempre alocado na Heap, exige rastreamento e coleta do GC
    public class PlayerClass
    {
        public int Id { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

        public PlayerClass(int id, double x, double y)
        {
            Id = id;
            X = x;
            Y = y;
        }
    }

    // Value Type: Alocado localmente na Stack, desaparece instantaneamente ao fim de cada ciclo do loop
    public struct PlayerStruct
    {
        public int Id { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

        public PlayerStruct(int id, double x, double y)
        {
            Id = id;
            X = x;
            Y = y;
        }
    }

    #endregion
}
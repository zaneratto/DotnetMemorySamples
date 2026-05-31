using System;
using System.Runtime.CompilerServices;

namespace MemoryMastery.StackDemos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=====================================================");
            Console.WriteLine("    DOMINANDO A MEMÓRIA STACK NO .NET - POC PRÁTICA   ");
            Console.WriteLine("=====================================================\n");
            Console.ResetColor();

            Console.WriteLine("Escolha a demonstração que deseja executar:");
            Console.WriteLine("1. Ver a Stack funcionando na RAM (Endereços de memória)");
            Console.WriteLine("2. Disparar um StackOverflowException (Estouro de Pilha)");
            Console.Write("\nDigite a opção (1 ou 2): ");

            string opcao = Console.ReadLine();
            Console.Clear();

            switch (opcao)
            {
                case "1":
                    ExecutarDemoStack();
                    break;
                case "2":
                    ExecutarDemoStackOverflow();
                    break;
                default:
                    Console.WriteLine("Opção inválida. Finalizando.");
                    break;
            }
        }

        #region DEMO 1: VISUALIZANDO A STACK NA RAM
        /// <summary>
        /// Esta demonstração usa código 'unsafe' (ponteiros) para revelar como as variáveis 
        /// locais são organizadas fisicamente na pilha (Stack) e como são limpas instantaneamente.
        /// </summary>
        static unsafe void ExecutarDemoStack()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- DEMO 1: VISUALIZANDO OS ENDEREÇOS DA STACK ---");
            Console.ResetColor();
            Console.WriteLine("Nota: Na arquitetura x64, a Stack cresce 'para baixo' (endereços decrescentes).\n");

            // Chamamos um método e passamos o nível de recursão para ver a pilha empilhando frames
            VisualizarEmpilhamento(depth: 1);

            Console.WriteLine("\n[FIM DA DEMO 1]");
            Console.WriteLine("Percebeu como a CPU apenas moveu o ponteiro e os endereços voltaram ao normal?");
        }

        static unsafe void VisualizarEmpilhamento(int depth)
        {
            if (depth > 3) return;

            // Criamos uma variável local (que é alocada na Stack do método atual)
            int localValue = depth * 100;

            // Pegamos o endereço físico da variável usando o operador '&'
            long endereco = (long)&localValue;

            Console.WriteLine($"[Frame do Método - Profundidade {depth}]");
            Console.WriteLine($" -> Variável 'localValue' (Valor: {localValue})");
            Console.WriteLine($" -> Endereço físico na RAM (Stack): 0x{endereco:X}");
            Console.WriteLine(new string('-', 50));

            // Chamada recursiva controlada para criar um novo "Stack Frame" na pilha
            VisualizarEmpilhamento(depth + 1);

            // Quando a execução volta para cá, o frame anterior já foi limpo por hardware!
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Voltando ao depth {depth} | Variável localValue ainda vale: {localValue}");
            Console.ResetColor();
        }
        #endregion

        #region DEMO 2: DISPARANDO STACKOVERFLOW
        /// <summary>
        /// A Stack de uma thread no Windows x64 tem um limite físico padrão de 1 MB.
        /// Se empilharmos métodos infinitamente (recursão sem fim), estouraremos esse limite.
        /// </summary>
        static void ExecutarDemoStackOverflow()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--- DEMO 2: FORÇANDO UM STACKOVERFLOW ---");
            Console.ResetColor();
            Console.WriteLine("Preparando para disparar uma recursão infinita...");
            Console.WriteLine("Pressione qualquer tecla para começar (O programa irá fechar abruptamente!)");
            Console.ReadKey();

            try
            {
                MetodoRecursivoInfinito(0);
            }
            catch (Exception ex)
            {
                // ATENÇÃO: Na prática, você NUNCA verá esta mensagem de catch!
                // Um StackOverflowException é um erro fatal de hardware/runtime. Ele encerra 
                // o processo imediatamente sem permitir captura por blocos try-catch tradicionais.
                Console.WriteLine($"Capturado? {ex.Message}");
            }
        }

        // Desabilita otimizações do compilador (Inlining) para garantir que a CPU crie
        // um Stack Frame físico para cada chamada, acelerando o estouro de forma limpa.
        [MethodImpl(MethodImplOptions.NoInlining)]
        static void MetodoRecursivoInfinito(int depth)
        {
            // Para acelerar o estouro da pilha de 1MB, alocamos um "Value Type" (struct) local pesado.
            // Cada chamada vai empilhar esses bytes adicionais até estourar a Stack de 1MB.
            EstruturaPesada dadosLocais;
            dadosLocais.Valor1 = depth;
            dadosLocais.Valor2 = depth * 2;

            if (depth % 1000 == 0)
            {
                Console.WriteLine($"Métodos empilhados até agora: {depth}");
            }

            // Chamada recursiva sem critério de parada
            MetodoRecursivoInfinito(depth + 1);
        }

        // Struct com 16 bytes de tamanho. Como é um Value Type local, vai inteiro para a Stack.
        struct EstruturaPesada
        {
            public long Valor1;
            public long Valor2;
        }
        #endregion
    }
}

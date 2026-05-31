using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace HeapMemoryMastery
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("=====================================================================");
                Console.WriteLine("             LABORATÓRIO PRÁTICO: MEMÓRIA HEAP NO .NET               ");
                Console.WriteLine("=====================================================================");
                Console.ResetColor();
                Console.WriteLine("Selecione o cenário que deseja testar no hardware:");
                Console.WriteLine("1. Ciclo de Vida do GC: Promoção de Gerações (Gen 0 -> Gen 1 -> Gen 2)");
                Console.WriteLine("2. Ciclo de Vida dos Recursos: IDisposable e Sintaxes de 'using'");
                Console.WriteLine("3. Modo Unsafe na Heap: Bloqueando Objetos com 'fixed' (Pinning)");
                Console.WriteLine("4. O Custo do GC.Collect(): Medindo Pausas (Stop-The-World)");
                Console.WriteLine("0. Sair");
                Console.Write("\nEscolha uma opção: ");

                string opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        ExecutarDemoGeracoes();
                        break;
                    case "2":
                        ExecutarDemoIDisposable();
                        break;
                    case "3":
                        ExecutarDemoUnsafeHeap();
                        break;
                    case "4":
                        ExecutarDemoGCCollect();
                        break;
                    case "0":
                        Console.WriteLine("A sair do laboratório técnico...");
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção inválida! Selecione um número de 0 a 4.");
                        Console.ResetColor();
                        break;
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nPressione qualquer tecla para regressar ao menu principal...");
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();
            }
        }

        #region SCENARIO 1: GERAÇÕES DO GC
        static void ExecutarDemoGeracoes()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== CENÁRIO 1: AS GERAÇÕES DA HEAP GERIDA ===");
            Console.ResetColor();
            Console.WriteLine("Premissa do GC: Objetos novos tendem a morrer rapidamente. Objetos antigos vivem muito tempo.");

            // 1. Instanciamos um objeto na Heap comum (Reference Type)
            ObjetoExemplo meuObjeto = new ObjetoExemplo("Instância_A");

            // 2. Por padrão, ele nasce na Geração 0 (creche)
            Console.WriteLine($"\n[Alocação] {meuObjeto.Nome} criado na: Geração {GC.GetGeneration(meuObjeto)}");

            // 3. Forçamos uma recolha da Geração 0.
            // Como mantemos uma referência viva ('meuObjeto'), ele sobrevive e é promovido
            Console.WriteLine("\n[Ação] A executar o GC na Geração 0...");
            GC.Collect(0, GCCollectionMode.Forced);
            Console.WriteLine($"[Pós-Coleta Gen 0] {meuObjeto.Nome} sobreviveu e subiu para: Geração {GC.GetGeneration(meuObjeto)}");

            // 4. Forçamos uma recolha até a Geração 1.
            // O objeto sobrevive novamente e vai para a Geração 2 (Asilo)
            Console.WriteLine("\n[Ação] A executar o GC na Geração 1...");
            GC.Collect(1, GCCollectionMode.Forced);
            Console.WriteLine($"[Pós-Coleta Gen 1] {meuObjeto.Nome} sobreviveu e subiu para: Geração {GC.GetGeneration(meuObjeto)}");

            // 5. O que acontece na Geração 2? 
            // A Gen 2 é o teto máximo. Não existe Geração 3!
            Console.WriteLine("\n[Ação] A executar o GC na Geração 2...");
            GC.Collect(2, GCCollectionMode.Forced);
            Console.WriteLine($"[Pós-Coleta Gen 2] {meuObjeto.Nome} permanece na: Geração {GC.GetGeneration(meuObjeto)}");

            // 6. E os objetos gigantes? O LOH (Large Object Heap)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[Caso Especial] A alocar um array de 100.000 inteiros (400 KB)...");
            Console.ResetColor();
            int[] arrayGigante = new int[100000]; // Passa do limite de 85.000 bytes do LOH

            // Objetos do LOH são alocados diretamente numa área que se comporta como a Geração 2
            Console.WriteLine($"[LOH] Array gigante alocado direto na: Geração {GC.GetGeneration(arrayGigante)}");
        }
        #endregion

        #region SCENARIO 2: IDISPOSABLE E USING
        static void ExecutarDemoIDisposable()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== CENÁRIO 2: IDISPOSABLE, USING E SUPRESSÃO DE FINALIZADORES ===");
            Console.ResetColor();
            Console.WriteLine("O GC limpa a memória do .NET, mas as ligações físicas do S.O. necessitam de descarte manual.");

            // Exemplo A: Bloco Using clássico (Descarte garantido por âmbito/escopo)
            Console.WriteLine("\n--- Exemplo A: Bloco using Clássico ---");
            using (RecursoExterno recursoA = new RecursoExterno("Ficheiro_Facturacao.pdf"))
            {
                recursoA.EscreverDados("Dados de facturação gravados.");
            } // O compilador fecha o bloco aqui invocando o .Dispose() de forma implícita e automática!

            // Exemplo B: Nova sintaxe "using var" (C# 8+)
            Console.WriteLine("\n--- Exemplo B: Nova Sintaxe 'using var' ---");
            ExecutarEscopoUsingVar();
            Console.WriteLine("[Método Chamador] O método de âmbito local foi encerrado.");

            // Exemplo C: Esquecimento de descarte (Gera fuga de recursos e invoca o finalizador)
            Console.WriteLine("\n--- Exemplo C: O perigo do esquecimento (Finalizador) ---");
            SimularVazamentoDeRecurso();

            Console.WriteLine("\n[Alerta] O recurso acima perdeu a referência sem sofrer descarte!");
            Console.WriteLine("Vamos forçar o Garbage Collector a executar para invocar o Finalizador de emergência.");

            GC.Collect();
            GC.WaitForPendingFinalizers(); // Aguarda a execução dos processos de destruição do S.O.
        }

        static void ExecutarEscopoUsingVar()
        {
            using var recursoB = new RecursoExterno("Conexao_Base_Dados");
            recursoB.EscreverDados("Dados da base de dados atualizados.");
            Console.WriteLine("[Método Interno] Fim da última linha de código do método.");
        } // O Dispose() do recursoB é disparado automaticamente aqui, ao fechar a pilha do método!

        static void SimularVazamentoDeRecurso()
        {
            RecursoExterno recursoC = new RecursoExterno("Porta_Socket_Invisivel");
            recursoC.EscreverDados("A enviar pacotes de rede...");
            // recursoC perde a referência voluntariamente sem receber o .Dispose()
            recursoC = null;
        }
        #endregion

        #region SCENARIO 3: UNSAFE NA HEAP (PINNING)
        static void ExecutarDemoUnsafeHeap()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== CENÁRIO 3: MODO UNSAFE E PINNING (FIXANDO OBJETOS NA HEAP) ===");
            Console.ResetColor();
            Console.WriteLine("Durante a compactação da Heap, o GC move fisicamente os objetos de lugar na memória RAM.");
            Console.WriteLine("Se usarmos ponteiros para ler um objeto, precisamos de o 'fixar' para que o GC não o mova.");

            ObjetoExemplo objetoNaHeap = new ObjetoExemplo("Objeto_Para_Ponteiro");
            objetoNaHeap.ValorNumerico = 42;

            // Modo unsafe para ler a memória física da Heap Gerida
            unsafe
            {
                Console.WriteLine($"\n[Antes] O objeto vive livre na Heap. Valor do campo: {objetoNaHeap.ValorNumerico}");

                // A palavra-chave 'fixed' diz ao GC: 'Não movas este endereço de memória até eu fechar este bloco!'
                fixed (int* pValor = &objetoNaHeap.ValorNumerico)
                {
                    Console.WriteLine($"[Ponteiro] Endereço físico na Heap Gerenciada: 0x{(long)pValor:X}");

                    // Alteramos o valor na Heap diretamente, acedendo à memória RAM via ponteiro
                    *pValor = 999;
                    Console.WriteLine("[Ponteiro] Alteramos o valor diretamente no endereço de memória usando *pValor = 999;");
                } // O objeto é desfixado (libertado) aqui. O GC pode movê-lo se necessitar agora.

                Console.WriteLine($"[Depois] Valor do campo atualizado no objeto: {objetoNaHeap.ValorNumerico}");
            }
        }
        #endregion

        #region SCENARIO 4: O PERIGO DO GC.COLLECT
        static void ExecutarDemoGCCollect()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== CENÁRIO 4: BENCHMARK E ANÁLISE DO GC.COLLECT() ===");
            Console.ResetColor();
            Console.WriteLine("Forçar o GC.Collect() de forma síncrona congela as Threads da aplicação (Stop-The-World).");

            long memoriaAntes = GC.GetTotalMemory(false);
            Console.WriteLine($"\nUso de memória antes de alocar: {memoriaAntes:N0} bytes");

            // 1. Alocamos 100.000 objetos de descarte rápido na Heap
            Console.WriteLine("\n[Ação] A alocar 100.000 objetos de descarte rápido na Heap...");
            ObjetoExemplo[] arrayLixo = new ObjetoExemplo[100000];
            for (int i = 0; i < 100000; i++)
            {
                arrayLixo[i] = new ObjetoExemplo($"Lixo_{i}");
            }

            long memoriaCheia = GC.GetTotalMemory(false);
            Console.WriteLine($"Uso de memória ativa: {memoriaCheia:N0} bytes");

            // 2. Cortamos as referências. Agora são lixo prontos para descarte
            arrayLixo = null;

            Console.WriteLine("\n[Simulação] As referências foram perdidas. O GC limparia isso no momento ideal de forma assíncrona.");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[Alerta] Vamos forçar o GC.Collect() de forma síncrona!");
            Console.ResetColor();

            // 3. Medimos o tempo exato do bloqueio de hardware provocado pela varredura manual
            Stopwatch sw = Stopwatch.StartNew();

            GC.Collect(); // Força a recolha completa (Todas as gerações) de forma síncrona
            GC.WaitForPendingFinalizers(); // Aguarda a execução de finalizadores/destrutores bloqueando a Thread principal

            sw.Stop();

            long memoriaDepois = GC.GetTotalMemory(true);
            Console.WriteLine($"\nUso de memória após GC.Collect(): {memoriaDepois:N0} bytes");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[STOP-THE-WORLD] A aplicação inteira foi congelada durante: {sw.Elapsed.TotalMilliseconds:F4} ms!");
            Console.ResetColor();
            Console.WriteLine("Em APIs web de alta concorrência, este congelamento destrói a latência dos pedidos!");
        }
        #endregion
    }

    #region CLASSES DE APOIO TÉCNICO

    // Classe simples para ilustrar objetos na Heap Gerida
    class ObjetoExemplo
    {
        public string Nome { get; set; }
        public int ValorNumerico;

        public ObjetoExemplo(string nome)
        {
            Nome = nome;
        }
    }

    // Classe que implementa o padrão IDisposable completo recomendado pela Microsoft
    class RecursoExterno : IDisposable
    {
        private readonly string _nomeRecurso;
        private bool _disposed = false; // Flag de controlo de descarte

        public RecursoExterno(string nomeRecurso)
        {
            _nomeRecurso = nomeRecurso;
            Console.WriteLine($"   [Recurso] Aberto e alocado: '{_nomeRecurso}'");
        }

        public void EscreverDados(string texto)
        {
            if (_disposed)
                throw new ObjectDisposedException(_nomeRecurso, "Impossível interagir com um recurso já descartado!");

            Console.WriteLine($"   [Recurso] A executar gravação física de dados em: {_nomeRecurso} -> '{texto}'");
        }

        // Método público da interface IDisposable
        public void Dispose()
        {
            Dispose(true); // Descarte acionado de forma limpa pelo código (Gera otimização)
            GC.SuppressFinalize(this); // Excelente prática: Evita que o objeto entre na fila lenta de finalizadores
        }

        // Padrão estrutural para proteger herança e finalizadores
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Aqui libertamos recursos que são objetos do próprio .NET (Ex: Streams geridas)
                    Console.WriteLine($"   [Dispose] A libertar objetos filhos geridos de: '{_nomeRecurso}'");
                }

                // Aqui libertamos recursos puramente nativos do Sistema Operacional (Ex: ponteiros de DLLs, sockets)
                Console.WriteLine($"   [Nativo] A fechar sockets físicos e 'handles' do S.O. para: '{_nomeRecurso}'");

                _disposed = true;
            }
        }

        // Finalizador (Destrutor) de emergência
        // Só será chamado se o programador se esquecer do 'using' ou do '.Dispose()' manual!
        ~RecursoExterno()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"   [🚨 VAZAMENTO] O programador esqueceu-se de descartar '{_nomeRecurso}'! Finalizador invocado.");
            Console.ResetColor();

            Dispose(false); // Libertamos apenas recursos nativos, os geridos podem já ter sido limpos pelo GC
        }
    }
    #endregion
}

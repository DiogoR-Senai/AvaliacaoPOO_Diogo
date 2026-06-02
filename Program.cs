using System;
using System.Collections.Generic;

namespace AvaliaçãoPOO_Diogo
{
    class Program
    {
        // Polimorfismo: Lista baseada na Interface
        private static readonly List<IRotina> Rotinas = new List<IRotina>();
        private static readonly GerenciadorLogs GerenciadorLogs = new GerenciadorLogs();

        static void Main(string[] args)
        {
            InicializarRotinas();
            int opcao;

            do
            {
                ExibirMenu();
                int.TryParse(Console.ReadLine(), out opcao);

                // Processa a opção selecionada
                ProcessarOpcao(opcao);

                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }

            } while (opcao != 0);
        }

        private static void InicializarRotinas()
        {
            Rotinas.Add(new LimpezaTemp());         // Índice 0
            Rotinas.Add(new MonitorMemoria());      // Índice 1
            Rotinas.Add(new BackupRotina());        // Índice 2
            Rotinas.Add(new OrganizadorArquivos()); // Índice 3
            Rotinas.Add(new DiagnosticoSistema());   // Índice 4
        }

        private static void ExibirMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("      SISTEMA DE AUTOMAÇÃO DE ROTINAS   ");
            Console.WriteLine("========================================");
            Console.WriteLine("1 - Executar Limpeza");
            Console.WriteLine("2 - Monitorar Memória");
            Console.WriteLine("3 - Fazer Backup");
            Console.WriteLine("4 - Organizar Arquivos");
            Console.WriteLine("5 - Diagnóstico");
            Console.WriteLine("6 - Executar Todas");
            Console.WriteLine("7 - Mostrar Logs (TXT / Memória)");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("========================================");
            Console.Write("Escolha uma opção: ");
        }

        private static void ProcessarOpcao(int opcao)
        {
            // Validação de intervalo do Menu
            if (opcao >= 1 && opcao <= 5)
            {
                // Polimorfismo em ação buscando pelo índice da lista
                IRotina rotinaSelecionada = Rotinas[opcao - 1];
                rotinaSelecionada.Executar();
                GerenciadorLogs.RegistrarLog(rotinaSelecionada.ObterDescricao());
            }
            else if (opcao == 6)
            {
                Console.Clear();
                Console.WriteLine(">>> EXECUTANDO TODAS AS ROTINAS AGENDADAS <<<\n");
                
                // Polimorfismo obrigatório usando foreach
                foreach (IRotina rotina in Rotinas)
                {
                    rotina.Executar();
                    GerenciadorLogs.RegistrarLog(rotina.ObterDescricao());
                    Console.WriteLine(new string('-', 30));
                }
            }
            else if (opcao == 7)
            {
                GerenciadorLogs.ExibirLogs();
            }
            else if (opcao == 0)
            {
                Console.WriteLine("Saindo do sistema... Até logo!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Opção inválida! Tente novamente.");
                Console.ResetColor();
            }
        }
    }
}
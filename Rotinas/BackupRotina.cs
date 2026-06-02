using System;
using System.Threading;

namespace AvaliaçãoPOO_Diogo
{
    public class BackupRotina : RotinaBase
    {
        public BackupRotina() : base("Backup Automático de Arquivos") { }

        public override void Executar()
        {
            ExibirCabecalho();
            try
            {
                Console.Write("Digite o caminho da pasta de ORIGEM: ");
                string origem = Console.ReadLine()!;

                Console.Write("Digite o caminho da pasta de DESTINO: ");
                string destino = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(origem) || string.IsNullOrWhiteSpace(destino))
                {
                    throw new ArgumentException("Os caminhos de origem e destino não podem ser vazios.");
                }

                Console.WriteLine($"\nCopiando dados de [{origem}] para [{destino}]...");
                Thread.Sleep(1500);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[SUCESSO] Backup realizado com sucesso!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERRO NO BACKUP] {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
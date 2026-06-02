using System;
using System.Threading;

namespace AvaliaçãoPOO_Diogo
{
    public class LimpezaTemp : RotinaBase
    {
        private int _quantidadeArquivosRemovidos;
        public LimpezaTemp() : base("Limpeza de Arquivos Temporários") { }

        public override void Executar()
        {
            ExibirCabecalho();
            try
            {
                Console.WriteLine("Escaneando diretórios temporários...");
                Thread.Sleep(1000); 

                Random random = new Random();
                _quantidadeArquivosRemovidos = random.Next(50, 300);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[SUCESSO] Limpeza concluída!");
                Console.WriteLine($"Total de arquivos removidos: {_quantidadeArquivosRemovidos} arquivos.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao executar limpeza: {ex.Message}");
            }
        }
    }
}
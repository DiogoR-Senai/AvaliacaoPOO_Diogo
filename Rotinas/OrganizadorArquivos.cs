using System;
using System.Threading;

namespace AvaliaçãoPOO_Diogo
{
    public class OrganizadorArquivos : RotinaBase
    {
        public OrganizadorArquivos() : base("Organizador de Arquivos") { }

        public override void Executar()
        {
            ExibirCabecalho();
            try
            {
                Console.WriteLine("Analisando a pasta 'Downloads'...");
                Thread.Sleep(1000);

                Console.WriteLine("-> Movendo .jpg, .png para /Imagens");
                Console.WriteLine("-> Movendo .mp4, .mkv para /Vídeos");
                Console.WriteLine("-> Movendo .pdf, .docx para /Documentos");
                Thread.Sleep(1000);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[SUCESSO] Arquivos organizados por categoria!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao organizar arquivos: {ex.Message}");
            }
        }
    }
}
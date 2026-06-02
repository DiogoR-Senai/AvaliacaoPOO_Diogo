using System;
using System.Collections.Generic;
using System.IO;

namespace AvaliaçãoPOO_Diogo
{
    public class GerenciadorLogs
    {
        private readonly List<string> _historicoLogs = new List<string>();
        private const string CaminhoArquivo = "log_rotinas.txt";

        public void RegistrarLog(string nomeRotina)
        {
            string mensagem = $"[{DateTime.Now}] Rotina '{nomeRotina}' executada com sucesso.";
            _historicoLogs.Add(mensagem);

            try
            {
                // Salva em TXT (Requisito Extra)
                File.AppendAllText(CaminhoArquivo, mensagem + Environment.NewLine);
            }
            catch { /* Ignora falhas de IO para simplificar */ }
        }

        public void ExibirLogs()
        {
            Console.Clear();
            Console.WriteLine("=== HISTÓRICO DE LOGS ===");
            
            if (_historicoLogs.Count == 0)
            {
                Console.WriteLine("Nenhum log registrado nesta sessão.");
            }
            else
            {
                foreach (var log in _historicoLogs)
                {
                    Console.WriteLine(log);
                }
            }
        }
    }
}
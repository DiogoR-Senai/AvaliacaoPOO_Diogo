using System;

namespace AvaliaçãoPOO_Diogo
{
    public class MonitorMemoria : RotinaBase
    {
        private double _usoMemoria;
        private const double LimiteAlerta = 80.0; // Limite de 80%

        public MonitorMemoria() : base("Monitor de Memória RAM") { }

        public override void Executar()
        {
            ExibirCabecalho();
            try
            {
                Random random = new Random();
                _usoMemoria = Math.Round(random.NextDouble() * 100, 2);

                Console.WriteLine($"Uso atual da memória: {_usoMemoria}%");

                VerificarLimite();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro no monitoramento: {ex.Message}");
            }
        }

        // Método Privado obrigatório
        private void VerificarLimite()
        {
            if (_usoMemoria > LimiteAlerta)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ALERTA] Uso de memória crítico ({_usoMemoria}%)! Acima do limite de {LimiteAlerta}%.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[OK] Uso de memória dentro dos parâmetros normais.");
                Console.ResetColor();
            }
        }
    }
}
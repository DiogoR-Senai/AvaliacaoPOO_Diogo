using System;

namespace AvaliaçãoPOO_Diogo
{
    public class DiagnosticoSistema : RotinaBase
    {
        public DiagnosticoSistema() : base("Diagnóstico Geral do Sistema") { }

        public override void Executar()
        {
            ExibirCabecalho();
            try
            {
                string maquina = Environment.MachineName;
                string usuario = Environment.UserName;
                string os = Environment.OSVersion.ToString();
                DateTime dataHora = DateTime.Now;

                Console.WriteLine($"Nome da Máquina: {maquina}");
                Console.WriteLine($"Usuário Ativo:  {usuario}");
                Console.WriteLine($"Sistema Op.:    {os}");
                Console.WriteLine($"Data e Hora:    {dataHora}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter diagnóstico: {ex.Message}");
            }
        }
    }
}
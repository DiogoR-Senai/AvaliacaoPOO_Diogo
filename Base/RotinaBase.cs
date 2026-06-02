using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AvaliaçãoPOO_Diogo
{
    public abstract class RotinaBase : IRotina
    {
        public string Nome { get; protected set; }
        public DateTime DataCriacao { get; private set; }

        protected RotinaBase(string nome)
        {
            Nome = nome;
            DataCriacao = DateTime.Now;
        }

        public abstract void Executar();
        public string ObterDescricao()
        {
            return $"{Nome} (Criada em: {DataCriacao})";
        }
        
        public virtual void ExibirCabecalho()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine($" EXECUTANDO: {Nome.ToUpper()}");
            Console.WriteLine("==================================================");
            Console.ResetColor();
        }
    }
}
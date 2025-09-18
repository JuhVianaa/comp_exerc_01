using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_exerc_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.LigarComputador();
        }

        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador inciado!");
            }
        }

        public class Computador
        {
            private Processador processador;

            public Computador()
            {
                processador = new Processador();
            }

            public void LigarComputador()
            {
                processador.Iniciar();
            }
        }
    }
}

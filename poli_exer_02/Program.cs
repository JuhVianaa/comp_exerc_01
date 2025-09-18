using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poli_exer_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor prof = new Professor();
            prof.Trabalhar();

            Engenheiro engenheiro = new Engenheiro();
            engenheiro.Trabalhar();
        }

        public class Funcionario
        {
            public virtual void Trabalhar()
            {
                Console.WriteLine("O funcionário trabalha!");
            }
        }

        public class Professor : Funcionario 
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O professor dá aula!");
            }
        }

        public class Engenheiro : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O engenheiro faz projetos!");
            }
        }
    }
}

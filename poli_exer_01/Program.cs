using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poli_exer_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operacoes calc = new Operacoes();            
            calc.Multiplicar(6, 5);
            calc.Multiplicar(3, 5, 1);
            calc.Multiplicar(10, 5, 0, 4);
        }
        public class Operacoes
        {
            public void Multiplicar(int a, int b)
            {
                Console.WriteLine(a * b);
            }
            public void Multiplicar(int a, int b, int c)
            {
                Console.WriteLine(a * b * c);
            }
            public void Multiplicar(int a, int b, int c, int d)
            {
                Console.WriteLine(a * b * c * d);
            }
        }
    }
}

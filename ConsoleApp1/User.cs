using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class User
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

         public void Comprimenta()
        {
            Console.WriteLine($"Ola meu nome eh {Nome} e tenho {Idade} e sou o mais velho(a)");
        }
    }
}

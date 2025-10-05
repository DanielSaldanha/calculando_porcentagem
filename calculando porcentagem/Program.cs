using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculando_porcentagem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o primeiro número (parte): ");
            double parte = double.Parse(Console.ReadLine());

            Console.Write("Digite o segundo número (total): ");
            double total = double.Parse(Console.ReadLine());

            if (total == 0)
            {
                Console.WriteLine("Erro: o total não pode ser zero.");
                return;
            }

            double porcentagem = (parte / total) * 100;

            Console.WriteLine($"{parte} é {porcentagem:F2}% de {total}");
        }
    }
}

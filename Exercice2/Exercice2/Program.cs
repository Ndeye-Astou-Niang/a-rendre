using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N,i;
            do{
                Console.WriteLine("Entrez un entier positif entre 1 et 20");
                N = int.Parse(Console.ReadLine());
            } while (N < 1 || N > 20);

            Console.WriteLine($"°°°°°°°°°°°° la table de multiplication de {N} °°°°°°°°°°");
            for (i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{N} * {i} = {N * i}");
            }
            Console.WriteLine($"°°°°°°°°°°°°  la factorielle de {N} °°°°°°°°°°");
            long res = 1;
            for (i = 2; i <= N; i++)
            {
                 res *= i;
            }
            Console.WriteLine($"{N}! = {res}");
        }
    }
}

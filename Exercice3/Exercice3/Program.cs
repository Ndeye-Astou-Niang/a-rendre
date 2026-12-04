using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Exercice3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N,i;
            do
            {
                Console.WriteLine("Entrer le nombre d'étudiant");
                N = int.Parse(Console.ReadLine());
            } while (N <= 0);

            double [] tab= new double[N];


            for (i = 1; i <= N; i++) {
                do{
                    Console.WriteLine($"Entrer la note de l'etudiant {i} : ");
                    tab[i] = double.Parse(Console.ReadLine());
                } while (tab[i] > 20 || tab[i] <0);
                
            }

            AfficherNotes(tab);
            double moyenne = CalculerMoyenne(tab);
            Console.WriteLine($"La moyenne des notes du tableau est : {moyenne}");
            int admi = CompterAdmis(tab); 
            Console.WriteLine($"Le nombre de notes\r\nsupérieures ou égales à 10 est : {admi}");
            double min=TrouverMin(tab);
            Console.WriteLine($"La note la plus basse est : {min}");
            double max = TrouverMax(tab);
            Console.WriteLine($"La note la plus élevée. est : {max}");
        }
        public static double CalculerMoyenne(double[] notes)
        {
            int i;
            double somme = 0;
            double moyenne=0;
            double taille = notes.Length;
            for (i = 0; i < notes.Length; i++)
            {
                somme += notes[i];
                moyenne = somme / taille; 
            }
            return moyenne;
        }
        public static double TrouverMax(double[] notes)
        {
            int i;
            double max = 0;
            for (i = 0; i < notes.Length; i++)
            {
                if (i == 0) {
                    max = notes[i];
                } else {
                    if (max < notes[i])
                    {
                        max = notes[i];
                    }
                        
                 }
            }
            return max;
        }
        public static double TrouverMin(double[] notes)
        {
            int i;
            double min = 0;
            for (i = 0; i < notes.Length; i++)
            {
                if (i == 0)
                {
                    min = notes[i];
                }
                else
                {
                    if (notes[i] < min)
                    {
                        min = notes[i];
                    }

                }
            }
            return min;
        }
        public static int CompterAdmis(double[] notes)
        {
            int i, cpt = 0;
            for (i = 0; i < notes.Length; i++)
            {
                if (notes[i] >= 10)
                {
                    cpt++;
                }
            }
            return cpt;

        }
        public static void AfficherNotes(double[] notes)
        {
            int i;
            Console.WriteLine($"Les notes sont :");
            for (i = 0; i < notes.Length; i++)
            {
                Console.WriteLine($"{notes[i]} |");
            }
        }

    }
}

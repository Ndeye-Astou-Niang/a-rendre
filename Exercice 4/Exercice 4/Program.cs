using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CompteBancaire Compte1 = new CompteBancaire("NC001", "Ndeye Astou Niang",25000);
            CompteBancaire Compte2 = new CompteBancaire("NC002", "Souleymane Niang",300000);

            Console.WriteLine("Depot & Retrait d'argent ");
            Compte1.Deposer(100000);
            Compte2.Retirer(50000);

            Console.WriteLine("Retrait supérieur au solde disponible pour vérifier du contrôle");
            Compte2.Retirer(700000);

        }




        public class CompteBancaire
        {
            public string NumeroCompte { get; set; }
            public string Titulaire { get; set; }
            public double Solde { get; private set; }

            public CompteBancaire(string numeroCompte, string titulaire, double soldeInitial = 0)
            {
                NumeroCompte = numeroCompte;
                Titulaire = titulaire;
                Solde = soldeInitial;
                if (Solde < 0)
                {
                    Console.WriteLine("Solde initial négatif refusé ");
                }

            }

            public void Deposer(double montant)
            {
                if (montant <= 0)
                {
                    Console.WriteLine("le montant au solde doit être strictement positif");
                    return;
                }
                Solde += montant;
                Console.WriteLine($"Le montant {montant} est ajouté au compte numéro {NumeroCompte} avec succés. Nouveau solde : {Solde}");
            }

            public void Retirer(double montant)
            {
                if (montant <= 0)
                {
                    Console.WriteLine("le montant au solde doit être strictement positif ; Montant invalide");
                    return;
                }
                else if (montant > Solde)
                {
                    Console.WriteLine("Votre solde est insuffisant !!");
                    return;
                }
                else
                {
                    Solde -= montant;
                    Console.WriteLine($"Le montant {montant} est retiré au compte numéro {NumeroCompte} avec succés. Nouveau solde : {Solde}");

                }
            }
            public void AfficherInfos()
            {
                Console.WriteLine("°°°°°°°°°° Compte Bancaire °°°°°°°°°°°°");
                Console.WriteLine($"Le numéro de Compte : {NumeroCompte}  || Le titulaire : {Titulaire} || Le solde actuel : {Solde}");
            }

            public bool Transferer(CompteBancaire destinataire, double montant)
            {
                if (destinataire == null)
                {
                    Console.WriteLine("Erreur : compte destinataire invalide.");
                    return false;
                }

                if (montant <= 0)
                {
                    Console.WriteLine("Montant invalide");
                    return false;
                }

                if (montant > Solde)
                {
                    Console.WriteLine("Solde insuffisant");
                    return false;
                }

                Solde -= montant;
                destinataire.Solde += montant;
                Console.WriteLine($"Transfert de {montant} de {NumeroCompte} vers {destinataire.NumeroCompte} effectué avec succés.");
                return true;
            }
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Inserisci il nome del proprietario della rubrica:");
        string nomeRubrica = Console.ReadLine();
        Rubrica rubrica = new Rubrica(nomeRubrica);

        bool esci = false;
        while (!esci)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Aggiungi contatto");
            Console.WriteLine("2. Elimina contatto");
            Console.WriteLine("3. Modifica contatto");
            Console.WriteLine("4. Ricerca contatto");
            Console.WriteLine("0. Esci");
            Console.Write("Scelta: ");
            int scelta = int.Parse(Console.ReadLine());

            switch (scelta)
            {
                case 1:
                    Console.WriteLine("Nome e cognome del contatto:");
                    string nome = Console.ReadLine();
                    Console.WriteLine("Telefono:");
                    string tel = Console.ReadLine();
                    Console.WriteLine("Email:");
                    string email = Console.ReadLine();
                    Console.WriteLine("Data compleanno (yyyy-MM-dd):");
                    DateTime data = DateTime.Parse(Console.ReadLine());
                    rubrica.AggiungiContatto(nome, new Contatto(tel, email, data));
                    Console.WriteLine("Contatto aggiunto!");
                    break;
                case 2:
                    Console.WriteLine("Nome e cognome da eliminare:");
                    rubrica.EliminaContatto(Console.ReadLine());
                    break;
                case 3:
                    Console.WriteLine("Nome e cognome da modificare:");
                    rubrica.ModificaContatto(Console.ReadLine());
                    break;
                case 4:
                    Console.WriteLine("Nome e cognome da cercare:");
                    rubrica.RicercaContatto(Console.ReadLine());
                    break;
                case 0:
                    esci = true;
                    break;
                default:
                    Console.WriteLine("Scelta non valida.");
                    break;
            }
        }
    }
}



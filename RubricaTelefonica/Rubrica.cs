using System;
using System.Collections.Generic;

public class Rubrica
{
    private string nomeCognome;
    private Dictionary<string, Contatto> rubrica;

    public Rubrica(string nomeCognome)
    {
        this.nomeCognome = nomeCognome;
        this.rubrica = new Dictionary<string, Contatto>();
    }

    public string NomeCognome
    {
        get { return nomeCognome; }
        set { nomeCognome = value; }
    }

    public void AggiungiContatto(string nomeCognome, Contatto contatto)
    {
        if (!rubrica.ContainsKey(nomeCognome))
        {
            rubrica.Add(nomeCognome, contatto);
        }
        else
        {
            Console.WriteLine("Contatto già esistente.");
        }
    }

    public void EliminaContatto(string nomeCognome)
    {
        if (rubrica.ContainsKey(nomeCognome))
        {
            rubrica.Remove(nomeCognome);
            Console.WriteLine("Contatto ELIMINATO.");
        }
        else
        {
            Console.WriteLine("Contatto NON trovato.");
        }
    }

    public void ModificaContatto(string nomeCognome)
    {
        if (!rubrica.TryGetValue(nomeCognome, out Contatto contatto))
        {
            Console.WriteLine("Contatto NON trovato.");
            return;
        }
        Console.WriteLine("Cosa vuoi modificare?\n1.Telefono\n2.Email\n3.Data Compleanno");
        int mod = int.Parse(Console.ReadLine());
        switch (mod)
        {
            case 1:
                Console.WriteLine("Inserisci il nuovo numero di telefono:");
                contatto.Telefono = Console.ReadLine();
                break;
            case 2:
                Console.WriteLine("Inserisci la nuova email:");
                contatto.Email = Console.ReadLine();
                break;
            case 3:
                Console.WriteLine("Inserisci la nuova data di compleanno (formato: yyyy-MM-dd):");
                contatto.DataCompleanno = DateTime.Parse(Console.ReadLine());
                break;
            default:
                Console.WriteLine("Scelta NON valida.");
                break;
        }
    }

    public void RicercaContatto(string nomeCognome)
    {
        if (rubrica.TryGetValue(nomeCognome, out Contatto contatto))
        {
            Console.WriteLine($"Nome: {nomeCognome}, Tel: {contatto.Telefono}, Email: {contatto.Email}, Compleanno: {contatto.DataCompleanno.ToString("dd/MM/yyyy")}");
        }
        else
        {
            Console.WriteLine("Contatto NON trovato.");
        }
    }
}
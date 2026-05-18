using System;
public class Contatto
{
    private string telefono;
    private string email;
    private DateTime dataCompleanno;

    public Contatto( string telefono, string email, DateTime dataCompleanno)
    {
        this.telefono = telefono;
        this.email = email;
        this.dataCompleanno = dataCompleanno;
    }

    public string Telefono
    {
        get { return telefono; }
        set {
            if (value.Length >= 10 && value.Length <= 13) //si può inserire numero con o senza prefisso
            {
                telefono = value;
            }
            else
            {
                Console.WriteLine("Errore nell'inserimento del numero di telefono.");
                return;
            }
        }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    public DateTime DataCompleanno
    {
        get { return dataCompleanno; }
        set { dataCompleanno = value; }
    }
}
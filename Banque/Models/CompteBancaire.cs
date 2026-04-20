using System;

abstract class CompteBancaire
{
    public string Numero { get; set; }
    public Client Titulaire { get; set; }
    public decimal Solde { get; set; }
    public string Devise { get; set; }

    public virtual void Crediter(decimal montant)
    {
        if (montant <= 0)
        {
            Console.WriteLine("Montant invalide.");
            return;
        }

        Solde += montant;
    }

    public virtual void Debiter(decimal montant)
    {
        if (montant <= 0)
        {
            Console.WriteLine("Montant invalide.");
            return;
        }

        if (Solde < montant)
        {
            Console.WriteLine("Solde insuffisant.");
            return;
        }

        Solde -= montant;
    }

    public virtual void AfficherResume()
    {
        string nom = Titulaire != null ? Titulaire.Nom : "(sans titulaire)";
        string devise = string.IsNullOrWhiteSpace(Devise) ? "EUR" : Devise;
        Console.WriteLine($"{Numero} - {nom} - {Solde} {devise}");
    }
}

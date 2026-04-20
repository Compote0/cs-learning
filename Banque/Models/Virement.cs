using System;

class Virement : Transaction
{
    public CompteBancaire CompteSource { get; set; }
    public CompteBancaire CompteDestination { get; set; }

    public void Execute()
    {
        if (CompteSource == null || CompteDestination == null)
        {
            Console.WriteLine("Comptes invalides.");
            return;
        }

        if (Montant <= 0)
        {
            Console.WriteLine("Montant invalide.");
            return;
        }

        decimal soldeAvant = CompteSource.Solde;
        CompteSource.Debiter(Montant);
        if (CompteSource.Solde == soldeAvant)
        {
            return;
        }

        CompteDestination.Crediter(Montant);
        Date = DateTime.Now;
        Type = "virement";
        if (string.IsNullOrWhiteSpace(Libelle))
        {
            Libelle = $"{CompteSource.Numero} -> {CompteDestination.Numero}";
        }
    }

    public override void Decrire()
    {
        string src = CompteSource != null ? CompteSource.Numero : "?";
        string dst = CompteDestination != null ? CompteDestination.Numero : "?";
        Console.WriteLine($"{Date:yyyy-MM-dd HH:mm} - virement - {Montant} - {src} -> {dst} - {Libelle}");
    }
}

using System;

class CompteCourant : CompteBancaire
{
    public decimal DecouvertAutorise { get; set; }

    public override void Debiter(decimal montant)
    {
        if (montant <= 0)
        {
            Console.WriteLine("Montant invalide.");
            return;
        }

        decimal soldeApres = Solde - montant;
        if (soldeApres < -DecouvertAutorise)
        {
            Console.WriteLine("Dépassement du découvert autorisé.");
            return;
        }

        Solde -= montant;
    }
}

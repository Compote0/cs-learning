using System;

class CompteEpargne : CompteBancaire
{
    public decimal TauxInteret { get; set; }

    public void AjouterInterets()
    {
        if (TauxInteret <= 0)
        {
            Console.WriteLine("Taux invalide.");
            return;
        }

        decimal interets = Solde * (TauxInteret / 100m);
        Solde += interets;
    }
}

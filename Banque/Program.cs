using System;

class Program
{
    static void Main()
    {
        Banque banque = new Banque();
        banque.Nom = "Ma banque";

        Client client1 = new Client(1, "Jean Dupont", "Paris");
        Client client2 = new Client(2, "Marie Martin", "Toulouse");

        CompteCourant C01 = new CompteCourant();
        C01.Numero = "C01";
        C01.Titulaire = client1;
        C01.Devise = "EUR";
        C01.Solde = 200m;
        C01.DecouvertAutorise = 100m;

        CompteEpargne E01 = new CompteEpargne();
        E01.Numero = "E01";
        E01.Titulaire = client2;
        E01.Devise = "EUR";
        E01.Solde = 500m;
        E01.TauxInteret = 2m;

        banque.OuvrirCompte(C01);
        banque.OuvrirCompte(E01);

        Console.WriteLine("=== " + banque.Nom + " ===");
        MenuConsole menu = new MenuConsole(banque);
        menu.LireChoix();
    }
}
using System;

class MenuConsole
{
    private Banque banque;

    public MenuConsole(Banque banque)
    {
        this.banque = banque;
    }

    public void AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Lister les clients");
        Console.WriteLine("2 - Lister les comptes");
        Console.WriteLine("3 - Créditer un compte");
        Console.WriteLine("4 - Débiter un compte");
        Console.WriteLine("5 - Virement");
        Console.WriteLine("0 - Quitter");
    }

    public void LireChoix()
    {
        while (true)
        {
            AfficherMenu();
            Console.Write("Choix: ");
            string choix = Console.ReadLine();

            if (choix == "0")
            {
                return;
            }

            if (choix == "1")
            {
                if (banque.Clients.Count == 0)
                {
                    Console.WriteLine("Aucun client.");
                }
                else
                {
                    foreach (Client c in banque.Clients)
                    {
                        c.AfficherInfos();
                        Console.WriteLine();
                    }
                }
            }
            else if (choix == "2")
            {
                if (banque.Comptes.Count == 0)
                {
                    Console.WriteLine("Aucun compte.");
                }
                else
                {
                    foreach (CompteBancaire c in banque.Comptes)
                    {
                        c.AfficherResume();
                    }
                }
            }
            else if (choix == "3")
            {
                Console.Write("Numéro du compte: ");
                string numero = Console.ReadLine();
                CompteBancaire compte = banque.RechercherCompte(numero);
                if (compte == null)
                {
                    Console.WriteLine("Compte introuvable.");
                    continue;
                }

                Console.Write("Montant: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal montant))
                {
                    Console.WriteLine("Montant invalide.");
                    continue;
                }

                compte.Crediter(montant);
                compte.AfficherResume();
            }
            else if (choix == "4")
            {
                Console.Write("Numéro du compte: ");
                string numero = Console.ReadLine();
                CompteBancaire compte = banque.RechercherCompte(numero);
                if (compte == null)
                {
                    Console.WriteLine("Compte introuvable.");
                    continue;
                }

                Console.Write("Montant: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal montant))
                {
                    Console.WriteLine("Montant invalide.");
                    continue;
                }

                compte.Debiter(montant);
                compte.AfficherResume();
            }
            else if (choix == "5")
            {
                Console.Write("Compte source: ");
                string src = Console.ReadLine();
                Console.Write("Compte destination: ");
                string dst = Console.ReadLine();

                CompteBancaire compteSource = banque.RechercherCompte(src);
                CompteBancaire compteDestination = banque.RechercherCompte(dst);

                if (compteSource == null || compteDestination == null)
                {
                    Console.WriteLine("Compte(s) introuvable(s).");
                    continue;
                }

                Console.Write("Montant: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal montant))
                {
                    Console.WriteLine("Montant invalide.");
                    continue;
                }

                Virement transfer = new Virement();
                transfer.CompteSource = compteSource;
                transfer.CompteDestination = compteDestination;
                transfer.Montant = montant;
                transfer.Execute();
                transfer.Decrire();
            }
            else
            {
                Console.WriteLine("Choix invalide.");
            }
        }
    }
}

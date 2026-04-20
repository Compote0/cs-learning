using System.Collections.Generic;

class Banque
{
    public string Nom { get; set; }
    public List<Client> Clients { get; set; }
    public List<CompteBancaire> Comptes { get; set; }

    public Banque()
    {
        Clients = new List<Client>();
        Comptes = new List<CompteBancaire>();
    }

    public void OuvrirCompte(CompteBancaire compte)
    {
        if (compte != null && !Comptes.Contains(compte)) 
        { 
            Comptes.Add(compte); 
        }


        if (compte.Titulaire != null)
        {
            if (!Clients.Contains(compte.Titulaire))
            {
                Clients.Add(compte.Titulaire);
            }

            if (compte.Titulaire.Comptes != null && !compte.Titulaire.Comptes.Contains(compte))
            {
                compte.Titulaire.Comptes.Add(compte);
            }
        }
    }

    public void FermerCompte(string numeroCompte)
    {
        CompteBancaire compte = RechercherCompte(numeroCompte);
        if (compte == null)
        {
            return;
        }

        Comptes.Remove(compte);
        if (compte.Titulaire != null && compte.Titulaire.Comptes != null)
        {
            compte.Titulaire.Comptes.Remove(compte);
        }
    }

    public CompteBancaire RechercherCompte(string numeroCompte)
    {
        if (string.IsNullOrWhiteSpace(numeroCompte))
        {
            return null;
        }

        foreach (CompteBancaire c in Comptes)
        {
            if (c != null && c.Numero == numeroCompte)
            {
                return c;
            }
        }

        return null;
    }
}

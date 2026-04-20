using System.Collections.Generic;

// client : a une liste de comptebancaire
// 1-N comptes 
class Client
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Adresse { get; set; }
    public List<CompteBancaire> Comptes { get; set; }

    public Client()
    {
        Comptes = new List<CompteBancaire>();
    }

    public Client(int id, string nom, string adresse)
    {
        Id = id;
        Nom = nom;
        Adresse = adresse;
        Comptes = new List<CompteBancaire>();
    }

    public void AjouterCompte(CompteBancaire compte)
    {
        Comptes.Add(compte);
    }

    public void AfficherInfos()
    {
        Console.WriteLine($"Client ID: {Id}");
        Console.WriteLine($"Nom: {Nom}");
        Console.WriteLine($"Adresse: {Adresse}");
        Console.WriteLine($"Nombre de comptes: {Comptes.Count}");
    }
}

using System;

class Transaction
{
    public decimal Montant { get; set; } 
    public DateTime Date { get; set; }
    public string Type { get; set; } 
    public string Libelle { get; set; }

    public virtual void Decrire()
    {
        Console.WriteLine($"{Date:yyyy-MM-dd HH:mm} - {Type} - {Montant} - {Libelle}");
    }
}

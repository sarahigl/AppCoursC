namespace POOAdvanced.Model;

public abstract class Boisson
{
    //encapsulation
    public string Nom { get; protected set; } //protected set empêche modification extérieure
    public decimal Prix { get; protected set; }

    public Boisson(string nom, decimal prix)
    {
        Nom = nom;
        Prix = prix;
    }

    public virtual void Afficher()
    {
        Console.WriteLine($"{Nom} - {Prix}€");
    }
}
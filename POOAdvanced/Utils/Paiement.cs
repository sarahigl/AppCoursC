namespace POOAdvanced.Utils;

public class Paiement : IPaiement
{
    public bool Payer(decimal montant)
    {
        Console.WriteLine($"Veuillez entrer {montant}€ : ");
        decimal entree = decimal.Parse(Console.ReadLine());

        return entree >= montant;
    }
}
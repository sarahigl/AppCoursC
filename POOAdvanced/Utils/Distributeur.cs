using POOAdvanced.Model;

namespace POOAdvanced.Utils;

public class Distributeur
{
    private List<Boisson> boissons;
    private IPaiement systemePaiement;

    public Distributeur(IPaiement paiement)
    {
        boissons = new List<Boisson>();
        systemePaiement = paiement;
    }

    public void AjouterBoisson(Boisson boisson)
    {
        boissons.Add(boisson);
    }

    public void AfficherMenu()
    {
        for (int i = 0; i < boissons.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            boissons[i].Afficher();
        }
    }

    public void Acheter(int choix)
    {
        if (choix < 1 || choix > boissons.Count)
        {
            Console.WriteLine("Choix invalide.");
            return;
        }

        Boisson selection = boissons[choix - 1];

        if (systemePaiement.Payer(selection.Prix))
        {
            Console.WriteLine($"Voici votre {selection.Nom} ☕");
        }
        else
        {
            Console.WriteLine("Paiement insuffisant.");
        }
    }
}
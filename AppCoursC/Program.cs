// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello mon amis tu veux jouer à un jeu ?");
string answer = Console.ReadLine();
Console.WriteLine("Tu as dis "+ answer + " ?");
string answer2 = Console.ReadLine();
if (answer2 == "oui")
{
    Console.WriteLine("PERDU c'etait un ni oui ni non.");
}
Console.WriteLine("Bien jouer c'était un piège tu échappes au goulag. Heureux ?");
Console.ReadLine();
Console.WriteLine("c'est faux. C'est l'heure des maths le goulag obligatoire. Donne moi une addition simple fisa.");
string calcul = Console.ReadLine();
int somme = 0;
string nmbActuel = "";

foreach (var c in calcul)
{
    if (c != '+')
    {
        nmbActuel += c;
    }
    else
    {
        somme += int.Parse(nmbActuel);
        nmbActuel = "";
    }
}

somme += int.Parse(nmbActuel);

Console.WriteLine("Boom la  sommme => " + somme);
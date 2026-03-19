using Console_bibliotheque.Class;

List<Bibliotheque> bibliotheques = new List<Bibliotheque>();
List<Livre> livres = new List<Livre>();
List<Auteur> auteurs = new List<Auteur>();

Console.WriteLine("Bonjour et bienvenue dans la gestion de bibliotheque et d'autres trucs trop bien !");
int choix = 1;
int choixSelect;
while (choix != 0)
{
    Console.WriteLine("Que voulez vous faire ? : \n 1 - Gestion de bibliotheque \n 2 - Gestion d'auteur \n 3 - Gestion de livre \n 0 - Quitter l'application");
    choix = Convert.ToInt32(Console.ReadLine());
    switch (choix)
    {
        case 1:
            Console.WriteLine("Gestion de bibliotheque : \n1 - Créer une bibliotheque \n 2 - Ajouter des livres à une bibliotheque \n 3 - Afficher tous les livres d'une bibliotheque \n 4 - rechercher un livre \n 0 - Revenir en arriere");
            int choixBiblio = Convert.ToInt32(Console.ReadLine());
            switch (choixBiblio)
            {
                case 1: 
                    Console.WriteLine("Entrez le nom de la bibliotheque que vous voulez créer");
                    string nom = Console.ReadLine();
                    Bibliotheque b = new Bibliotheque(nom);
                    bibliotheques.Add(b);
                    Console.WriteLine("Bibliotheque crée : " + b + "\n appuyer pour continuer");
                    Console.ReadLine();
                break;
                case 2:
                    if (bibliotheques.Count == 0)
                    {
                        Console.WriteLine("Il n'existe pas encore de bibliotheque ! \n appuyer pour continuer");
                        Console.ReadLine();
                        break;
                    }
                    if(livres.Count == 0)
                    {
                        Console.WriteLine("Il n'existe pas encore de livre ! \n appuyer pour continuer");
                        Console.ReadLine();
                        break;
                    }
                    Console.WriteLine("Selectionne la bibliotheque ou tu veux ajouter des livres");
                    int i = 0;
                    foreach (Bibliotheque bibliotheque in bibliotheques)
                    {
                        Console.WriteLine(i + " - "+ bibliotheque.Nom);
                        i++;
                    }
                    do
                    {
                        choixSelect = Convert.ToInt32(Console.ReadLine());
                    } while (choixSelect < 0 || choixSelect >= bibliotheques.Count);
                    Bibliotheque biblio = bibliotheques[choixSelect];

                    Console.WriteLine("Selectionnez le livre à ajouter");
                    i = 0;
                    foreach(Livre livre in livres)
                    {
                        Console.WriteLine(i + " - "+ livre.Nom);
                        i++;
                    }
                    do
                    {
                        choixSelect = Convert.ToInt32(Console.ReadLine());
                    } while (choixSelect < 0 || choixSelect >= livres.Count);
                    Livre l = livres[choixSelect];
                    biblio.AjouterLivre(l);
                    Console.WriteLine("le livre a été ajouté \n appuyer pour continuer");
                    Console.ReadLine();
                    break;
                case 3:
                    if (bibliotheques.Count == 0)
                    {
                        Console.WriteLine("Il n'existe pas encore de bibliotheque ! \n appuyer pour continuer");
                        Console.ReadLine();
                        break;
                    }
                    Console.WriteLine("Selectionne la bibliotheque ou tu veux voir tous les livres");
                    int ii = 0;
                    foreach (Bibliotheque bibliotheque in bibliotheques)
                    {
                        Console.WriteLine(ii + " - " + bibliotheque.Nom);
                        ii++;
                    }
                    do
                    {
                        choixSelect = Convert.ToInt32(Console.ReadLine());
                    } while (choixSelect < 0 || choixSelect >= bibliotheques.Count);
                    bibliotheques[choixSelect].AfficherTousLesLivres();
                    Console.WriteLine("\n appuyer pour continuer");
                    Console.ReadLine();
                    break;
                case 4:
                    Console.WriteLine("pas encore implementé \n appuyer pour continuer");
                    Console.ReadLine();
                    break;
            }

        break;
        case 2:
            Console.WriteLine("Gestion d'auteur : \n1 - Ajouter un auteur \n 0 - Revenir en arriere");
            int choixAut = Convert.ToInt32(Console.ReadLine());
            switch (choixAut)
            {
                case 1:
                    Console.WriteLine("Nom de l'auteur : ");
                    string nom = Console.ReadLine();
                    Console.WriteLine("Prenom de l'auteur : ");
                    string prenom = Console.ReadLine();
                    Auteur a = new Auteur(nom, prenom);
                    auteurs.Add(a);
                    Console.WriteLine("Auteur crée" + a +"\n appuyer pour continuer");
                    Console.ReadLine();
                    break;
                default:
                    break;
            }
            break;
        case 3:
            Console.WriteLine("Gestion de livre : \n1 - Ajouter un livre \n 0 - Revenir en arriere");
            int choixLivre = Convert.ToInt32(Console.ReadLine());
            switch (choixLivre)
            {
                case 1:
                    if (auteurs.Count == 0)
                    {
                        Console.WriteLine("Il n'existe pas encore d'auteur, impossible d'ajouter un livre !");
                        break;
                    }
                    Console.WriteLine("Nom du livre : ");
                    string nom = Console.ReadLine();
                    Console.WriteLine("Nombre de page : ");
                    int nbPage = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Selectionnez l'auteur du livre");
                    int i = 0;
                    foreach (Auteur a in auteurs)
                    {
                        Console.WriteLine(i + " - " + a.Nom);
                        i++;
                    }
                    do
                    {
                        choixSelect = Convert.ToInt32(Console.ReadLine());
                    } while (choixSelect < 0 || choixSelect >= auteurs.Count);
                    Auteur auteur = auteurs[choixSelect];
                    Livre l = new Livre(nom, nbPage, auteur);
                    livres.Add(l);
                    Console.WriteLine("Livre ajouté : " + l +"\n appuyer pour continuer");
                    Console.ReadLine();
                    break;
            }
            break;
        default:
            break;
    }
}

Console.WriteLine(@"
    _________________
   <  Aurevoir et merci ! >
    -----------------
             \   ^__^
              \  (♥♥)\_______
                 (__)\       )\/\
                     ||----w |        
                     ||     ||
");
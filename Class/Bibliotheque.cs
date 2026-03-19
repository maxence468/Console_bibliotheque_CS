using System;
using System.Collections.Generic;
using System.Text;

namespace Console_bibliotheque.Class
{
    internal class Bibliotheque
    {
        public string Nom { get; set; }
        public List<Livre> Livres { get; set; }

        public Bibliotheque(string nom, List<Livre> livres)
        {
            this.Nom = nom;
            this.Livres = livres;
        }
        public Bibliotheque(string nom) {
            this.Nom = nom;
            this.Livres = new List<Livre>();
        }

        public void AjouterLivre(Livre livre)
        {
            this.Livres.Add(livre);
        }
        public void ViderBibliotheque()
        {
            this.Livres.Clear();
        }
        public void SupprimerLivre(Livre livre)
        {
            this.Livres.Remove(livre);
        }

        public Livre RechercherLivre(string nom)
        {
            for(int i = 0; i < this.Livres.Count; i++)
            {
                if (Livres[i].Nom == nom)
                {
                    return this.Livres[i];
                }
            }

            return null;
        }

        public void AfficherTousLesLivres()
        {
            Console.WriteLine("Tous les livres de la bibliotheque " + this.Nom + " : ");
            foreach(Livre l in this.Livres)
            {
                Console.WriteLine(l);
            }

        }

        public override string ToString()
        {
            string livres = "\n";
            for (int i = 0; i < Livres.Count; i++) {
                livres += i + ". " + Livres[i].Nom + ", \n";
            }

            return "La bibliotheque : " + Nom+ " contient les livres : " + livres;
        }


    }
}

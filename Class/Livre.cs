using System;
using System.Collections.Generic;
using System.Text;

namespace Console_bibliotheque.Class
{
    internal class Livre
    {
        public string Nom {  get; set; }
        public int NbPage { get; set; }
        public Auteur Auteur { get; set; }

        public Livre(string nom, int nbPage, Auteur auteur) {
            this.Nom = nom;
            this.NbPage = nbPage;
            this.Auteur = auteur;  
        }

        public override string ToString()
        {
            return "Livre : " + Nom + ", Auteur : "+ Auteur.Nom +" "+ Auteur.Prenom + ", nombre de pages : "+ NbPage;
        }


    }
}

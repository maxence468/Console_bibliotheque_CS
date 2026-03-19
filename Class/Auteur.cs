using System;
using System.Collections.Generic;
using System.Text;

namespace Console_bibliotheque.Class
{
    internal class Auteur
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public Auteur(string nom, string prenom)
        {
            this.Nom = nom;
            this.Prenom = prenom;
        }
        public override string ToString() {
            return "Le nom de l'auteur est " + Nom + ", son prenom est " + Prenom;
        }




    }
}

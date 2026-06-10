using System;
using System.Collections.Generic;

namespace GSB.Ordonnances.Models
{
    public class Patient : Personne
    {
        // ATTRIBUTS
        private string numeroSecu;

        // ACCESSEURS / MUTATEURS
        public string getNumeroSecu() { return this.numeroSecu; }
        public void setNumeroSecu(string newNumeroSecu) { this.numeroSecu = newNumeroSecu; }

        // PROPRIÉTÉS (nécessaires pour le DataGridView)
        public string NumeroSecu
        {
            get { return numeroSecu; }
            set { numeroSecu = value; }
        }
        public List<string> Allergies { get; set; } = new List<string>();

        // CONSTRUCTEURS
        public Patient() { }
        public Patient(string nom, string prenom, DateTime dateNaissance, string numeroSecu)
            : base(nom, prenom, dateNaissance)
        {
            this.numeroSecu = numeroSecu;
        }

        // MÉTHODES
        public bool EstMajeur()
        {
            return CalculerAge() >= 18;
        }

        public override string Presentation()
        {
            return getPrenom() + " " + getNom().ToUpper();
        }
    }
}
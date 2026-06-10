using System;

namespace GSB.Ordonnances.Models
{
    public abstract class Personne
    {
        // ATTRIBUTS
        private string nom;
        private string prenom;
        private DateTime dateNaissance;

        // ACCESSEURS / MUTATEURS
        public string getNom() { return this.nom; }
        public string getPrenom() { return this.prenom; }
        public DateTime getDateNaissance() { return this.dateNaissance; }
        public void setNom(string newNom) { this.nom = newNom; }
        public void setPrenom(string newPrenom) { this.prenom = newPrenom; }
        public void setDateNaissance(DateTime newDateNaissance) { this.dateNaissance = newDateNaissance; }

        // PROPRIÉTÉS (nécessaires pour le DataGridView)
        public int Id { get; set; }
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
        public string NomComplet
        {
            get { return prenom + " " + nom.ToUpper(); }
        }
        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }
        public DateTime DateNaissance
        {
            get { return dateNaissance; }
            set { dateNaissance = value; }
        }

        // CONSTRUCTEURS
        public Personne() { }
        public Personne(string nom, string prenom, DateTime dateNaissance)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.dateNaissance = dateNaissance;
        }

        // MÉTHODES
        public int CalculerAge()
        {
            int age = DateTime.Today.Year - dateNaissance.Year;
            if (DateTime.Today < dateNaissance.AddYears(age)) age--;
            return age;
        }

        public virtual string Presentation()
        {
            return prenom + " " + nom.ToUpper();
        }
    }
}
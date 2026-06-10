using System;

namespace GSB.Ordonnances.Models
{
    public class Medecin : Personne
    {
        // ATTRIBUTS
        private string numeroRPPS;
        private string specialite;
        private string motDePasse;

        // ACCESSEURS / MUTATEURS
        public string getNumeroRPPS() { return this.numeroRPPS; }
        public string getSpecialite() { return this.specialite; }
        public string getMotDePasse() { return this.motDePasse; }
        public void setNumeroRPPS(string newNumeroRPPS) { this.numeroRPPS = newNumeroRPPS; }
        public void setSpecialite(string newSpecialite) { this.specialite = newSpecialite; }
        public void setMotDePasse(string newMotDePasse) { this.motDePasse = newMotDePasse; }

        // PROPRIÉTÉS (nécessaires pour les ComboBox)
        public string NumeroRPPS
        {
            get { return numeroRPPS; }
            set { numeroRPPS = value; }
        }
        public string Specialite
        {
            get { return specialite; }
            set { specialite = value; }
        }

        // CONSTRUCTEURS
        public Medecin() { }
        public Medecin(string nom, string prenom, DateTime dateNaissance,
                       string numeroRPPS, string specialite, string motDePasse)
            : base(nom, prenom, dateNaissance)
        {
            this.numeroRPPS = numeroRPPS;
            this.specialite = specialite;
            this.motDePasse = motDePasse;
        }

        // MÉTHODES
        public override string Presentation()
        {
            return "Dr " + getNom().ToUpper() + ", " + specialite;
        }
    }
}
using System.Collections.Generic;

namespace GSB.Ordonnances.Models
{
    public class Medicament
    {
        // ATTRIBUTS
        private string nom;
        private string dosage;
        private List<Molecule> molecules;

        // ACCESSEURS / MUTATEURS
        public string getNom() { return this.nom; }
        public string getDosage() { return this.dosage; }
        public void setNom(string newNom) { this.nom = newNom; }
        public void setDosage(string newDosage) { this.dosage = newDosage; }

        // PROPRIÉTÉS (nécessaires pour le DataGridView et les ComboBox)
        public int Id { get; set; }
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
        public string Dosage
        {
            get { return dosage; }
            set { dosage = value; }
        }

        public List<Molecule> Molecules
        {
            get { return molecules; }
            set { molecules = value; }
        }

        // CONSTRUCTEURS
        public Medicament()
        {
            this.molecules = new List<Molecule>();
        }
        public Medicament(string nom, string dosage)
        {
            this.nom = nom;
            this.dosage = dosage;
            this.molecules = new List<Molecule>();
        }

        // MÉTHODES
        public string Presentation()
        {
            return nom + " " + dosage;
        }
    }
}
namespace GSB.Ordonnances.Models
{
    public class Allergie
    {
        // ATTRIBUTS
        private string libelle;

        // ACCESSEURS / MUTATEURS
        public string getLibelle() { return this.libelle; }
        public void setLibelle(string newLibelle) { this.libelle = newLibelle; }

        // PROPRIÉTÉS
        public int Id { get; set; }
        public string Libelle
        {
            get { return libelle; }
            set { libelle = value; }
        }

        // CONSTRUCTEURS
        public Allergie() { }
        public Allergie(string libelle)
        {
            this.libelle = libelle;
        }
    }
}
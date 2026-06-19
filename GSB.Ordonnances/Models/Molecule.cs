namespace GSB.Ordonnances.Models
{
    public class Molecule
    {
        private string nom;

        public int Id { get; set; }
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public string getNom() { return this.nom; }
        public void setNom(string newNom) { this.nom = newNom; }

        public Molecule() { }
        public Molecule(string nom)
        {
            this.nom = nom;
        }
    }
}

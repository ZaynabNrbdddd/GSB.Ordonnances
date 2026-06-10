namespace GSB.Ordonnances.Models
{
    public class LignePrescription
    {
        // ATTRIBUTS
        private Medicament medicament;
        private string posologie;
        private int dureeJours;

        // ACCESSEURS / MUTATEURS
        public Medicament getMedicament() { return this.medicament; }
        public string getPosologie() { return this.posologie; }
        public int getDureeJours() { return this.dureeJours; }
        public void setMedicament(Medicament newMedicament) { this.medicament = newMedicament; }
        public void setPosologie(string newPosologie) { this.posologie = newPosologie; }
        public void setDureeJours(int newDureeJours) { this.dureeJours = newDureeJours; }

        // PROPRIÉTÉS (nécessaires pour le DataGridView)
        public Medicament Medicament
        {
            get { return medicament; }
            set { medicament = value; }
        }
        public string Posologie
        {
            get { return posologie; }
            set { posologie = value; }
        }
        public int DureeJours
        {
            get { return dureeJours; }
            set { dureeJours = value; }
        }

        // CONSTRUCTEURS
        public LignePrescription() { }
        public LignePrescription(Medicament medicament, string posologie, int dureeJours)
        {
            this.medicament = medicament;
            this.posologie = posologie;
            this.dureeJours = dureeJours;
        }
    }
}
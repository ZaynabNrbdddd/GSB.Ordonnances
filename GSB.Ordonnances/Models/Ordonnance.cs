using System;
using System.Collections.Generic;

namespace GSB.Ordonnances.Models
{
    public class Ordonnance
    {
        // ATTRIBUTS
        private Medecin prescripteur;
        private Patient patient;
        private List<LignePrescription> lignes;
        private DateTime dateEmission;

        // ACCESSEURS / MUTATEURS
        public Medecin getPrescripteur() { return this.prescripteur; }
        public Patient getPatient() { return this.patient; }
        public List<LignePrescription> getLignes() { return this.lignes; }
        public DateTime getDateEmission() { return this.dateEmission; }
        public void setPrescripteur(Medecin newPrescripteur) { this.prescripteur = newPrescripteur; }
        public void setPatient(Patient newPatient) { this.patient = newPatient; }
        public void setDateEmission(DateTime newDateEmission) { this.dateEmission = newDateEmission; }

        // PROPRIÉTÉS
        public int Id { get; set; }
        public Medecin Prescripteur
        {
            get { return prescripteur; }
            set { prescripteur = value; }
        }
        public Patient Patient
        {
            get { return patient; }
            set { patient = value; }
        }
        public DateTime DateEmission
        {
            get { return dateEmission; }
            set { dateEmission = value; }
        }
        public List<LignePrescription> Lignes
        {
            get { return lignes; }
        }

        // CONSTRUCTEURS
        public Ordonnance()
        {
            this.lignes = new List<LignePrescription>();
            this.dateEmission = DateTime.Now;
        }
        public Ordonnance(Medecin prescripteur, Patient patient)
        {
            this.prescripteur = prescripteur;
            this.patient = patient;
            this.lignes = new List<LignePrescription>();
            this.dateEmission = DateTime.Now;
        }

        // MÉTHODES
        public void AjouterLigne(LignePrescription ligne)
        {
            this.lignes.Add(ligne);
        }
    }
}
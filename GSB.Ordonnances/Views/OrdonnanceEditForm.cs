using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Views
{
    public partial class OrdonnanceEditForm : Form
    {
        private readonly OrdonnanceController _ordonnanceController;
        private readonly PatientController _patientController;
        private readonly MedecinController _medecinController;
        private readonly MedicamentController _medicamentController;
        private BindingList<LignePrescription> _lignes;

        public OrdonnanceEditForm()
        {
            InitializeComponent();
            _ordonnanceController = new OrdonnanceController();
            _patientController = new PatientController();
            _medecinController = new MedecinController();
            _medicamentController = new MedicamentController();
        }

        private void OrdonnanceEditForm_Load(object sender, EventArgs e)
        {
            ChargerMedecins();
            ChargerPatients();
            PreparerGrille();
        }

        private void ChargerMedecins()
        {
            List<Medecin> medecins = _medecinController.ObtenirTousLesMedecins();
            cmbMedecin.DisplayMember = "NomComplet";
            cmbMedecin.ValueMember = "Id";
            cmbMedecin.DataSource = medecins;
            cmbMedecin.SelectedIndex = -1;
        }

        private void ChargerPatients()
        {
            List<Patient> patients = _patientController.ObtenirTousLesPatients();
            cmbPatient.DisplayMember = "NomComplet";
            cmbPatient.ValueMember = "Id";
            cmbPatient.DataSource = patients;
            cmbPatient.SelectedIndex = -1;
        }

        private void PreparerGrille()
        {
            List<Medicament> medicaments = _medicamentController.ObtenirTousLesMedicaments();

            _lignes = new BindingList<LignePrescription>();
            dgvLignes.AutoGenerateColumns = false;
            dgvLignes.Columns.Clear();

            DataGridViewComboBoxColumn colMed = new DataGridViewComboBoxColumn();
            colMed.Name = "Medicament";
            colMed.HeaderText = "Médicament";
            colMed.DataSource = medicaments;
            colMed.DisplayMember = "Nom";
            colMed.ValueMember = "Id";
            colMed.Width = 200;
            dgvLignes.Columns.Add(colMed);

            DataGridViewTextBoxColumn colPos = new DataGridViewTextBoxColumn();
            colPos.Name = "Posologie";
            colPos.HeaderText = "Posologie";
            colPos.Width = 200;
            dgvLignes.Columns.Add(colPos);

            DataGridViewTextBoxColumn colDur = new DataGridViewTextBoxColumn();
            colDur.Name = "DureeJours";
            colDur.HeaderText = "Durée (jours)";
            colDur.Width = 100;
            dgvLignes.Columns.Add(colDur);

            dgvLignes.AllowUserToAddRows = false;
            dgvLignes.DataSource = _lignes;
        }

        private void btnAjouterLigne_Click(object sender, EventArgs e)
        {
            _lignes.Add(new LignePrescription());
        }

        private void btnSupprimerLigne_Click(object sender, EventArgs e)
        {
            if (dgvLignes.CurrentRow == null) return;
            _lignes.RemoveAt(dgvLignes.CurrentRow.Index);
        }

        private void btnVoirMolecules_Click(object sender, EventArgs e)
        {
            if (dgvLignes.CurrentRow == null || dgvLignes.CurrentRow.Cells["Medicament"].Value == null)
            {
                MessageBox.Show("Veuillez sélectionner un médicament dans la grille.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idMed = (int)dgvLignes.CurrentRow.Cells["Medicament"].Value;
            Medicament med = _medicamentController.ObtenirTousLesMedicaments()
                .Find(m => m.Id == idMed);

            if (med != null)
            {
                MedicamentDetailForm detailForm = new MedicamentDetailForm(med);
                detailForm.ShowDialog();
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (cmbMedecin.SelectedIndex < 0)
            {
                MessageBox.Show("Veuillez sélectionner un médecin.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPatient.SelectedIndex < 0)
            {
                MessageBox.Show("Veuillez sélectionner un patient.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvLignes.Rows.Count == 0)
            {
                MessageBox.Show("Veuillez ajouter au moins une ligne de prescription.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<LignePrescription> lignes = new List<LignePrescription>();
            foreach (DataGridViewRow row in dgvLignes.Rows)
            {
                if (row.Cells["Medicament"].Value == null) continue;

                int idMed = (int)row.Cells["Medicament"].Value;
                Medicament med = _medicamentController.ObtenirTousLesMedicaments()
                    .Find(m => m.Id == idMed);

                LignePrescription ligne = new LignePrescription();
                ligne.setMedicament(med);
                ligne.setPosologie(row.Cells["Posologie"].Value?.ToString() ?? "");
                int duree = 0;
                int.TryParse(row.Cells["DureeJours"].Value?.ToString(), out duree);
                ligne.setDureeJours(duree);
                lignes.Add(ligne);
            }

            if (lignes.Count == 0)
            {
                MessageBox.Show("Veuillez remplir au moins une ligne de prescription.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idMedecin = (int)cmbMedecin.SelectedValue;
                int idPatient = (int)cmbPatient.SelectedValue;

                _ordonnanceController.EnregistrerOrdonnance(idMedecin, idPatient, lignes);

                MessageBox.Show("Ordonnance enregistrée avec succès.",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Erreur base de données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
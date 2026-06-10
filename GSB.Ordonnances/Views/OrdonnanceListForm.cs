using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Views
{
    public partial class OrdonnanceListForm : Form
    {
        private readonly int _idPatient;
        private readonly PatientController _patientController;
        private readonly OrdonnanceController _ordonnanceController;

        public OrdonnanceListForm(int idPatient)
        {
            InitializeComponent();
            _idPatient = idPatient;
            _patientController = new PatientController();
            _ordonnanceController = new OrdonnanceController();
        }

        private void OrdonnanceListForm_Load(object sender, EventArgs e)
        {
            ChargerOrdonnances();
        }

        private void ChargerOrdonnances()
        {
            try
            {
                List<OrdonnanceResume> historique = _patientController.ObtenirHistorique(_idPatient);
                dgvOrdonnances.DataSource = historique;
                PersonnaliserColonnesOrdonnances();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Erreur base de données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PersonnaliserColonnesOrdonnances()
        {
            if (dgvOrdonnances.Columns.Count == 0) return;

            dgvOrdonnances.Columns["Id"].Visible = false;
            dgvOrdonnances.Columns["DateEmission"].HeaderText = "Date";
            dgvOrdonnances.Columns["DateEmission"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvOrdonnances.Columns["MedecinNom"].HeaderText = "Médecin";
            dgvOrdonnances.Columns["MedecinSpecialite"].HeaderText = "Spécialité";
            dgvOrdonnances.ReadOnly = true;
            dgvOrdonnances.AllowUserToAddRows = false;
            dgvOrdonnances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void dgvOrdonnances_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvOrdonnances.CurrentRow == null) return;

            OrdonnanceResume resume = (OrdonnanceResume)dgvOrdonnances.CurrentRow.DataBoundItem;
            if (resume == null) return;

            try
            {
                List<LignePrescription> lignes = _ordonnanceController.ObtenirLignes(resume.Id);

                dgvLignes.DataSource = null;
                dgvLignes.Columns.Clear();
                dgvLignes.DataSource = lignes;

                DataGridViewTextBoxColumn colNom = new DataGridViewTextBoxColumn();
                colNom.Name = "NomMedicament";
                colNom.HeaderText = "Médicament";
                colNom.Width = 200;
                dgvLignes.Columns.Add(colNom);

                foreach (DataGridViewRow row in dgvLignes.Rows)
                {
                    LignePrescription ligne = (LignePrescription)row.DataBoundItem;
                    if (ligne != null)
                        row.Cells["NomMedicament"].Value = ligne.Medicament.getNom() + " " + ligne.Medicament.getDosage();
                }

                PersonnaliserColonnesLignes();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Erreur base de données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PersonnaliserColonnesLignes()
        {
            if (dgvLignes.Columns.Count == 0) return;

            dgvLignes.Columns["Medicament"].Visible = false;
            dgvLignes.Columns["Posologie"].HeaderText = "Posologie";
            dgvLignes.Columns["DureeJours"].HeaderText = "Durée (jours)";
            dgvLignes.ReadOnly = true;
            dgvLignes.AllowUserToAddRows = false;
            dgvLignes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
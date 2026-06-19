using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Views
{
    public partial class PatientListForm : Form
    {
        private readonly PatientController _patientController;
        private readonly AllergieController _allergieController;

        public PatientListForm()
        {
            InitializeComponent();
            _patientController = new PatientController();
            _allergieController = new AllergieController();
        }

        private void PatientListForm_Load(object sender, EventArgs e)
        {
            ChargerAllergies();
            RafraichirListe();
        }

        private void ChargerAllergies()
        {
            List<string> libelles = _allergieController.ObtenirLibelles();
            cmbAllergie.Items.Clear();
            cmbAllergie.Items.Add("— Toutes —");
            foreach (string lib in libelles)
                cmbAllergie.Items.Add(lib);
            cmbAllergie.SelectedIndex = 0;
        }

        private void RafraichirListe()
        {
            try
            {
                string motCle = txtRecherche.Text.Trim();
                string allergie = cmbAllergie.SelectedIndex > 0
                    ? cmbAllergie.SelectedItem.ToString()
                    : null;

                List<Patient> patients = _patientController.RechercherParNomEtAllergie(motCle, allergie);
                dgvPatients.DataSource = patients;
                PersonnaliserColonnes();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Erreur base de données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PersonnaliserColonnes()
        {
            if (dgvPatients.Columns.Count == 0) return;

            dgvPatients.Columns["Id"].HeaderText = "N°";
            dgvPatients.Columns["Id"].Width = 50;
            dgvPatients.Columns["Nom"].HeaderText = "Nom";
            dgvPatients.Columns["Prenom"].HeaderText = "Prénom";
            dgvPatients.Columns["DateNaissance"].HeaderText = "Date de naissance";
            dgvPatients.Columns["DateNaissance"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvPatients.Columns["NumeroSecu"].HeaderText = "N° Sécu";

            if (dgvPatients.Columns.Contains("Allergies"))
                dgvPatients.Columns["Allergies"].Visible = false;

            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPatients.ReadOnly = true;
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (dgvPatients.Columns.Contains("NomComplet"))
                dgvPatients.Columns["NomComplet"].Visible = false;
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            RafraichirListe();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            cmbAllergie.SelectedIndex = 0;
            RafraichirListe();
        }

        private void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Patient p = (Patient)dgvPatients.Rows[e.RowIndex].DataBoundItem;
            PatientDetailForm fiche = new PatientDetailForm(p.Id);
            fiche.ShowDialog(this);
        }

        private void btnNouveauPatient_Click(object sender, EventArgs e)
        {
            PatientEditForm form = new PatientEditForm();
            if (form.ShowDialog(this) == DialogResult.OK)
                RafraichirListe();
        }

       

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null) return;

            Patient p = (Patient)dgvPatients.CurrentRow.DataBoundItem;

            DialogResult confirm = MessageBox.Show(
                "Voulez-vous vraiment supprimer le patient " + p.Nom + " " + p.Prenom + " ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _patientController.SupprimerPatient(p.Id);
                RafraichirListe();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1451)
                {
                    MessageBox.Show(
                        "Impossible de supprimer ce patient car il a des ordonnances enregistrées. " +
                        "Veuillez d'abord supprimer ses ordonnances.",
                        "Suppression impossible",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(
                        "Erreur lors de la suppression :\n" + ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNouvelleOrdonnance_Click(object sender, EventArgs e)
        {
            OrdonnanceEditForm form = new OrdonnanceEditForm();
            if (form.ShowDialog(this) == DialogResult.OK)
                RafraichirListe();
        }
        private void btnTableauBord_Click(object sender, EventArgs e)
        {
            TableauBordForm form = new TableauBordForm();
            form.ShowDialog(this);
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null) return;

            Patient p = (Patient)dgvPatients.CurrentRow.DataBoundItem;
            PatientEditForm form = new PatientEditForm(p);
            if (form.ShowDialog(this) == DialogResult.OK)
                RafraichirListe();
        }
    }
}

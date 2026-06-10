using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Views
{
    public partial class PatientDetailForm : Form
    {
        private readonly int _idPatient;
        private readonly PatientController _patientController;

        public PatientDetailForm(int idPatient)
        {
            InitializeComponent();
            _idPatient = idPatient;
            _patientController = new PatientController();
        }

        private void PatientDetailForm_Load(object sender, EventArgs e)
        {
            try
            {
                ChargerPatient();
                ChargerHistorique();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Erreur base de données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerPatient()
        {
            Patient p = _patientController.ObtenirParId(_idPatient);

            if (p == null)
            {
                MessageBox.Show("Patient introuvable.", "Erreur");
                this.Close();
                return;
            }

            this.Text = "Fiche : " + p.Prenom + " " + p.Nom.ToUpper();
            lblNomValeur.Text = p.Nom;
            lblPrenomValeur.Text = p.Prenom;
            lblDateNaissanceValeur.Text = p.DateNaissance.ToString("dd/MM/yyyy");
            lblAgeValeur.Text = p.CalculerAge() + " ans";
            lblNumeroSecuValeur.Text = p.NumeroSecu;
            lstAllergies.DataSource = p.Allergies;
        }

        private void ChargerHistorique()
        {
            var historique = _patientController.ObtenirHistorique(_idPatient);
            dgvHistorique.DataSource = historique;
            PersonnaliserColonnesHistorique();
        }

        private void PersonnaliserColonnesHistorique()
        {
            if (dgvHistorique.Columns.Count == 0) return;

            dgvHistorique.Columns["Id"].Visible = false;
            dgvHistorique.Columns["DateEmission"].HeaderText = "Date";
            dgvHistorique.Columns["DateEmission"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvHistorique.Columns["MedecinNom"].HeaderText = "Médecin";
            dgvHistorique.Columns["MedecinSpecialite"].HeaderText = "Spécialité";
            dgvHistorique.ReadOnly = true;
            dgvHistorique.AllowUserToAddRows = false;
            dgvHistorique.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dgvHistorique_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            OrdonnanceResume resume = (OrdonnanceResume)dgvHistorique.Rows[e.RowIndex].DataBoundItem;
            OrdonnanceListForm form = new OrdonnanceListForm(_idPatient);
            form.ShowDialog(this);
        }
    }
}
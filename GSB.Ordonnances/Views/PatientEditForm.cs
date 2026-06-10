using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Views
{
    public partial class PatientEditForm : Form
    {
        private readonly PatientController _patientController;
        private readonly Patient _patient;
        private readonly bool _estModification;

        // Constructeur mode création
        public PatientEditForm()
        {
            InitializeComponent();
            _patientController = new PatientController();
            _estModification = false;
        }

        // Constructeur mode modification
        public PatientEditForm(Patient patient) : this()
        {
            _patient = patient;
            _estModification = true;
        }

        private void PatientEditForm_Load(object sender, EventArgs e)
        {
            if (_estModification)
            {
                this.Text = "Modifier un patient";
                txtNom.Text = _patient.Nom;
                txtPrenom.Text = _patient.Prenom;
                txtDateNaissance.Text = _patient.DateNaissance.ToString("dd/MM/yyyy");
                txtNumeroSecu.Text = _patient.NumeroSecu;
            }
            else
            {
                this.Text = "Nouveau patient";
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // Validations
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show(
                    "Le nom ne peut pas être vide.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNumeroSecu.Text.Trim().Length != 13)
            {
                MessageBox.Show(
                    "Le numéro de sécurité sociale doit contenir exactement 13 caractères.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_estModification)
                {
                    _patientController.ModifierPatient(
                        _patient.Id,
                        txtNom.Text.Trim(),
                        txtPrenom.Text.Trim(),
                        DateTime.ParseExact(txtDateNaissance.Text.Trim(), "dd/MM/yyyy", null).ToString("yyyy-MM-dd"),
                        txtNumeroSecu.Text.Trim()
                    );
                    MessageBox.Show("Patient modifié avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _patientController.AjouterPatient(
                        txtNom.Text.Trim(),
                        txtPrenom.Text.Trim(),
                        DateTime.ParseExact(txtDateNaissance.Text.Trim(), "dd/MM/yyyy", null).ToString("yyyy-MM-dd"),
                        txtNumeroSecu.Text.Trim()
                    );
                    MessageBox.Show("Patient créé avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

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
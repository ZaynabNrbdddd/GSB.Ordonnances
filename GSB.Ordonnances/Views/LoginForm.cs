using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Views
{
    public partial class LoginForm : Form
    {
        private readonly MedecinController _medecinController;
        public Medecin MedecinConnecte { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            _medecinController = new MedecinController();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRPPS.Text))
            {
                MessageBox.Show("Veuillez saisir votre numéro RPPS.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotDePasse.Text))
            {
                MessageBox.Show("Veuillez saisir votre mot de passe.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Medecin medecin = _medecinController.Authentifier(
                    txtRPPS.Text.Trim(),
                    txtMotDePasse.Text
                );

                if (medecin == null)
                {
                    MessageBox.Show(
                        "Numéro RPPS ou mot de passe incorrect.",
                        "Connexion refusée",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MedecinConnecte = medecin;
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
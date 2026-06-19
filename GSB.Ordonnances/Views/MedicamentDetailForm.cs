using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GSB.Ordonnances.Controllers;
using GSB.Ordonnances.Models;

namespace GSB.Ordonnances.Views
{
    public partial class MedicamentDetailForm : Form
    {
        private readonly MedicamentController _medicamentController;
        private readonly Medicament _medicament;

        public MedicamentDetailForm(Medicament medicament)
        {
            _medicament = medicament;
            _medicamentController = new MedicamentController();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Détail du médicament";
            this.Size = new System.Drawing.Size(450, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblNom = new Label();
            lblNom.Text = "Nom : " + _medicament.Nom;
            lblNom.Location = new System.Drawing.Point(20, 20);
            lblNom.AutoSize = true;
            lblNom.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblNom);

            Label lblDosage = new Label();
            lblDosage.Text = "Dosage : " + _medicament.Dosage;
            lblDosage.Location = new System.Drawing.Point(20, 50);
            lblDosage.AutoSize = true;
            this.Controls.Add(lblDosage);

            Label lblMolecules = new Label();
            lblMolecules.Text = "Molécules actives :";
            lblMolecules.Location = new System.Drawing.Point(20, 90);
            lblMolecules.AutoSize = true;
            lblMolecules.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.Controls.Add(lblMolecules);

            ListBox lstMolecules = new ListBox();
            lstMolecules.Location = new System.Drawing.Point(20, 120);
            lstMolecules.Size = new System.Drawing.Size(390, 180);
            this.Controls.Add(lstMolecules);

            List<Molecule> molecules = _medicamentController.ObtenirMoleculesParMedicament(_medicament.Id);
            if (molecules.Count == 0)
            {
                lstMolecules.Items.Add("Aucune molécule renseignée");
            }
            else
            {
                foreach (Molecule mol in molecules)
                {
                    lstMolecules.Items.Add(mol.Nom);
                }
            }

            Button btnFermer = new Button();
            btnFermer.Text = "Fermer";
            btnFermer.Location = new System.Drawing.Point(330, 320);
            btnFermer.Click += (s, e) => this.Close();
            this.Controls.Add(btnFermer);
        }
    }
}

using System;
using System.Windows.Forms;
using GSB.Ordonnances.Controllers;

namespace GSB.Ordonnances.Views
{
    public partial class TableauBordForm : Form
    {
        private readonly OrdonnanceController _ordonnanceController;
        private DateTimePicker dtpDebut;
        private DateTimePicker dtpFin;
        private DataGridView dgvStats;
        private Button btnRechercher;

        public TableauBordForm()
        {
            _ordonnanceController = new OrdonnanceController();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Tableau de bord des prescriptions";
            this.Size = new System.Drawing.Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblDebut = new Label();
            lblDebut.Text = "Date début :";
            lblDebut.Location = new System.Drawing.Point(20, 20);
            lblDebut.AutoSize = true;
            this.Controls.Add(lblDebut);

            dtpDebut = new DateTimePicker();
            dtpDebut.Location = new System.Drawing.Point(120, 17);
            dtpDebut.Size = new System.Drawing.Size(180, 25);
            dtpDebut.Format = DateTimePickerFormat.Short;
            dtpDebut.Value = DateTime.Now.AddMonths(-1);
            this.Controls.Add(dtpDebut);

            Label lblFin = new Label();
            lblFin.Text = "Date fin :";
            lblFin.Location = new System.Drawing.Point(320, 20);
            lblFin.AutoSize = true;
            this.Controls.Add(lblFin);

            dtpFin = new DateTimePicker();
            dtpFin.Location = new System.Drawing.Point(390, 17);
            dtpFin.Size = new System.Drawing.Size(180, 25);
            dtpFin.Format = DateTimePickerFormat.Short;
            dtpFin.Value = DateTime.Now;
            this.Controls.Add(dtpFin);

            btnRechercher = new Button();
            btnRechercher.Text = "Rechercher";
            btnRechercher.Location = new System.Drawing.Point(20, 55);
            btnRechercher.Size = new System.Drawing.Size(120, 30);
            btnRechercher.Click += btnRechercher_Click;
            this.Controls.Add(btnRechercher);

            dgvStats = new DataGridView();
            dgvStats.Location = new System.Drawing.Point(20, 100);
            dgvStats.Size = new System.Drawing.Size(545, 340);
            dgvStats.ReadOnly = true;
            dgvStats.AllowUserToAddRows = false;
            dgvStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dgvStats);
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            if (dtpDebut.Value > dtpFin.Value)
            {
                MessageBox.Show("La date de début doit être antérieure à la date de fin.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dgvStats.DataSource = _ordonnanceController.ObtenirStatsPrescriptions(
                    dtpDebut.Value.Date, dtpFin.Value.Date.AddDays(1).AddTicks(-1));
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                MessageBox.Show("Erreur base de données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

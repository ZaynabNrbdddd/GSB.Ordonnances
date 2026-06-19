namespace GSB.Ordonnances.Views
{
    partial class PatientListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.lblAllergie = new System.Windows.Forms.Label();
            this.cmbAllergie = new System.Windows.Forms.ComboBox();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.btnNouveauPatient = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnNouvelleOrdonnance = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnTableauBord = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Location = new System.Drawing.Point(69, 49);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(83, 16);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Rechercher :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(158, 46);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(103, 22);
            this.txtRecherche.TabIndex = 1;
            // 
            // lblAllergie
            // 
            this.lblAllergie.AutoSize = true;
            this.lblAllergie.Location = new System.Drawing.Point(303, 49);
            this.lblAllergie.Name = "lblAllergie";
            this.lblAllergie.Size = new System.Drawing.Size(59, 16);
            this.lblAllergie.TabIndex = 2;
            this.lblAllergie.Text = "Allergie :";
            // 
            // cmbAllergie
            // 
            this.cmbAllergie.FormattingEnabled = true;
            this.cmbAllergie.Location = new System.Drawing.Point(377, 46);
            this.cmbAllergie.Name = "cmbAllergie";
            this.cmbAllergie.Size = new System.Drawing.Size(100, 24);
            this.cmbAllergie.TabIndex = 3;
            // 
            // btnRechercher
            // 
            this.btnRechercher.Location = new System.Drawing.Point(554, 45);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(99, 27);
            this.btnRechercher.TabIndex = 4;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = true;
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(663, 45);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(94, 27);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Réinitialiser";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // dgvPatients
            // 
            this.dgvPatients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatients.Location = new System.Drawing.Point(21, 116);
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.RowHeadersWidth = 51;
            this.dgvPatients.RowTemplate.Height = 24;
            this.dgvPatients.Size = new System.Drawing.Size(838, 279);
            this.dgvPatients.TabIndex = 6;
            this.dgvPatients.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatients_CellDoubleClick);
            // 
            // btnNouveauPatient
            // 
            this.btnNouveauPatient.Location = new System.Drawing.Point(22, 444);
            this.btnNouveauPatient.Name = "btnNouveauPatient";
            this.btnNouveauPatient.Size = new System.Drawing.Size(162, 27);
            this.btnNouveauPatient.TabIndex = 7;
            this.btnNouveauPatient.Text = "Nouveau Patient";
            this.btnNouveauPatient.UseVisualStyleBackColor = true;
            this.btnNouveauPatient.Click += new System.EventHandler(this.btnNouveauPatient_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new System.Drawing.Point(337, 444);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(116, 27);
            this.btnSupprimer.TabIndex = 9;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnNouvelleOrdonnance
            // 
            this.btnNouvelleOrdonnance.Location = new System.Drawing.Point(473, 444);
            this.btnNouvelleOrdonnance.Name = "btnNouvelleOrdonnance";
            this.btnNouvelleOrdonnance.Size = new System.Drawing.Size(195, 27);
            this.btnNouvelleOrdonnance.TabIndex = 10;
            this.btnNouvelleOrdonnance.Text = "Nouvelle Ordonnance";
            this.btnNouvelleOrdonnance.UseVisualStyleBackColor = true;
            this.btnNouvelleOrdonnance.Click += new System.EventHandler(this.btnNouvelleOrdonnance_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Location = new System.Drawing.Point(202, 444);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(118, 27);
            this.btnModifier.TabIndex = 11;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnTableauBord
            // 
            this.btnTableauBord.Location = new System.Drawing.Point(685, 444);
            this.btnTableauBord.Name = "btnTableauBord";
            this.btnTableauBord.Size = new System.Drawing.Size(142, 27);
            this.btnTableauBord.TabIndex = 12;
            this.btnTableauBord.Text = "Tableau de bord";
            this.btnTableauBord.UseVisualStyleBackColor = true;
            this.btnTableauBord.Click += new System.EventHandler(this.btnTableauBord_Click);
            // 
            // PatientListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.btnTableauBord);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnNouvelleOrdonnance);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnNouveauPatient);
            this.Controls.Add(this.dgvPatients);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnRechercher);
            this.Controls.Add(this.cmbAllergie);
            this.Controls.Add(this.lblAllergie);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.lblRecherche);
            this.Name = "PatientListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Liste des patients";
            this.Load += new System.EventHandler(this.PatientListForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Label lblAllergie;
        private System.Windows.Forms.ComboBox cmbAllergie;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.Button btnNouveauPatient;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnNouvelleOrdonnance;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnTableauBord;
    }
}
namespace GSB.Ordonnances.Views
{
    partial class OrdonnanceEditForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbMedecin = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.dgvLignes = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAjouterLigne = new System.Windows.Forms.Button();
            this.btnSupprimerLigne = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnVoirMolecules = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Médecin :";
            // 
            // cmbMedecin
            // 
            this.cmbMedecin.FormattingEnabled = true;
            this.cmbMedecin.Location = new System.Drawing.Point(101, 37);
            this.cmbMedecin.Name = "cmbMedecin";
            this.cmbMedecin.Size = new System.Drawing.Size(105, 24);
            this.cmbMedecin.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Patient :";
            // 
            // cmbPatient
            // 
            this.cmbPatient.FormattingEnabled = true;
            this.cmbPatient.Location = new System.Drawing.Point(101, 75);
            this.cmbPatient.Name = "cmbPatient";
            this.cmbPatient.Size = new System.Drawing.Size(105, 24);
            this.cmbPatient.TabIndex = 3;
            // 
            // dgvLignes
            // 
            this.dgvLignes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLignes.Location = new System.Drawing.Point(33, 163);
            this.dgvLignes.Name = "dgvLignes";
            this.dgvLignes.RowHeadersWidth = 51;
            this.dgvLignes.RowTemplate.Height = 24;
            this.dgvLignes.Size = new System.Drawing.Size(598, 217);
            this.dgvLignes.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(146, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Lignes de Prescription :";
            // 
            // btnAjouterLigne
            // 
            this.btnAjouterLigne.Location = new System.Drawing.Point(63, 402);
            this.btnAjouterLigne.Name = "btnAjouterLigne";
            this.btnAjouterLigne.Size = new System.Drawing.Size(83, 29);
            this.btnAjouterLigne.TabIndex = 6;
            this.btnAjouterLigne.Text = "Ajouter";
            this.btnAjouterLigne.UseVisualStyleBackColor = true;
            this.btnAjouterLigne.Click += new System.EventHandler(this.btnAjouterLigne_Click);
            // 
            // btnSupprimerLigne
            // 
            this.btnSupprimerLigne.Location = new System.Drawing.Point(163, 402);
            this.btnSupprimerLigne.Name = "btnSupprimerLigne";
            this.btnSupprimerLigne.Size = new System.Drawing.Size(83, 29);
            this.btnSupprimerLigne.TabIndex = 7;
            this.btnSupprimerLigne.Text = "Supprimer";
            this.btnSupprimerLigne.UseVisualStyleBackColor = true;
            this.btnSupprimerLigne.Click += new System.EventHandler(this.btnSupprimerLigne_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(501, 402);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(83, 29);
            this.btnAnnuler.TabIndex = 9;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(401, 402);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(83, 29);
            this.btnEnregistrer.TabIndex = 8;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            //
            // btnVoirMolecules
            //
            this.btnVoirMolecules.Location = new System.Drawing.Point(263, 402);
            this.btnVoirMolecules.Name = "btnVoirMolecules";
            this.btnVoirMolecules.Size = new System.Drawing.Size(120, 29);
            this.btnVoirMolecules.TabIndex = 10;
            this.btnVoirMolecules.Text = "Voir molécules";
            this.btnVoirMolecules.UseVisualStyleBackColor = true;
            this.btnVoirMolecules.Click += new System.EventHandler(this.btnVoirMolecules_Click);
            //
            // OrdonnanceEditForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(682, 453);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.btnVoirMolecules);
            this.Controls.Add(this.btnSupprimerLigne);
            this.Controls.Add(this.btnAjouterLigne);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvLignes);
            this.Controls.Add(this.cmbPatient);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbMedecin);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrdonnanceEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nouvelle Ordonnance";
            this.Load += new System.EventHandler(this.OrdonnanceEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbMedecin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.DataGridView dgvLignes;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAjouterLigne;
        private System.Windows.Forms.Button btnSupprimerLigne;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnVoirMolecules;
    }
}
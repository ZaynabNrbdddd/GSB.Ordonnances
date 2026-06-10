namespace GSB.Ordonnances.Views
{
    partial class PatientDetailForm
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
            this.lblNomValeur = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPrenomValeur = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDateNaissanceValeur = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblAgeValeur = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNumeroSecuValeur = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lstAllergies = new System.Windows.Forms.ListBox();
            this.dgvHistorique = new System.Windows.Forms.DataGridView();
            this.btnFermer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorique)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNomValeur
            // 
            this.lblNomValeur.AutoSize = true;
            this.lblNomValeur.Location = new System.Drawing.Point(77, 24);
            this.lblNomValeur.Name = "lblNomValeur";
            this.lblNomValeur.Size = new System.Drawing.Size(0, 16);
            this.lblNomValeur.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nom :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Prénom :";
            // 
            // lblPrenomValeur
            // 
            this.lblPrenomValeur.AutoSize = true;
            this.lblPrenomValeur.Location = new System.Drawing.Point(94, 62);
            this.lblPrenomValeur.Name = "lblPrenomValeur";
            this.lblPrenomValeur.Size = new System.Drawing.Size(0, 16);
            this.lblPrenomValeur.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Date de naissance :";
            // 
            // lblDateNaissanceValeur
            // 
            this.lblDateNaissanceValeur.AutoSize = true;
            this.lblDateNaissanceValeur.Location = new System.Drawing.Point(166, 98);
            this.lblDateNaissanceValeur.Name = "lblDateNaissanceValeur";
            this.lblDateNaissanceValeur.Size = new System.Drawing.Size(0, 16);
            this.lblDateNaissanceValeur.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Age :";
            // 
            // lblAgeValeur
            // 
            this.lblAgeValeur.AutoSize = true;
            this.lblAgeValeur.Location = new System.Drawing.Point(73, 135);
            this.lblAgeValeur.Name = "lblAgeValeur";
            this.lblAgeValeur.Size = new System.Drawing.Size(0, 16);
            this.lblAgeValeur.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 171);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "N° Sécu :";
            // 
            // lblNumeroSecuValeur
            // 
            this.lblNumeroSecuValeur.AutoSize = true;
            this.lblNumeroSecuValeur.Location = new System.Drawing.Point(96, 171);
            this.lblNumeroSecuValeur.Name = "lblNumeroSecuValeur";
            this.lblNumeroSecuValeur.Size = new System.Drawing.Size(0, 16);
            this.lblNumeroSecuValeur.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 206);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "Allergies :";
            // 
            // lstAllergies
            // 
            this.lstAllergies.FormattingEnabled = true;
            this.lstAllergies.ItemHeight = 16;
            this.lstAllergies.Location = new System.Drawing.Point(98, 203);
            this.lstAllergies.Name = "lstAllergies";
            this.lstAllergies.Size = new System.Drawing.Size(79, 20);
            this.lstAllergies.TabIndex = 12;
            // 
            // dgvHistorique
            // 
            this.dgvHistorique.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHistorique.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorique.Location = new System.Drawing.Point(26, 244);
            this.dgvHistorique.Name = "dgvHistorique";
            this.dgvHistorique.RowHeadersWidth = 51;
            this.dgvHistorique.RowTemplate.Height = 24;
            this.dgvHistorique.Size = new System.Drawing.Size(533, 165);
            this.dgvHistorique.TabIndex = 13;
            this.dgvHistorique.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHistorique_CellDoubleClick);
            // 
            // btnFermer
            // 
            this.btnFermer.Location = new System.Drawing.Point(457, 420);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(101, 24);
            this.btnFermer.TabIndex = 14;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // PatientDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(582, 453);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.dgvHistorique);
            this.Controls.Add(this.lstAllergies);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblNumeroSecuValeur);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblAgeValeur);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblDateNaissanceValeur);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblPrenomValeur);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblNomValeur);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "PatientDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fiche patient";
            this.Load += new System.EventHandler(this.PatientDetailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorique)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNomValeur;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPrenomValeur;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDateNaissanceValeur;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblAgeValeur;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblNumeroSecuValeur;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListBox lstAllergies;
        private System.Windows.Forms.DataGridView dgvHistorique;
        private System.Windows.Forms.Button btnFermer;
    }
}
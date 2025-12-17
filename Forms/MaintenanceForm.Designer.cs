namespace MaintenanceApp.Forms
{
    partial class MaintenanceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvMaintenances;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbEquipement;
        private System.Windows.Forms.ComboBox cmbTechnicien;
        private System.Windows.Forms.ComboBox cmbTypeMaintenance;
        private System.Windows.Forms.ComboBox cmbStatut;
        private System.Windows.Forms.DateTimePicker dtpDateMaintenance;
        private System.Windows.Forms.DateTimePicker dtpDateFin;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtCout;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblEquipement;
        private System.Windows.Forms.Label lblTechnicien;
        private System.Windows.Forms.Label lblTypeMaintenance;
        private System.Windows.Forms.Label lblDateMaintenance;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblCout;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.Label lblDateFin;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.Button btnGenererPDF;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvMaintenances = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.dtpDateFin = new System.Windows.Forms.DateTimePicker();
            this.lblDateFin = new System.Windows.Forms.Label();
            this.cmbStatut = new System.Windows.Forms.ComboBox();
            this.lblStatut = new System.Windows.Forms.Label();
            this.txtCout = new System.Windows.Forms.TextBox();
            this.lblCout = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dtpDateMaintenance = new System.Windows.Forms.DateTimePicker();
            this.lblDateMaintenance = new System.Windows.Forms.Label();
            this.cmbTypeMaintenance = new System.Windows.Forms.ComboBox();
            this.lblTypeMaintenance = new System.Windows.Forms.Label();
            this.cmbTechnicien = new System.Windows.Forms.ComboBox();
            this.lblTechnicien = new System.Windows.Forms.Label();
            this.cmbEquipement = new System.Windows.Forms.ComboBox();
            this.lblEquipement = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnFermer = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnGenererPDF = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenances)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMaintenances
            // 
            this.dgvMaintenances.AllowUserToAddRows = false;
            this.dgvMaintenances.AllowUserToDeleteRows = false;
            this.dgvMaintenances.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaintenances.Location = new System.Drawing.Point(12, 12);
            this.dgvMaintenances.Name = "dgvMaintenances";
            this.dgvMaintenances.ReadOnly = true;
            this.dgvMaintenances.RowHeadersWidth = 51;
            this.dgvMaintenances.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaintenances.Size = new System.Drawing.Size(1100, 300);
            this.dgvMaintenances.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtNotes);
            this.groupBox1.Controls.Add(this.lblNotes);
            this.groupBox1.Controls.Add(this.dtpDateFin);
            this.groupBox1.Controls.Add(this.lblDateFin);
            this.groupBox1.Controls.Add(this.cmbStatut);
            this.groupBox1.Controls.Add(this.lblStatut);
            this.groupBox1.Controls.Add(this.txtCout);
            this.groupBox1.Controls.Add(this.lblCout);
            this.groupBox1.Controls.Add(this.txtDescription);
            this.groupBox1.Controls.Add(this.lblDescription);
            this.groupBox1.Controls.Add(this.dtpDateMaintenance);
            this.groupBox1.Controls.Add(this.lblDateMaintenance);
            this.groupBox1.Controls.Add(this.cmbTypeMaintenance);
            this.groupBox1.Controls.Add(this.lblTypeMaintenance);
            this.groupBox1.Controls.Add(this.cmbTechnicien);
            this.groupBox1.Controls.Add(this.lblTechnicien);
            this.groupBox1.Controls.Add(this.cmbEquipement);
            this.groupBox1.Controls.Add(this.lblEquipement);
            this.groupBox1.Location = new System.Drawing.Point(12, 330);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 280);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Détails de la maintenance";
            // 
            // lblEquipement
            // 
            this.lblEquipement.AutoSize = true;
            this.lblEquipement.Location = new System.Drawing.Point(20, 30);
            this.lblEquipement.Name = "lblEquipement";
            this.lblEquipement.Size = new System.Drawing.Size(85, 20);
            this.lblEquipement.TabIndex = 0;
            this.lblEquipement.Text = "Équipement";
            // 
            // cmbEquipement
            // 
            this.cmbEquipement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEquipement.FormattingEnabled = true;
            this.cmbEquipement.Location = new System.Drawing.Point(120, 27);
            this.cmbEquipement.Name = "cmbEquipement";
            this.cmbEquipement.Size = new System.Drawing.Size(250, 28);
            this.cmbEquipement.TabIndex = 1;
            // 
            // lblTechnicien
            // 
            this.lblTechnicien.AutoSize = true;
            this.lblTechnicien.Location = new System.Drawing.Point(400, 30);
            this.lblTechnicien.Name = "lblTechnicien";
            this.lblTechnicien.Size = new System.Drawing.Size(81, 20);
            this.lblTechnicien.TabIndex = 2;
            this.lblTechnicien.Text = "Technicien";
            // 
            // cmbTechnicien
            // 
            this.cmbTechnicien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTechnicien.FormattingEnabled = true;
            this.cmbTechnicien.Location = new System.Drawing.Point(500, 27);
            this.cmbTechnicien.Name = "cmbTechnicien";
            this.cmbTechnicien.Size = new System.Drawing.Size(280, 28);
            this.cmbTechnicien.TabIndex = 3;
            // 
            // lblTypeMaintenance
            // 
            this.lblTypeMaintenance.AutoSize = true;
            this.lblTypeMaintenance.Location = new System.Drawing.Point(20, 80);
            this.lblTypeMaintenance.Name = "lblTypeMaintenance";
            this.lblTypeMaintenance.Size = new System.Drawing.Size(135, 20);
            this.lblTypeMaintenance.TabIndex = 4;
            this.lblTypeMaintenance.Text = "Type de maintenance";
            // 
            // cmbTypeMaintenance
            // 
            this.cmbTypeMaintenance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeMaintenance.FormattingEnabled = true;
            this.cmbTypeMaintenance.Location = new System.Drawing.Point(170, 77);
            this.cmbTypeMaintenance.Name = "cmbTypeMaintenance";
            this.cmbTypeMaintenance.Size = new System.Drawing.Size(200, 28);
            this.cmbTypeMaintenance.TabIndex = 5;
            // 
            // lblDateMaintenance
            // 
            this.lblDateMaintenance.AutoSize = true;
            this.lblDateMaintenance.Location = new System.Drawing.Point(400, 80);
            this.lblDateMaintenance.Name = "lblDateMaintenance";
            this.lblDateMaintenance.Size = new System.Drawing.Size(42, 20);
            this.lblDateMaintenance.TabIndex = 6;
            this.lblDateMaintenance.Text = "Date";
            // 
            // dtpDateMaintenance
            // 
            this.dtpDateMaintenance.Location = new System.Drawing.Point(500, 77);
            this.dtpDateMaintenance.Name = "dtpDateMaintenance";
            this.dtpDateMaintenance.Size = new System.Drawing.Size(280, 27);
            this.dtpDateMaintenance.TabIndex = 7;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(20, 130);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(85, 20);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(120, 127);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(660, 60);
            this.txtDescription.TabIndex = 9;
            // 
            // lblCout
            // 
            this.lblCout.AutoSize = true;
            this.lblCout.Location = new System.Drawing.Point(20, 200);
            this.lblCout.Name = "lblCout";
            this.lblCout.Size = new System.Drawing.Size(36, 20);
            this.lblCout.TabIndex = 10;
            this.lblCout.Text = "Coût";
            // 
            // txtCout
            // 
            this.txtCout.Location = new System.Drawing.Point(120, 197);
            this.txtCout.Name = "txtCout";
            this.txtCout.Size = new System.Drawing.Size(200, 27);
            this.txtCout.TabIndex = 11;
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Location = new System.Drawing.Point(350, 200);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(47, 20);
            this.lblStatut.TabIndex = 12;
            this.lblStatut.Text = "Statut";
            // 
            // cmbStatut
            // 
            this.cmbStatut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatut.FormattingEnabled = true;
            this.cmbStatut.Location = new System.Drawing.Point(420, 197);
            this.cmbStatut.Name = "cmbStatut";
            this.cmbStatut.Size = new System.Drawing.Size(200, 28);
            this.cmbStatut.TabIndex = 13;
            // 
            // lblDateFin
            // 
            this.lblDateFin.AutoSize = true;
            this.lblDateFin.Location = new System.Drawing.Point(650, 200);
            this.lblDateFin.Name = "lblDateFin";
            this.lblDateFin.Size = new System.Drawing.Size(63, 20);
            this.lblDateFin.TabIndex = 14;
            this.lblDateFin.Text = "Date fin";
            // 
            // dtpDateFin
            // 
            this.dtpDateFin.Location = new System.Drawing.Point(720, 197);
            this.dtpDateFin.Name = "dtpDateFin";
            this.dtpDateFin.Size = new System.Drawing.Size(60, 27);
            this.dtpDateFin.TabIndex = 15;
            this.dtpDateFin.ShowCheckBox = true;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(20, 240);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(46, 20);
            this.lblNotes.TabIndex = 16;
            this.lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(120, 237);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(660, 27);
            this.txtNotes.TabIndex = 17;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnGenererPDF);
            this.panelButtons.Controls.Add(this.btnFermer);
            this.panelButtons.Controls.Add(this.btnEnregistrer);
            this.panelButtons.Controls.Add(this.btnSupprimer);
            this.panelButtons.Controls.Add(this.btnModifier);
            this.panelButtons.Controls.Add(this.btnAjouter);
            this.panelButtons.Location = new System.Drawing.Point(830, 330);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(282, 280);
            this.panelButtons.TabIndex = 2;
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.Green;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Location = new System.Drawing.Point(10, 10);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(260, 35);
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "Nouveau";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.Orange;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.Location = new System.Drawing.Point(10, 55);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(260, 35);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.Red;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.Location = new System.Drawing.Point(10, 100);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(260, 35);
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnEnregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrer.ForeColor = System.Drawing.Color.White;
            this.btnEnregistrer.Location = new System.Drawing.Point(10, 145);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(125, 35);
            this.btnEnregistrer.TabIndex = 3;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = System.Drawing.Color.Gray;
            this.btnFermer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(145, 145);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(125, 35);
            this.btnFermer.TabIndex = 4;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = false;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // btnGenererPDF
            // 
            this.btnGenererPDF.BackColor = System.Drawing.Color.Purple;
            this.btnGenererPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenererPDF.ForeColor = System.Drawing.Color.White;
            this.btnGenererPDF.Location = new System.Drawing.Point(10, 190);
            this.btnGenererPDF.Name = "btnGenererPDF";
            this.btnGenererPDF.Size = new System.Drawing.Size(260, 35);
            this.btnGenererPDF.TabIndex = 5;
            this.btnGenererPDF.Text = "📄 Générer PDF";
            this.btnGenererPDF.UseVisualStyleBackColor = false;
            this.btnGenererPDF.Click += new System.EventHandler(this.btnGenererPDF_Click);
            // 
            // MaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1124, 622);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvMaintenances);
            this.Name = "MaintenanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des Maintenances";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenances)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}


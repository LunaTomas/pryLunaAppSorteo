namespace pryLunaAppSorteo
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            lblNombreSorteo = new Label();
            lblFechaSorteo = new Label();
            lblCantidadParticipantes = new Label();
            btnRegistrar = new Button();
            txtNombreSorteo = new TextBox();
            dtpFechaSorteo = new DateTimePicker();
            nudCantidadParticipantes = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudCantidadParticipantes).BeginInit();
            SuspendLayout();
            // 
            // lblNombreSorteo
            // 
            lblNombreSorteo.AutoSize = true;
            lblNombreSorteo.Font = new Font("Segoe UI", 16F);
            lblNombreSorteo.Location = new Point(29, 25);
            lblNombreSorteo.Name = "lblNombreSorteo";
            lblNombreSorteo.Size = new Size(198, 30);
            lblNombreSorteo.TabIndex = 0;
            lblNombreSorteo.Text = "Nombre del sorteo";
            // 
            // lblFechaSorteo
            // 
            lblFechaSorteo.AutoSize = true;
            lblFechaSorteo.Font = new Font("Segoe UI", 16F);
            lblFechaSorteo.Location = new Point(29, 70);
            lblFechaSorteo.Name = "lblFechaSorteo";
            lblFechaSorteo.Size = new Size(173, 30);
            lblFechaSorteo.TabIndex = 1;
            lblFechaSorteo.Text = "Fecha del sorteo";
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.Font = new Font("Segoe UI", 16F);
            lblCantidadParticipantes.Location = new Point(29, 117);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(259, 30);
            lblCantidadParticipantes.TabIndex = 2;
            lblCantidadParticipantes.Text = "Cantidad de participantes";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(255, 192, 128);
            btnRegistrar.Enabled = false;
            btnRegistrar.Font = new Font("Segoe UI", 14F);
            btnRegistrar.Location = new Point(358, 176);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(111, 42);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtNombreSorteo
            // 
            txtNombreSorteo.Font = new Font("Segoe UI", 10F);
            txtNombreSorteo.Location = new Point(307, 30);
            txtNombreSorteo.Name = "txtNombreSorteo";
            txtNombreSorteo.Size = new Size(200, 25);
            txtNombreSorteo.TabIndex = 4;
            txtNombreSorteo.TextChanged += txtNombreSorteo_TextChanged;
            // 
            // dtpFechaSorteo
            // 
            dtpFechaSorteo.Enabled = false;
            dtpFechaSorteo.Font = new Font("Segoe UI", 10F);
            dtpFechaSorteo.Location = new Point(307, 75);
            dtpFechaSorteo.Name = "dtpFechaSorteo";
            dtpFechaSorteo.Size = new Size(200, 25);
            dtpFechaSorteo.TabIndex = 7;
            dtpFechaSorteo.ValueChanged += dtpFechaSorteo_ValueChanged;
            // 
            // nudCantidadParticipantes
            // 
            nudCantidadParticipantes.Enabled = false;
            nudCantidadParticipantes.Font = new Font("Segoe UI", 10F);
            nudCantidadParticipantes.Location = new Point(307, 122);
            nudCantidadParticipantes.Name = "nudCantidadParticipantes";
            nudCantidadParticipantes.Size = new Size(77, 25);
            nudCantidadParticipantes.TabIndex = 8;
            nudCantidadParticipantes.ValueChanged += nudCantidadParticipantes_ValueChanged;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(546, 232);
            Controls.Add(nudCantidadParticipantes);
            Controls.Add(dtpFechaSorteo);
            Controls.Add(txtNombreSorteo);
            Controls.Add(btnRegistrar);
            Controls.Add(lblCantidadParticipantes);
            Controls.Add(lblFechaSorteo);
            Controls.Add(lblNombreSorteo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de sorteos";
            ((System.ComponentModel.ISupportInitialize)nudCantidadParticipantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreSorteo;
        private Label lblFechaSorteo;
        private Label lblCantidadParticipantes;
        private Button btnRegistrar;
        private TextBox txtNombreSorteo;
        private DateTimePicker dtpFechaSorteo;
        private NumericUpDown nudCantidadParticipantes;
    }
}
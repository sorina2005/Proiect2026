namespace Proiect2026
{
    partial class FrmMeniu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitlu = new Label();
            btnStart = new Button();
            btnAdmin = new Button();
            btnClasament = new Button();
            btnIesire = new Button();
            SuspendLayout();
            // 
            // lblTitlu
            // 
            lblTitlu.AutoSize = true;
            lblTitlu.Location = new Point(55, 42);
            lblTitlu.Name = "lblTitlu";
            lblTitlu.Size = new Size(134, 15);
            lblTitlu.TabIndex = 0;
            lblTitlu.Text = "Quiz general knowledge";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Transparent;
            btnStart.Location = new Point(113, 117);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(334, 79);
            btnStart.TabIndex = 1;
            btnStart.Text = "START JOC";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.Location = new Point(113, 251);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(134, 59);
            btnAdmin.TabIndex = 2;
            btnAdmin.Text = "ADMINISTRARE";
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnClasament
            // 
            btnClasament.Location = new Point(309, 251);
            btnClasament.Name = "btnClasament";
            btnClasament.Size = new Size(138, 59);
            btnClasament.TabIndex = 3;
            btnClasament.Text = "CLASAMENT";
            btnClasament.UseVisualStyleBackColor = true;
            btnClasament.Click += btnClasament_Click;
            // 
            // btnIesire
            // 
            btnIesire.Location = new Point(411, 385);
            btnIesire.Name = "btnIesire";
            btnIesire.Size = new Size(173, 23);
            btnIesire.TabIndex = 4;
            btnIesire.Text = "IESIRE APLICATIE";
            btnIesire.UseVisualStyleBackColor = true;
            btnIesire.Click += btnIesire_Click;
            // 
            // FrmMeniu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 450);
            Controls.Add(btnIesire);
            Controls.Add(btnClasament);
            Controls.Add(btnAdmin);
            Controls.Add(btnStart);
            Controls.Add(lblTitlu);
            Name = "FrmMeniu";
            Text = "Meniu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitlu;
        private Button btnStart;
        private Button btnAdmin;
        private Button btnClasament;
        private Button btnIesire;
    }
}

namespace Proiect2026
{
    partial class FrmLogin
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
            label1 = new Label();
            txtNume = new TextBox();
            btnOK = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 17F);
            label1.Location = new Point(24, 23);
            label1.Name = "label1";
            label1.Size = new Size(254, 31);
            label1.TabIndex = 0;
            label1.Text = "INTRODU NUMELE TAU";
            // 
            // txtNume
            // 
            txtNume.Location = new Point(24, 87);
            txtNume.Name = "txtNume";
            txtNume.Size = new Size(164, 23);
            txtNume.TabIndex = 1;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(59, 156);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(104, 40);
            btnOK.TabIndex = 2;
            btnOK.Text = "Incepe jocul";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 265);
            Controls.Add(btnOK);
            Controls.Add(txtNume);
            Controls.Add(label1);
            Name = "FrmLogin";
            Text = "FrmLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNume;
        private Button btnOK;
    }
}
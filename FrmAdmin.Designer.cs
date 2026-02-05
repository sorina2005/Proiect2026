namespace Proiect2026
{
    partial class FrmAdmin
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
            grpAciuni = new GroupBox();
            btnSaveBin = new Button();
            btnLoadTxt = new Button();
            btnInapoi = new Button();
            gridIntrebari = new DataGridView();
            grpAciuni.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridIntrebari).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 23);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // grpAciuni
            // 
            grpAciuni.Controls.Add(btnSaveBin);
            grpAciuni.Controls.Add(btnLoadTxt);
            grpAciuni.Font = new Font("Segoe UI", 10F);
            grpAciuni.Location = new Point(24, 234);
            grpAciuni.Name = "grpAciuni";
            grpAciuni.Size = new Size(470, 138);
            grpAciuni.TabIndex = 1;
            grpAciuni.TabStop = false;
            grpAciuni.Text = "Zona actiuni";
            // 
            // btnSaveBin
            // 
            btnSaveBin.Location = new Point(286, 60);
            btnSaveBin.Name = "btnSaveBin";
            btnSaveBin.Size = new Size(129, 37);
            btnSaveBin.TabIndex = 1;
            btnSaveBin.Text = "Salveaza binar";
            btnSaveBin.UseVisualStyleBackColor = true;
            btnSaveBin.Click += btnSaveBin_Click;
            // 
            // btnLoadTxt
            // 
            btnLoadTxt.Location = new Point(88, 60);
            btnLoadTxt.Name = "btnLoadTxt";
            btnLoadTxt.Size = new Size(133, 37);
            btnLoadTxt.TabIndex = 0;
            btnLoadTxt.Text = "Incarca din txt";
            btnLoadTxt.UseVisualStyleBackColor = true;
            btnLoadTxt.Click += btnLoadTxt_Click;
            // 
            // btnInapoi
            // 
            btnInapoi.Location = new Point(24, 406);
            btnInapoi.Name = "btnInapoi";
            btnInapoi.Size = new Size(135, 32);
            btnInapoi.TabIndex = 2;
            btnInapoi.Text = "Inapoi";
            btnInapoi.UseVisualStyleBackColor = true;
            btnInapoi.Click += btnInapoi_Click;
            // 
            // gridIntrebari
            // 
            gridIntrebari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridIntrebari.Location = new Point(24, 66);
            gridIntrebari.Name = "gridIntrebari";
            gridIntrebari.Size = new Size(444, 145);
            gridIntrebari.TabIndex = 2;
            // 
            // FrmAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 476);
            Controls.Add(btnInapoi);
            Controls.Add(gridIntrebari);
            Controls.Add(grpAciuni);
            Controls.Add(label1);
            Name = "FrmAdmin";
            Text = "FrmAdmin";
            grpAciuni.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridIntrebari).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grpAciuni;
        private Button btnInapoi;
        private Button btnSaveBin;
        private Button btnLoadTxt;
        private DataGridView gridIntrebari;
    }
}
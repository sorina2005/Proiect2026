namespace Proiect2026
{
    partial class FrmClasament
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
            lblTitluTop = new Label();
            gridTopScoruri = new DataGridView();
            Loc = new DataGridViewTextBoxColumn();
            NumeJucator = new DataGridViewTextBoxColumn();
            Punctaj = new DataGridViewTextBoxColumn();
            btnInpoi = new Button();
            ((System.ComponentModel.ISupportInitialize)gridTopScoruri).BeginInit();
            SuspendLayout();
            // 
            // lblTitluTop
            // 
            lblTitluTop.AutoSize = true;
            lblTitluTop.Font = new Font("Segoe UI", 20F);
            lblTitluTop.Location = new Point(39, 29);
            lblTitluTop.Name = "lblTitluTop";
            lblTitluTop.Size = new Size(189, 37);
            lblTitluTop.TabIndex = 0;
            lblTitluTop.Text = "TOP JUCATORI";
            // 
            // gridTopScoruri
            // 
            gridTopScoruri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridTopScoruri.Columns.AddRange(new DataGridViewColumn[] { Loc, NumeJucator, Punctaj });
            gridTopScoruri.Location = new Point(45, 101);
            gridTopScoruri.Name = "gridTopScoruri";
            gridTopScoruri.ReadOnly = true;
            gridTopScoruri.Size = new Size(342, 154);
            gridTopScoruri.TabIndex = 1;
            // 
            // Loc
            // 
            Loc.HeaderText = "LOC";
            Loc.Name = "Loc";
            Loc.ReadOnly = true;
            // 
            // NumeJucator
            // 
            NumeJucator.HeaderText = "NUME JUCATOR";
            NumeJucator.Name = "NumeJucator";
            NumeJucator.ReadOnly = true;
            // 
            // Punctaj
            // 
            Punctaj.HeaderText = "PUNCTAJ";
            Punctaj.Name = "Punctaj";
            Punctaj.ReadOnly = true;
            // 
            // btnInpoi
            // 
            btnInpoi.Location = new Point(45, 377);
            btnInpoi.Name = "btnInpoi";
            btnInpoi.Size = new Size(114, 38);
            btnInpoi.TabIndex = 2;
            btnInpoi.Text = "Inapoi";
            btnInpoi.UseVisualStyleBackColor = true;
            btnInpoi.Click += btnInapoi_Click;
            // 
            // FrmClasament
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(451, 462);
            Controls.Add(btnInpoi);
            Controls.Add(gridTopScoruri);
            Controls.Add(lblTitluTop);
            Name = "FrmClasament";
            Text = "FrmClasament";
            Load += FrmClasament_Load;
            ((System.ComponentModel.ISupportInitialize)gridTopScoruri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitluTop;
        private DataGridView gridTopScoruri;
        private Button btnInpoi;
        private DataGridViewTextBoxColumn Loc;
        private DataGridViewTextBoxColumn NumeJucator;
        private DataGridViewTextBoxColumn Punctaj;
    }
}
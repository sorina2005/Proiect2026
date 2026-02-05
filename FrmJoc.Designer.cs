namespace Proiect2026
{
    partial class FrmJoc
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
            pnlStatus = new Panel();
            lblStatus = new Label();
            lblScor = new Label();
            pbProgress = new ProgressBar();
            lblEnuntIntrebare = new Label();
            btn1 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn4 = new Button();
            pnlStatus.SuspendLayout();
            SuspendLayout();
            // 
            // pnlStatus
            // 
            pnlStatus.Controls.Add(lblStatus);
            pnlStatus.Controls.Add(lblScor);
            pnlStatus.Location = new Point(40, 32);
            pnlStatus.Name = "pnlStatus";
            pnlStatus.Size = new Size(559, 43);
            pnlStatus.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(450, 17);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 15);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "label2";
            // 
            // lblScor
            // 
            lblScor.AutoSize = true;
            lblScor.Location = new Point(92, 17);
            lblScor.Name = "lblScor";
            lblScor.Size = new Size(38, 15);
            lblScor.TabIndex = 0;
            lblScor.Text = "label1";
            // 
            // pbProgress
            // 
            pbProgress.Location = new Point(40, 132);
            pbProgress.Name = "pbProgress";
            pbProgress.Size = new Size(559, 23);
            pbProgress.TabIndex = 1;
            // 
            // lblEnuntIntrebare
            // 
            lblEnuntIntrebare.Font = new Font("Segoe UI", 18F);
            lblEnuntIntrebare.Location = new Point(40, 192);
            lblEnuntIntrebare.Name = "lblEnuntIntrebare";
            lblEnuntIntrebare.Size = new Size(559, 82);
            lblEnuntIntrebare.TabIndex = 2;
            lblEnuntIntrebare.Text = "label1";
            lblEnuntIntrebare.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn1
            // 
            btn1.Location = new Point(108, 307);
            btn1.Name = "btn1";
            btn1.Size = new Size(165, 43);
            btn1.TabIndex = 3;
            btn1.Tag = "0";
            btn1.Text = "button1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btnRaspuns_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(108, 373);
            btn3.Name = "btn3";
            btn3.Size = new Size(165, 43);
            btn3.TabIndex = 4;
            btn3.Tag = "2";
            btn3.Text = "button2";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btnRaspuns_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(363, 307);
            btn2.Name = "btn2";
            btn2.Size = new Size(165, 43);
            btn2.TabIndex = 5;
            btn2.Tag = "1";
            btn2.Text = "button3";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btnRaspuns_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(363, 373);
            btn4.Name = "btn4";
            btn4.Size = new Size(165, 43);
            btn4.TabIndex = 6;
            btn4.Tag = "3";
            btn4.Text = "button4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btnRaspuns_Click;
            // 
            // FrmJoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(645, 463);
            Controls.Add(btn4);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btn1);
            Controls.Add(lblEnuntIntrebare);
            Controls.Add(pbProgress);
            Controls.Add(pnlStatus);
            Name = "FrmJoc";
            Text = "FrmJoc";
            pnlStatus.ResumeLayout(false);
            pnlStatus.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlStatus;
        private Label lblStatus;
        private Label lblScor;
        private ProgressBar pbProgress;
        private Label lblEnuntIntrebare;
        private Button btn1;
        private Button btn3;
        private Button btn2;
        private Button btn4;
    }
}
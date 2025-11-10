namespace praktichna7
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            tbMas = new TextBox();
            groupBox2 = new GroupBox();
            btnP = new Button();
            btnG = new Button();
            groupBox3 = new GroupBox();
            lbP = new ListBox();
            groupBox4 = new GroupBox();
            lbN = new ListBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tbMas);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(425, 61);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Масив";
            // 
            // tbMas
            // 
            tbMas.Location = new Point(6, 22);
            tbMas.Name = "tbMas";
            tbMas.Size = new Size(411, 29);
            tbMas.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnP);
            groupBox2.Controls.Add(btnG);
            groupBox2.Location = new Point(12, 79);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(425, 92);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // btnP
            // 
            btnP.Location = new Point(226, 19);
            btnP.Name = "btnP";
            btnP.Size = new Size(191, 60);
            btnP.TabIndex = 1;
            btnP.Text = "Запустити потоки";
            btnP.UseVisualStyleBackColor = true;
            btnP.Click += btnP_Click;
            // 
            // btnG
            // 
            btnG.Location = new Point(6, 19);
            btnG.Name = "btnG";
            btnG.Size = new Size(195, 60);
            btnG.TabIndex = 0;
            btnG.Text = "Згенерувати масив";
            btnG.UseVisualStyleBackColor = true;
            btnG.Click += btnG_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lbP);
            groupBox3.Location = new Point(12, 177);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(201, 314);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Парні індекси";
            // 
            // lbP
            // 
            lbP.FormattingEnabled = true;
            lbP.ItemHeight = 21;
            lbP.Location = new Point(6, 28);
            lbP.Name = "lbP";
            lbP.Size = new Size(189, 277);
            lbP.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lbN);
            groupBox4.Location = new Point(238, 177);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(199, 314);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Непарні індекси";
            // 
            // lbN
            // 
            lbN.FormattingEnabled = true;
            lbN.ItemHeight = 21;
            lbN.Location = new Point(6, 28);
            lbN.Name = "lbN";
            lbN.Size = new Size(187, 277);
            lbN.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 528);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Практична робота №7. Варіант №2";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox tbMas;
        private GroupBox groupBox2;
        private Button btnP;
        private Button btnG;
        private GroupBox groupBox3;
        private ListBox lbP;
        private GroupBox groupBox4;
        private ListBox lbN;
    }
}

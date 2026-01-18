namespace Обложувалница
{
    partial class Form1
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
            this.lbTeams = new System.Windows.Forms.ListBox();
            this.lbGames = new System.Windows.Forms.ListBox();
            this.lbTiket = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnAddBilten = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.Shifra = new System.Windows.Forms.MaskedTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nud2 = new System.Windows.Forms.NumericUpDown();
            this.nudx = new System.Windows.Forms.NumericUpDown();
            this.nud1 = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbTip = new System.Windows.Forms.ComboBox();
            this.btnAddGame = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.tbShifra = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label15 = new System.Windows.Forms.Label();
            this.nudUplata = new System.Windows.Forms.NumericUpDown();
            this.btnPrint = new System.Windows.Forms.Button();
            this.tbDobivka = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbCoef = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnAddTeam = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUplata)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTeams
            // 
            this.lbTeams.FormattingEnabled = true;
            this.lbTeams.Location = new System.Drawing.Point(12, 43);
            this.lbTeams.Name = "lbTeams";
            this.lbTeams.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lbTeams.Size = new System.Drawing.Size(209, 303);
            this.lbTeams.TabIndex = 0;
            // 
            // lbGames
            // 
            this.lbGames.FormattingEnabled = true;
            this.lbGames.Location = new System.Drawing.Point(227, 43);
            this.lbGames.Name = "lbGames";
            this.lbGames.Size = new System.Drawing.Size(330, 303);
            this.lbGames.TabIndex = 1;
            // 
            // lbTiket
            // 
            this.lbTiket.FormattingEnabled = true;
            this.lbTiket.Location = new System.Drawing.Point(564, 43);
            this.lbTiket.Name = "lbTiket";
            this.lbTiket.Size = new System.Drawing.Size(250, 303);
            this.lbTiket.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Листа на тимови:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(224, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Билтен";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(560, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Тикет";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAddBilten);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.Shifra);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.nud2);
            this.groupBox1.Controls.Add(this.nudx);
            this.groupBox1.Controls.Add(this.nud1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(12, 387);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(209, 231);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Креирај билтен";
            // 
            // btnAddBilten
            // 
            this.btnAddBilten.Location = new System.Drawing.Point(6, 196);
            this.btnAddBilten.Name = "btnAddBilten";
            this.btnAddBilten.Size = new System.Drawing.Size(197, 23);
            this.btnAddBilten.TabIndex = 8;
            this.btnAddBilten.Text = "Додади во билтен";
            this.btnAddBilten.UseVisualStyleBackColor = true;
            this.btnAddBilten.Click += new System.EventHandler(this.btnAddBilten_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 159);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(45, 13);
            this.label12.TabIndex = 16;
            this.label12.Text = "Шифра:";
            // 
            // Shifra
            // 
            this.Shifra.Location = new System.Drawing.Point(57, 156);
            this.Shifra.Mask = "0000";
            this.Shifra.Name = "Shifra";
            this.Shifra.Size = new System.Drawing.Size(146, 20);
            this.Shifra.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(22, 121);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(13, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "2";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(22, 95);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(14, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "X";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(22, 69);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(13, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "1";
            // 
            // nud2
            // 
            this.nud2.DecimalPlaces = 2;
            this.nud2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud2.Location = new System.Drawing.Point(57, 119);
            this.nud2.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nud2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud2.Name = "nud2";
            this.nud2.Size = new System.Drawing.Size(146, 20);
            this.nud2.TabIndex = 12;
            this.nud2.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudx
            // 
            this.nudx.DecimalPlaces = 2;
            this.nudx.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudx.Location = new System.Drawing.Point(57, 93);
            this.nudx.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nudx.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudx.Name = "nudx";
            this.nudx.Size = new System.Drawing.Size(146, 20);
            this.nudx.TabIndex = 11;
            this.nudx.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nud1
            // 
            this.nud1.DecimalPlaces = 2;
            this.nud1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud1.Location = new System.Drawing.Point(57, 67);
            this.nud1.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nud1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud1.Name = "nud1";
            this.nud1.Size = new System.Drawing.Size(146, 20);
            this.nud1.TabIndex = 10;
            this.nud1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Постави Коефициенти:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(164, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Избери 2 тима од иста држава";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbTip);
            this.groupBox2.Controls.Add(this.btnAddGame);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.tbShifra);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Location = new System.Drawing.Point(227, 352);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(330, 266);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Додади натпревар во тикет";
            // 
            // cbTip
            // 
            this.cbTip.FormattingEnabled = true;
            this.cbTip.Items.AddRange(new object[] {
            "1",
            "X",
            "2"});
            this.cbTip.Location = new System.Drawing.Point(9, 160);
            this.cbTip.Name = "cbTip";
            this.cbTip.Size = new System.Drawing.Size(315, 21);
            this.cbTip.TabIndex = 21;
            // 
            // btnAddGame
            // 
            this.btnAddGame.Location = new System.Drawing.Point(9, 231);
            this.btnAddGame.Name = "btnAddGame";
            this.btnAddGame.Size = new System.Drawing.Size(315, 23);
            this.btnAddGame.TabIndex = 18;
            this.btnAddGame.Text = "Додади натпревар";
            this.btnAddGame.UseVisualStyleBackColor = true;
            this.btnAddGame.Click += new System.EventHandler(this.btnAddGame_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 144);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(68, 13);
            this.label11.TabIndex = 20;
            this.label11.Text = "Избери тип:";
            // 
            // tbShifra
            // 
            this.tbShifra.Location = new System.Drawing.Point(9, 86);
            this.tbShifra.Name = "tbShifra";
            this.tbShifra.Size = new System.Drawing.Size(315, 20);
            this.tbShifra.TabIndex = 19;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 70);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(45, 13);
            this.label10.TabIndex = 18;
            this.label10.Text = "Шифра:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(259, 13);
            this.label9.TabIndex = 18;
            this.label9.Text = "Избери натпревар од билтенот или внеси шифра:\r\n";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.nudUplata);
            this.groupBox3.Controls.Add(this.btnPrint);
            this.groupBox3.Controls.Add(this.tbDobivka);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.tbCoef);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Location = new System.Drawing.Point(563, 352);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(251, 266);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Уплати тикет";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 108);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(47, 13);
            this.label15.TabIndex = 26;
            this.label15.Text = "Уплата:";
            // 
            // nudUplata
            // 
            this.nudUplata.Location = new System.Drawing.Point(9, 124);
            this.nudUplata.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nudUplata.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudUplata.Name = "nudUplata";
            this.nudUplata.Size = new System.Drawing.Size(232, 20);
            this.nudUplata.TabIndex = 25;
            this.nudUplata.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudUplata.ValueChanged += new System.EventHandler(this.nudUplata_ValueChanged);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(9, 231);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(232, 23);
            this.btnPrint.TabIndex = 22;
            this.btnPrint.Text = "Печати";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // tbDobivka
            // 
            this.tbDobivka.Location = new System.Drawing.Point(9, 194);
            this.tbDobivka.Name = "tbDobivka";
            this.tbDobivka.ReadOnly = true;
            this.tbDobivka.Size = new System.Drawing.Size(232, 20);
            this.tbDobivka.TabIndex = 23;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(6, 178);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(55, 13);
            this.label14.TabIndex = 24;
            this.label14.Text = "Добивка:";
            // 
            // tbCoef
            // 
            this.tbCoef.Location = new System.Drawing.Point(9, 54);
            this.tbCoef.Name = "tbCoef";
            this.tbCoef.ReadOnly = true;
            this.tbCoef.Size = new System.Drawing.Size(232, 20);
            this.tbCoef.TabIndex = 22;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 38);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(110, 13);
            this.label13.TabIndex = 22;
            this.label13.Text = "Вкупно коефициент:";
            // 
            // btnAddTeam
            // 
            this.btnAddTeam.Location = new System.Drawing.Point(12, 352);
            this.btnAddTeam.Name = "btnAddTeam";
            this.btnAddTeam.Size = new System.Drawing.Size(209, 23);
            this.btnAddTeam.TabIndex = 17;
            this.btnAddTeam.Text = "Додади нов тим";
            this.btnAddTeam.UseVisualStyleBackColor = true;
            this.btnAddTeam.Click += new System.EventHandler(this.btnAddTeam_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(827, 640);
            this.Controls.Add(this.btnAddTeam);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbTiket);
            this.Controls.Add(this.lbGames);
            this.Controls.Add(this.lbTeams);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUplata)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbTeams;
        private System.Windows.Forms.ListBox lbGames;
        private System.Windows.Forms.ListBox lbTiket;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAddBilten;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.MaskedTextBox Shifra;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nud2;
        private System.Windows.Forms.NumericUpDown nudx;
        private System.Windows.Forms.NumericUpDown nud1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbTip;
        private System.Windows.Forms.Button btnAddGame;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbShifra;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown nudUplata;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox tbDobivka;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox tbCoef;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnAddTeam;
    }
}


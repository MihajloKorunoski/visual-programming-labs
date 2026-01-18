namespace Обложувалница
{
    partial class PrintForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.dataTickets = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbUplata = new System.Windows.Forms.Label();
            this.lbCoef = new System.Windows.Forms.Label();
            this.lbDobivka = new System.Windows.Forms.Label();
            this.lbDanok = new System.Windows.Forms.Label();
            this.Shifra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Natprevar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Coefficient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataTickets)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Amatic SC", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(410, 81);
            this.label1.TabIndex = 0;
            this.label1.Text = "ФИНКИ бет";
            // 
            // dataTickets
            // 
            this.dataTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataTickets.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Shifra,
            this.Natprevar,
            this.Coefficient});
            this.dataTickets.Location = new System.Drawing.Point(12, 93);
            this.dataTickets.Name = "dataTickets";
            this.dataTickets.Size = new System.Drawing.Size(443, 177);
            this.dataTickets.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(53, 292);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Уплата:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label3.Location = new System.Drawing.Point(12, 340);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Коефициент:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label4.Location = new System.Drawing.Point(274, 292);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Добивка:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label5.Location = new System.Drawing.Point(296, 340);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Данок:";
            // 
            // lbUplata
            // 
            this.lbUplata.AutoSize = true;
            this.lbUplata.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbUplata.Location = new System.Drawing.Point(137, 292);
            this.lbUplata.Name = "lbUplata";
            this.lbUplata.Size = new System.Drawing.Size(42, 20);
            this.lbUplata.TabIndex = 6;
            this.lbUplata.Text = "label";
            // 
            // lbCoef
            // 
            this.lbCoef.AutoSize = true;
            this.lbCoef.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbCoef.Location = new System.Drawing.Point(137, 340);
            this.lbCoef.Name = "lbCoef";
            this.lbCoef.Size = new System.Drawing.Size(42, 20);
            this.lbCoef.TabIndex = 7;
            this.lbCoef.Text = "label";
            // 
            // lbDobivka
            // 
            this.lbDobivka.AutoSize = true;
            this.lbDobivka.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbDobivka.Location = new System.Drawing.Point(370, 292);
            this.lbDobivka.Name = "lbDobivka";
            this.lbDobivka.Size = new System.Drawing.Size(42, 20);
            this.lbDobivka.TabIndex = 8;
            this.lbDobivka.Text = "label";
            // 
            // lbDanok
            // 
            this.lbDanok.AutoSize = true;
            this.lbDanok.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbDanok.Location = new System.Drawing.Point(370, 340);
            this.lbDanok.Name = "lbDanok";
            this.lbDanok.Size = new System.Drawing.Size(42, 20);
            this.lbDanok.TabIndex = 9;
            this.lbDanok.Text = "label";
            // 
            // Shifra
            // 
            this.Shifra.HeaderText = "Шифра";
            this.Shifra.Name = "Shifra";
            this.Shifra.Width = 70;
            // 
            // Natprevar
            // 
            this.Natprevar.HeaderText = "Натпревар";
            this.Natprevar.Name = "Natprevar";
            this.Natprevar.Width = 230;
            // 
            // Coefficient
            // 
            this.Coefficient.HeaderText = "Коефициент";
            this.Coefficient.Name = "Coefficient";
            // 
            // PrintForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(467, 396);
            this.Controls.Add(this.lbDanok);
            this.Controls.Add(this.lbDobivka);
            this.Controls.Add(this.lbCoef);
            this.Controls.Add(this.lbUplata);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataTickets);
            this.Controls.Add(this.label1);
            this.Name = "PrintForm";
            this.Text = "PrintForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataTickets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataTickets;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbUplata;
        private System.Windows.Forms.DataGridViewTextBoxColumn Shifra;
        private System.Windows.Forms.DataGridViewTextBoxColumn Natprevar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Coefficient;
        private System.Windows.Forms.Label lbCoef;
        private System.Windows.Forms.Label lbDobivka;
        private System.Windows.Forms.Label lbDanok;
    }
}
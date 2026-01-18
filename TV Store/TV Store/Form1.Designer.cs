namespace TV_Store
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDeleteTV = new System.Windows.Forms.Button();
            this.btnAddTV = new System.Windows.Forms.Button();
            this.lbTV = new System.Windows.Forms.ListBox();
            this.btnSell = new System.Windows.Forms.Button();
            this.lbSold = new System.Windows.Forms.Label();
            this.rbMostSold = new System.Windows.Forms.RadioButton();
            this.rbHighestResolution = new System.Windows.Forms.RadioButton();
            this.tbRadio = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDeleteTV);
            this.groupBox1.Controls.Add(this.btnAddTV);
            this.groupBox1.Controls.Add(this.lbTV);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(293, 426);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Телевизори";
            // 
            // btnDeleteTV
            // 
            this.btnDeleteTV.Location = new System.Drawing.Point(28, 367);
            this.btnDeleteTV.Name = "btnDeleteTV";
            this.btnDeleteTV.Size = new System.Drawing.Size(229, 23);
            this.btnDeleteTV.TabIndex = 2;
            this.btnDeleteTV.Text = "Избриши Телевизор";
            this.btnDeleteTV.UseVisualStyleBackColor = true;
            this.btnDeleteTV.Click += new System.EventHandler(this.btnDeleteTV_Click);
            // 
            // btnAddTV
            // 
            this.btnAddTV.Location = new System.Drawing.Point(28, 338);
            this.btnAddTV.Name = "btnAddTV";
            this.btnAddTV.Size = new System.Drawing.Size(229, 23);
            this.btnAddTV.TabIndex = 1;
            this.btnAddTV.Text = "Додади Телевизор";
            this.btnAddTV.UseVisualStyleBackColor = true;
            this.btnAddTV.Click += new System.EventHandler(this.btnAddTV_Click);
            // 
            // lbTV
            // 
            this.lbTV.FormattingEnabled = true;
            this.lbTV.Location = new System.Drawing.Point(6, 19);
            this.lbTV.Name = "lbTV";
            this.lbTV.Size = new System.Drawing.Size(281, 303);
            this.lbTV.TabIndex = 0;
            this.lbTV.SelectedIndexChanged += new System.EventHandler(this.lbTV_SelectedIndexChanged);
            // 
            // btnSell
            // 
            this.btnSell.Location = new System.Drawing.Point(352, 41);
            this.btnSell.Name = "btnSell";
            this.btnSell.Size = new System.Drawing.Size(111, 60);
            this.btnSell.TabIndex = 3;
            this.btnSell.Text = "Продади";
            this.btnSell.UseVisualStyleBackColor = true;
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);
            // 
            // lbSold
            // 
            this.lbSold.AutoSize = true;
            this.lbSold.Location = new System.Drawing.Point(349, 141);
            this.lbSold.Name = "lbSold";
            this.lbSold.Size = new System.Drawing.Size(75, 13);
            this.lbSold.TabIndex = 4;
            this.lbSold.Text = "Продадени: 0";
            // 
            // rbMostSold
            // 
            this.rbMostSold.AutoSize = true;
            this.rbMostSold.Location = new System.Drawing.Point(352, 201);
            this.rbMostSold.Name = "rbMostSold";
            this.rbMostSold.Size = new System.Drawing.Size(106, 17);
            this.rbMostSold.TabIndex = 6;
            this.rbMostSold.TabStop = true;
            this.rbMostSold.Text = "Најпродаван TV";
            this.rbMostSold.UseVisualStyleBackColor = true;
            this.rbMostSold.CheckedChanged += new System.EventHandler(this.rbMostSold_CheckedChanged);
            // 
            // rbHighestResolution
            // 
            this.rbHighestResolution.AutoSize = true;
            this.rbHighestResolution.Location = new System.Drawing.Point(352, 276);
            this.rbHighestResolution.Name = "rbHighestResolution";
            this.rbHighestResolution.Size = new System.Drawing.Size(166, 17);
            this.rbHighestResolution.TabIndex = 7;
            this.rbHighestResolution.TabStop = true;
            this.rbHighestResolution.Text = "TV со најголема резолуција";
            this.rbHighestResolution.UseVisualStyleBackColor = true;
            this.rbHighestResolution.CheckedChanged += new System.EventHandler(this.rbHighestResolution_CheckedChanged);
            // 
            // tbRadio
            // 
            this.tbRadio.Location = new System.Drawing.Point(352, 350);
            this.tbRadio.Name = "tbRadio";
            this.tbRadio.Size = new System.Drawing.Size(309, 20);
            this.tbRadio.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(733, 450);
            this.Controls.Add(this.tbRadio);
            this.Controls.Add(this.rbHighestResolution);
            this.Controls.Add(this.rbMostSold);
            this.Controls.Add(this.lbSold);
            this.Controls.Add(this.btnSell);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "TV Store";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDeleteTV;
        private System.Windows.Forms.Button btnAddTV;
        private System.Windows.Forms.ListBox lbTV;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Label lbSold;
        private System.Windows.Forms.RadioButton rbMostSold;
        private System.Windows.Forms.RadioButton rbHighestResolution;
        private System.Windows.Forms.TextBox tbRadio;
    }
}


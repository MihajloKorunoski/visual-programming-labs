namespace Бесилка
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
            this.components = new System.ComponentModel.Container();
            this.pbWrongTries = new System.Windows.Forms.ProgressBar();
            this.pbTimer = new System.Windows.Forms.ProgressBar();
            this.tbLetter = new System.Windows.Forms.TextBox();
            this.btnTryLetter = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbGuessedLetters = new System.Windows.Forms.TextBox();
            this.tbWordState = new System.Windows.Forms.TextBox();
            this.tbTimer = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbWrongTries
            // 
            this.pbWrongTries.Location = new System.Drawing.Point(12, 341);
            this.pbWrongTries.Name = "pbWrongTries";
            this.pbWrongTries.Size = new System.Drawing.Size(782, 32);
            this.pbWrongTries.TabIndex = 0;
            // 
            // pbTimer
            // 
            this.pbTimer.Location = new System.Drawing.Point(12, 379);
            this.pbTimer.Name = "pbTimer";
            this.pbTimer.Size = new System.Drawing.Size(782, 32);
            this.pbTimer.TabIndex = 1;
            // 
            // tbLetter
            // 
            this.tbLetter.Font = new System.Drawing.Font("Microsoft Sans Serif", 50F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLetter.Location = new System.Drawing.Point(12, 155);
            this.tbLetter.Name = "tbLetter";
            this.tbLetter.Size = new System.Drawing.Size(113, 83);
            this.tbLetter.TabIndex = 2;
            // 
            // btnTryLetter
            // 
            this.btnTryLetter.Location = new System.Drawing.Point(131, 155);
            this.btnTryLetter.Name = "btnTryLetter";
            this.btnTryLetter.Size = new System.Drawing.Size(91, 83);
            this.btnTryLetter.TabIndex = 3;
            this.btnTryLetter.Text = "ОК";
            this.btnTryLetter.UseVisualStyleBackColor = true;
            this.btnTryLetter.Click += new System.EventHandler(this.btnTryLetter_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbGuessedLetters);
            this.groupBox1.Location = new System.Drawing.Point(6, 254);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(795, 71);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Погодени Букви";
            // 
            // tbGuessedLetters
            // 
            this.tbGuessedLetters.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbGuessedLetters.Location = new System.Drawing.Point(6, 16);
            this.tbGuessedLetters.Name = "tbGuessedLetters";
            this.tbGuessedLetters.ReadOnly = true;
            this.tbGuessedLetters.Size = new System.Drawing.Size(782, 49);
            this.tbGuessedLetters.TabIndex = 0;
            this.tbGuessedLetters.Text = "_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _";
            // 
            // tbWordState
            // 
            this.tbWordState.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbWordState.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbWordState.Location = new System.Drawing.Point(12, 41);
            this.tbWordState.Name = "tbWordState";
            this.tbWordState.ReadOnly = true;
            this.tbWordState.Size = new System.Drawing.Size(693, 73);
            this.tbWordState.TabIndex = 1;
            // 
            // tbTimer
            // 
            this.tbTimer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.tbTimer.Location = new System.Drawing.Point(711, 19);
            this.tbTimer.Name = "tbTimer";
            this.tbTimer.ReadOnly = true;
            this.tbTimer.Size = new System.Drawing.Size(83, 37);
            this.tbTimer.TabIndex = 5;
            this.tbTimer.Text = "02:00";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tbLetter);
            this.groupBox2.Controls.Add(this.tbTimer);
            this.groupBox2.Controls.Add(this.btnTryLetter);
            this.groupBox2.Controls.Add(this.tbWordState);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.pbTimer);
            this.groupBox2.Controls.Add(this.pbWrongTries);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(808, 426);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Игра";
            // 
            // timer1
            // 
            this.timer1.Interval = 300;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(828, 450);
            this.Controls.Add(this.groupBox2);
            this.Name = "Form1";
            this.Text = "Бесилка";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ProgressBar pbWrongTries;
        private System.Windows.Forms.ProgressBar pbTimer;
        private System.Windows.Forms.TextBox tbLetter;
        private System.Windows.Forms.Button btnTryLetter;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbGuessedLetters;
        private System.Windows.Forms.TextBox tbWordState;
        private System.Windows.Forms.TextBox tbTimer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Timer timer1;
    }
}


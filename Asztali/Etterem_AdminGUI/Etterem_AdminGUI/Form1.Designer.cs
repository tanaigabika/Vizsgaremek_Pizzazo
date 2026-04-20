namespace Etterem_AdminGUI
{
    partial class frmfomenu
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
            this.btnfoglalasok = new System.Windows.Forms.Button();
            this.btnrendelesek = new System.Windows.Forms.Button();
            this.btnfelhasznalok = new System.Windows.Forms.Button();
            this.btnpizzak = new System.Windows.Forms.Button();
            this.btnkijelentkezes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnfoglalasok
            // 
            this.btnfoglalasok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnfoglalasok.Location = new System.Drawing.Point(284, 122);
            this.btnfoglalasok.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnfoglalasok.Name = "btnfoglalasok";
            this.btnfoglalasok.Size = new System.Drawing.Size(178, 123);
            this.btnfoglalasok.TabIndex = 0;
            this.btnfoglalasok.Text = "Foglalasok kezelése";
            this.btnfoglalasok.UseVisualStyleBackColor = false;
            this.btnfoglalasok.Click += new System.EventHandler(this.btnfoglalasok_Click);
            // 
            // btnrendelesek
            // 
            this.btnrendelesek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnrendelesek.Location = new System.Drawing.Point(284, 292);
            this.btnrendelesek.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnrendelesek.Name = "btnrendelesek";
            this.btnrendelesek.Size = new System.Drawing.Size(178, 124);
            this.btnrendelesek.TabIndex = 1;
            this.btnrendelesek.Text = "rendelesek kezelése";
            this.btnrendelesek.UseVisualStyleBackColor = false;
            this.btnrendelesek.Click += new System.EventHandler(this.btnrendelesek_Click);
            // 
            // btnfelhasznalok
            // 
            this.btnfelhasznalok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnfelhasznalok.Location = new System.Drawing.Point(606, 122);
            this.btnfelhasznalok.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnfelhasznalok.Name = "btnfelhasznalok";
            this.btnfelhasznalok.Size = new System.Drawing.Size(178, 123);
            this.btnfelhasznalok.TabIndex = 2;
            this.btnfelhasznalok.Text = "Felhasznalók kezelése";
            this.btnfelhasznalok.UseVisualStyleBackColor = false;
            this.btnfelhasznalok.Click += new System.EventHandler(this.btnfelhasznalok_Click);
            // 
            // btnpizzak
            // 
            this.btnpizzak.BackColor = System.Drawing.Color.LavenderBlush;
            this.btnpizzak.Location = new System.Drawing.Point(606, 292);
            this.btnpizzak.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnpizzak.Name = "btnpizzak";
            this.btnpizzak.Size = new System.Drawing.Size(178, 124);
            this.btnpizzak.TabIndex = 3;
            this.btnpizzak.Text = "Termékek kezelése";
            this.btnpizzak.UseVisualStyleBackColor = false;
            this.btnpizzak.Click += new System.EventHandler(this.btnpizzak_Click);
            // 
            // btnkijelentkezes
            // 
            this.btnkijelentkezes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnkijelentkezes.Location = new System.Drawing.Point(923, 478);
            this.btnkijelentkezes.Name = "btnkijelentkezes";
            this.btnkijelentkezes.Size = new System.Drawing.Size(117, 39);
            this.btnkijelentkezes.TabIndex = 5;
            this.btnkijelentkezes.Text = "Kijelentkezés";
            this.btnkijelentkezes.UseVisualStyleBackColor = false;
            this.btnkijelentkezes.Click += new System.EventHandler(this.btnkijelentkezes_Click);
            // 
            // frmfomenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1052, 529);
            this.Controls.Add(this.btnkijelentkezes);
            this.Controls.Add(this.btnpizzak);
            this.Controls.Add(this.btnfelhasznalok);
            this.Controls.Add(this.btnrendelesek);
            this.Controls.Add(this.btnfoglalasok);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmfomenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fomenu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnfoglalasok;
        private System.Windows.Forms.Button btnrendelesek;
        private System.Windows.Forms.Button btnfelhasznalok;
        private System.Windows.Forms.Button btnpizzak;
        private System.Windows.Forms.Button btnkijelentkezes;
    }
}


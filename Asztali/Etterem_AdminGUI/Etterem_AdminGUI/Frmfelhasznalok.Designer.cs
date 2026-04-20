namespace Etterem_AdminGUI
{
    partial class Frmfelhasznalok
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
            this.dgfelhasznalok = new System.Windows.Forms.DataGridView();
            this.user_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teljes_nev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.email_cim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jelszo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.created_at = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.updated_at = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnmodositas = new System.Windows.Forms.Button();
            this.btnadatrogzites = new System.Windows.Forms.Button();
            this.txjelszo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txemail = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txnev = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txkeresid = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txkeresmail = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txkeresnev = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btntorles = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnvissza = new System.Windows.Forms.Button();
            this.btnkilepes = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgfelhasznalok)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgfelhasznalok
            // 
            this.dgfelhasznalok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgfelhasznalok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.user_id,
            this.teljes_nev,
            this.email_cim,
            this.jelszo,
            this.created_at,
            this.updated_at});
            this.dgfelhasznalok.Location = new System.Drawing.Point(36, 30);
            this.dgfelhasznalok.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgfelhasznalok.Name = "dgfelhasznalok";
            this.dgfelhasznalok.RowHeadersWidth = 51;
            this.dgfelhasznalok.Size = new System.Drawing.Size(973, 387);
            this.dgfelhasznalok.TabIndex = 12;
            this.dgfelhasznalok.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgfelhasznalok_CellClick);
         
            // 
            // user_id
            // 
            this.user_id.HeaderText = "Felhasználó Id";
            this.user_id.MinimumWidth = 6;
            this.user_id.Name = "user_id";
            this.user_id.ReadOnly = true;
            this.user_id.Width = 125;
            // 
            // teljes_nev
            // 
            this.teljes_nev.HeaderText = "Név";
            this.teljes_nev.MinimumWidth = 6;
            this.teljes_nev.Name = "teljes_nev";
            this.teljes_nev.ReadOnly = true;
            this.teljes_nev.Width = 120;
            // 
            // email_cim
            // 
            this.email_cim.HeaderText = "E-mail";
            this.email_cim.MinimumWidth = 6;
            this.email_cim.Name = "email_cim";
            this.email_cim.ReadOnly = true;
            this.email_cim.Width = 200;
            // 
            // jelszo
            // 
            this.jelszo.HeaderText = "Jelszó";
            this.jelszo.MinimumWidth = 6;
            this.jelszo.Name = "jelszo";
            this.jelszo.ReadOnly = true;
            this.jelszo.Width = 200;
            // 
            // created_at
            // 
            this.created_at.HeaderText = "Létrehozás időpontja";
            this.created_at.MinimumWidth = 6;
            this.created_at.Name = "created_at";
            this.created_at.ReadOnly = true;
            this.created_at.Width = 125;
            // 
            // updated_at
            // 
            this.updated_at.HeaderText = "Frissítés időpontja";
            this.updated_at.MinimumWidth = 6;
            this.updated_at.Name = "updated_at";
            this.updated_at.ReadOnly = true;
            this.updated_at.Width = 125;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.btnmodositas);
            this.panel1.Controls.Add(this.btnadatrogzites);
            this.panel1.Controls.Add(this.txjelszo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txemail);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txnev);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(1040, 30);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(408, 353);
            this.panel1.TabIndex = 1;
            // 
            // btnmodositas
            // 
            this.btnmodositas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnmodositas.Location = new System.Drawing.Point(228, 266);
            this.btnmodositas.Name = "btnmodositas";
            this.btnmodositas.Size = new System.Drawing.Size(177, 59);
            this.btnmodositas.TabIndex = 9;
            this.btnmodositas.Text = "Adatok Módosítása";
            this.btnmodositas.UseVisualStyleBackColor = false;
            this.btnmodositas.Click += new System.EventHandler(this.btnmodositas_Click);
            // 
            // btnadatrogzites
            // 
            this.btnadatrogzites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnadatrogzites.Location = new System.Drawing.Point(3, 266);
            this.btnadatrogzites.Name = "btnadatrogzites";
            this.btnadatrogzites.Size = new System.Drawing.Size(177, 59);
            this.btnadatrogzites.TabIndex = 8;
            this.btnadatrogzites.Text = "Adatok Rögzítése";
            this.btnadatrogzites.UseVisualStyleBackColor = false;
            this.btnadatrogzites.Click += new System.EventHandler(this.btnadatrogzites_Click);
            // 
            // txjelszo
            // 
            this.txjelszo.Location = new System.Drawing.Point(107, 218);
            this.txjelszo.Name = "txjelszo";
            this.txjelszo.Size = new System.Drawing.Size(198, 23);
            this.txjelszo.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(104, 198);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Jelszó:";
            // 
            // txemail
            // 
            this.txemail.Location = new System.Drawing.Point(107, 170);
            this.txemail.Name = "txemail";
            this.txemail.Size = new System.Drawing.Size(198, 23);
            this.txemail.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label4.Location = new System.Drawing.Point(105, 150);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "E-mail:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(105, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Név:";
            // 
            // txnev
            // 
            this.txnev.Location = new System.Drawing.Point(107, 114);
            this.txnev.Name = "txnev";
            this.txnev.Size = new System.Drawing.Size(198, 23);
            this.txnev.TabIndex = 2;
            this.txnev.TextChanged += new System.EventHandler(this.txnev_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(124, 13);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(228, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Adatok Rögzítése";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.Controls.Add(this.txkeresid);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txkeresmail);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txkeresnev);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(243, 465);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(493, 172);
            this.panel2.TabIndex = 14;
            // 
            // txkeresid
            // 
            this.txkeresid.Location = new System.Drawing.Point(57, 51);
            this.txkeresid.Name = "txkeresid";
            this.txkeresid.Size = new System.Drawing.Size(68, 23);
            this.txkeresid.TabIndex = 11;
            this.txkeresid.TextChanged += new System.EventHandler(this.txkeresid_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label10.Location = new System.Drawing.Point(22, 51);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(34, 20);
            this.label10.TabIndex = 14;
            this.label10.Text = "ID:";
            // 
            // txkeresmail
            // 
            this.txkeresmail.Location = new System.Drawing.Point(86, 112);
            this.txkeresmail.Name = "txkeresmail";
            this.txkeresmail.Size = new System.Drawing.Size(198, 23);
            this.txkeresmail.TabIndex = 10;
            this.txkeresmail.TextChanged += new System.EventHandler(this.txkeresmail_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label11.Location = new System.Drawing.Point(21, 113);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 20);
            this.label11.TabIndex = 15;
            this.label11.Text = "E-mail:";
            // 
            // txkeresnev
            // 
            this.txkeresnev.Location = new System.Drawing.Point(69, 80);
            this.txkeresnev.Name = "txkeresnev";
            this.txkeresnev.Size = new System.Drawing.Size(198, 23);
            this.txkeresnev.TabIndex = 9;
            this.txkeresnev.TextChanged += new System.EventHandler(this.txkeresnev_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label9.Location = new System.Drawing.Point(21, 80);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 20);
            this.label9.TabIndex = 14;
            this.label9.Text = "Név:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label8.Location = new System.Drawing.Point(140, 11);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(221, 29);
            this.label8.TabIndex = 14;
            this.label8.Text = "Adatok Keresése";
            // 
            // btntorles
            // 
            this.btntorles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btntorles.Location = new System.Drawing.Point(117, 86);
            this.btntorles.Name = "btntorles";
            this.btntorles.Size = new System.Drawing.Size(190, 59);
            this.btntorles.TabIndex = 13;
            this.btntorles.Text = "Kijelölt Adatok Törlése";
            this.btntorles.UseVisualStyleBackColor = false;
            this.btntorles.Click += new System.EventHandler(this.btntorles_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label12.Location = new System.Drawing.Point(122, 11);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(199, 20);
            this.label12.TabIndex = 15;
            this.label12.Text = "Kijelölt Adatok Törlése";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.btntorles);
            this.panel3.Location = new System.Drawing.Point(1039, 411);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(409, 168);
            this.panel3.TabIndex = 16;
            // 
            // btnvissza
            // 
            this.btnvissza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnvissza.Location = new System.Drawing.Point(1292, 585);
            this.btnvissza.Name = "btnvissza";
            this.btnvissza.Size = new System.Drawing.Size(137, 52);
            this.btnvissza.TabIndex = 19;
            this.btnvissza.Text = "<-Vissza";
            this.btnvissza.UseVisualStyleBackColor = false;
            this.btnvissza.Click += new System.EventHandler(this.btnvissza_Click);
            // 
            // btnkilepes
            // 
            this.btnkilepes.BackColor = System.Drawing.Color.LightCoral;
            this.btnkilepes.Location = new System.Drawing.Point(1292, 643);
            this.btnkilepes.Name = "btnkilepes";
            this.btnkilepes.Size = new System.Drawing.Size(137, 53);
            this.btnkilepes.TabIndex = 20;
            this.btnkilepes.Text = "X Kilépés";
            this.btnkilepes.UseVisualStyleBackColor = false;
            this.btnkilepes.Click += new System.EventHandler(this.btnkilepes_Click);
            // 
            // Frmfelhasznalok
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1461, 697);
            this.Controls.Add(this.btnkilepes);
            this.Controls.Add(this.btnvissza);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgfelhasznalok);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Frmfelhasznalok";
            this.Text = "Frmfelhasznalok";
            this.Load += new System.EventHandler(this.Frmfelhasznalok_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgfelhasznalok)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgfelhasznalok;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txnev;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txemail;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txjelszo;
        private System.Windows.Forms.Button btnadatrogzites;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txkeresnev;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txkeresmail;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txkeresid;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btntorles;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnvissza;
        private System.Windows.Forms.DataGridViewTextBoxColumn user_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn teljes_nev;
        private System.Windows.Forms.DataGridViewTextBoxColumn email_cim;
        private System.Windows.Forms.DataGridViewTextBoxColumn jelszo;
        private System.Windows.Forms.DataGridViewTextBoxColumn created_at;
        private System.Windows.Forms.DataGridViewTextBoxColumn updated_at;
        private System.Windows.Forms.Button btnmodositas;
        private System.Windows.Forms.Button btnkilepes;
    }
}
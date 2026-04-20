namespace Etterem_AdminGUI
{
    partial class Frmfoglalasok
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtelefonszam = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbido = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.rtmegjegyzes = new System.Windows.Forms.RichTextBox();
            this.dtdatum = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.btnRogzites = new System.Windows.Forms.Button();
            this.txnev = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txfomenny = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgfoglalas = new System.Windows.Forms.DataGridView();
            this.foglalas_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fo_menny = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.felhasznalok_user_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefonszam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mikor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.megjegyzes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.megerosites = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txkeresnev = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnvissza = new System.Windows.Forms.Button();
            this.btnkilepes = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgfoglalas)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(184, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Foglalás Rögzítése";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.txtelefonszam);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cbido);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.rtmegjegyzes);
            this.panel1.Controls.Add(this.dtdatum);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.btnRogzites);
            this.panel1.Controls.Add(this.txnev);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txfomenny);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(947, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(547, 276);
            this.panel1.TabIndex = 2;
            // 
            // txtelefonszam
            // 
            this.txtelefonszam.Location = new System.Drawing.Point(41, 231);
            this.txtelefonszam.Name = "txtelefonszam";
            this.txtelefonszam.Size = new System.Drawing.Size(155, 19);
            this.txtelefonszam.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(38, 213);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Telefonszám:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(38, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Foglalás Időpontja:";
            // 
            // cbido
            // 
            this.cbido.FormattingEnabled = true;
            this.cbido.Location = new System.Drawing.Point(41, 142);
            this.cbido.Name = "cbido";
            this.cbido.Size = new System.Drawing.Size(121, 21);
            this.cbido.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(406, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Megjegyzés:";
            // 
            // rtmegjegyzes
            // 
            this.rtmegjegyzes.Location = new System.Drawing.Point(358, 54);
            this.rtmegjegyzes.Name = "rtmegjegyzes";
            this.rtmegjegyzes.Size = new System.Drawing.Size(174, 144);
            this.rtmegjegyzes.TabIndex = 12;
            this.rtmegjegyzes.Text = "";
            // 
            // dtdatum
            // 
            this.dtdatum.Location = new System.Drawing.Point(41, 98);
            this.dtdatum.Name = "dtdatum";
            this.dtdatum.Size = new System.Drawing.Size(244, 19);
            this.dtdatum.TabIndex = 11;
            this.dtdatum.Value = new System.DateTime(2026, 4, 13, 18, 30, 0, 0);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(38, 79);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 13);
            this.label8.TabIndex = 10;
            this.label8.Text = "Foglalás Dátuma:";
            // 
            // btnRogzites
            // 
            this.btnRogzites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnRogzites.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRogzites.ForeColor = System.Drawing.Color.Black;
            this.btnRogzites.Location = new System.Drawing.Point(375, 220);
            this.btnRogzites.Name = "btnRogzites";
            this.btnRogzites.Size = new System.Drawing.Size(143, 44);
            this.btnRogzites.TabIndex = 6;
            this.btnRogzites.Text = "Foglalás Rögzítése";
            this.btnRogzites.UseVisualStyleBackColor = false;
            this.btnRogzites.Click += new System.EventHandler(this.btnRogzites_Click);
            // 
            // txnev
            // 
            this.txnev.Location = new System.Drawing.Point(41, 188);
            this.txnev.Name = "txnev";
            this.txnev.Size = new System.Drawing.Size(155, 19);
            this.txnev.TabIndex = 5;
            this.txnev.Leave += new System.EventHandler(this.txnev_Leave);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(38, 169);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Foglaló Neve:";
            // 
            // txfomenny
            // 
            this.txfomenny.Location = new System.Drawing.Point(41, 54);
            this.txfomenny.Name = "txfomenny";
            this.txfomenny.Size = new System.Drawing.Size(85, 19);
            this.txfomenny.TabIndex = 2;
            this.txfomenny.TextChanged += new System.EventHandler(this.txfomenny_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(38, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Létszám:";
            // 
            // dgfoglalas
            // 
            this.dgfoglalas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgfoglalas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.foglalas_id,
            this.fo_menny,
            this.felhasznalok_user_id,
            this.telefonszam,
            this.mikor,
            this.megjegyzes,
            this.megerosites});
            this.dgfoglalas.Location = new System.Drawing.Point(12, 52);
            this.dgfoglalas.Name = "dgfoglalas";
            this.dgfoglalas.RowHeadersWidth = 51;
            this.dgfoglalas.RowTemplate.Height = 24;
            this.dgfoglalas.Size = new System.Drawing.Size(924, 443);
            this.dgfoglalas.TabIndex = 1;
            this.dgfoglalas.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgfoglalas_CellValueChanged_1);
            this.dgfoglalas.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgfoglalas_CurrentCellDirtyStateChanged_1);
            // 
            // foglalas_id
            // 
            this.foglalas_id.HeaderText = "Foglalás ID";
            this.foglalas_id.MinimumWidth = 6;
            this.foglalas_id.Name = "foglalas_id";
            this.foglalas_id.ReadOnly = true;
            this.foglalas_id.Width = 125;
            // 
            // fo_menny
            // 
            this.fo_menny.HeaderText = "Létszám";
            this.fo_menny.MinimumWidth = 6;
            this.fo_menny.Name = "fo_menny";
            this.fo_menny.ReadOnly = true;
            this.fo_menny.Width = 125;
            // 
            // felhasznalok_user_id
            // 
            this.felhasznalok_user_id.HeaderText = "Foglaló neve";
            this.felhasznalok_user_id.MinimumWidth = 6;
            this.felhasznalok_user_id.Name = "felhasznalok_user_id";
            this.felhasznalok_user_id.ReadOnly = true;
            this.felhasznalok_user_id.Width = 125;
            // 
            // telefonszam
            // 
            this.telefonszam.HeaderText = "Telefonszám";
            this.telefonszam.MinimumWidth = 6;
            this.telefonszam.Name = "telefonszam";
            this.telefonszam.ReadOnly = true;
            this.telefonszam.Width = 125;
            // 
            // mikor
            // 
            this.mikor.HeaderText = "Mikor";
            this.mikor.MinimumWidth = 6;
            this.mikor.Name = "mikor";
            this.mikor.ReadOnly = true;
            this.mikor.Width = 125;
            // 
            // megjegyzes
            // 
            this.megjegyzes.HeaderText = "Megjegyzés";
            this.megjegyzes.MinimumWidth = 6;
            this.megjegyzes.Name = "megjegyzes";
            this.megjegyzes.ReadOnly = true;
            this.megjegyzes.Width = 125;
            // 
            // megerosites
            // 
            this.megerosites.HeaderText = "Megerősítés";
            this.megerosites.MinimumWidth = 6;
            this.megerosites.Name = "megerosites";
            this.megerosites.ReadOnly = true;
            this.megerosites.Width = 125;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.Controls.Add(this.txkeresnev);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Location = new System.Drawing.Point(70, 531);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(821, 85);
            this.panel2.TabIndex = 3;
            // 
            // txkeresnev
            // 
            this.txkeresnev.Location = new System.Drawing.Point(236, 40);
            this.txkeresnev.Name = "txkeresnev";
            this.txkeresnev.Size = new System.Drawing.Size(205, 19);
            this.txkeresnev.TabIndex = 12;
            this.txkeresnev.TextChanged += new System.EventHandler(this.txkeresnev_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(103, 40);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 13);
            this.label9.TabIndex = 14;
            this.label9.Text = "Foglaló neve:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label7.Location = new System.Drawing.Point(326, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(157, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Foglalás Keresése";
            // 
            // btnvissza
            // 
            this.btnvissza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnvissza.Location = new System.Drawing.Point(1342, 531);
            this.btnvissza.Name = "btnvissza";
            this.btnvissza.Size = new System.Drawing.Size(137, 44);
            this.btnvissza.TabIndex = 12;
            this.btnvissza.Text = "<-Vissza";
            this.btnvissza.UseVisualStyleBackColor = false;
            this.btnvissza.Click += new System.EventHandler(this.btnvissza_Click);
            // 
            // btnkilepes
            // 
            this.btnkilepes.BackColor = System.Drawing.Color.LightCoral;
            this.btnkilepes.Location = new System.Drawing.Point(1342, 592);
            this.btnkilepes.Name = "btnkilepes";
            this.btnkilepes.Size = new System.Drawing.Size(137, 44);
            this.btnkilepes.TabIndex = 13;
            this.btnkilepes.Text = "X Kilépés";
            this.btnkilepes.UseVisualStyleBackColor = false;
            this.btnkilepes.Click += new System.EventHandler(this.btnkilepes_Click);
            // 
            // Frmfoglalasok
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1506, 662);
            this.Controls.Add(this.btnkilepes);
            this.Controls.Add(this.btnvissza);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgfoglalas);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Name = "Frmfoglalasok";
            this.Text = "Frmfoglalasok";
            this.Load += new System.EventHandler(this.Frmfoglalasok_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgfoglalas)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgfoglalas;
        private System.Windows.Forms.TextBox txnev;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txfomenny;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnRogzites;
        private System.Windows.Forms.Button btnvissza;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtdatum;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txkeresnev;
        private System.Windows.Forms.Button btnkilepes;
        private System.Windows.Forms.RichTextBox rtmegjegyzes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbido;
        private System.Windows.Forms.DataGridViewTextBoxColumn foglalas_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn fo_menny;
        private System.Windows.Forms.DataGridViewTextBoxColumn felhasznalok_user_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefonszam;
        private System.Windows.Forms.DataGridViewTextBoxColumn mikor;
        private System.Windows.Forms.DataGridViewTextBoxColumn megjegyzes;
        private System.Windows.Forms.DataGridViewCheckBoxColumn megerosites;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtelefonszam;
    }
}
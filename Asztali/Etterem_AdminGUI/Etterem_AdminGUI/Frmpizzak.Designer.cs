namespace Etterem_AdminGUI
{
    partial class Frmtermekek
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
            this.btnvissza = new System.Windows.Forms.Button();
            this.btnkilepes = new System.Windows.Forms.Button();
            this.cbtipus = new System.Windows.Forms.ComboBox();
            this.txkeres = new System.Windows.Forms.TextBox();
            this.txnev = new System.Windows.Forms.TextBox();
            this.txar = new System.Windows.Forms.TextBox();
            this.rtleiras = new System.Windows.Forms.RichTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgtermekek = new System.Windows.Forms.DataGridView();
            this.termekID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.leiras = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgmeretek = new System.Windows.Forms.DataGridView();
            this.meretID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.meretneve = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pizzaar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.btnrogzites = new System.Windows.Forms.Button();
            this.btnmodositas = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btntorles = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cbtipusrogzites = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txar25 = new System.Windows.Forms.TextBox();
            this.txar32 = new System.Windows.Forms.TextBox();
            this.txar45 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgtermekek)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgmeretek)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnvissza
            // 
            this.btnvissza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnvissza.Location = new System.Drawing.Point(1291, 586);
            this.btnvissza.Name = "btnvissza";
            this.btnvissza.Size = new System.Drawing.Size(180, 68);
            this.btnvissza.TabIndex = 13;
            this.btnvissza.Text = "<-Vissza";
            this.btnvissza.UseVisualStyleBackColor = false;
            this.btnvissza.Click += new System.EventHandler(this.btnvissza_Click);
            // 
            // btnkilepes
            // 
            this.btnkilepes.BackColor = System.Drawing.Color.LightCoral;
            this.btnkilepes.Location = new System.Drawing.Point(1291, 690);
            this.btnkilepes.Name = "btnkilepes";
            this.btnkilepes.Size = new System.Drawing.Size(180, 68);
            this.btnkilepes.TabIndex = 14;
            this.btnkilepes.Text = "X Kilépés";
            this.btnkilepes.UseVisualStyleBackColor = false;
            this.btnkilepes.Click += new System.EventHandler(this.btnkilepes_Click);
            // 
            // cbtipus
            // 
            this.cbtipus.FormattingEnabled = true;
            this.cbtipus.Location = new System.Drawing.Point(70, 37);
            this.cbtipus.Name = "cbtipus";
            this.cbtipus.Size = new System.Drawing.Size(121, 24);
            this.cbtipus.TabIndex = 15;
            this.cbtipus.SelectedIndexChanged += new System.EventHandler(this.cbtipus_SelectedIndexChanged);
            // 
            // txkeres
            // 
            this.txkeres.Location = new System.Drawing.Point(327, 37);
            this.txkeres.Name = "txkeres";
            this.txkeres.Size = new System.Drawing.Size(201, 22);
            this.txkeres.TabIndex = 16;
            this.txkeres.TextChanged += new System.EventHandler(this.txkeres_TextChanged);
            // 
            // txnev
            // 
            this.txnev.Location = new System.Drawing.Point(120, 91);
            this.txnev.Name = "txnev";
            this.txnev.Size = new System.Drawing.Size(201, 22);
            this.txnev.TabIndex = 17;
            // 
            // txar
            // 
            this.txar.Location = new System.Drawing.Point(120, 121);
            this.txar.Name = "txar";
            this.txar.Size = new System.Drawing.Size(104, 22);
            this.txar.TabIndex = 18;
            // 
            // rtleiras
            // 
            this.rtleiras.Location = new System.Drawing.Point(120, 233);
            this.rtleiras.Name = "rtleiras";
            this.rtleiras.Size = new System.Drawing.Size(175, 96);
            this.rtleiras.TabIndex = 19;
            this.rtleiras.Text = "";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txkeres);
            this.panel1.Controls.Add(this.cbtipus);
            this.panel1.Location = new System.Drawing.Point(144, 26);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(595, 93);
            this.panel1.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(253, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 21;
            this.label2.Text = "Keresés:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 16);
            this.label1.TabIndex = 20;
            this.label1.Text = "Típus:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(80, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 16);
            this.label3.TabIndex = 22;
            this.label3.Text = "Név:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(88, 121);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 16);
            this.label4.TabIndex = 23;
            this.label4.Text = "Ár:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(65, 233);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 16);
            this.label5.TabIndex = 24;
            this.label5.Text = "Leírás:";
            // 
            // dgtermekek
            // 
            this.dgtermekek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgtermekek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.termekID,
            this.nev,
            this.tipus,
            this.ar,
            this.leiras});
            this.dgtermekek.Location = new System.Drawing.Point(111, 138);
            this.dgtermekek.Name = "dgtermekek";
            this.dgtermekek.RowHeadersWidth = 51;
            this.dgtermekek.RowTemplate.Height = 24;
            this.dgtermekek.Size = new System.Drawing.Size(683, 362);
            this.dgtermekek.TabIndex = 21;
            this.dgtermekek.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgtermekek_CellClick);
            // 
            // termekID
            // 
            this.termekID.HeaderText = "Termék ID";
            this.termekID.MinimumWidth = 6;
            this.termekID.Name = "termekID";
            this.termekID.ReadOnly = true;
            this.termekID.Width = 125;
            // 
            // nev
            // 
            this.nev.HeaderText = "Név";
            this.nev.MinimumWidth = 6;
            this.nev.Name = "nev";
            this.nev.ReadOnly = true;
            this.nev.Width = 125;
            // 
            // tipus
            // 
            this.tipus.HeaderText = "Típus";
            this.tipus.MinimumWidth = 6;
            this.tipus.Name = "tipus";
            this.tipus.ReadOnly = true;
            this.tipus.Width = 125;
            // 
            // ar
            // 
            this.ar.HeaderText = "Ár";
            this.ar.MinimumWidth = 6;
            this.ar.Name = "ar";
            this.ar.ReadOnly = true;
            this.ar.Width = 125;
            // 
            // leiras
            // 
            this.leiras.HeaderText = "Leírás";
            this.leiras.MinimumWidth = 6;
            this.leiras.Name = "leiras";
            this.leiras.ReadOnly = true;
            this.leiras.Width = 125;
            // 
            // dgmeretek
            // 
            this.dgmeretek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgmeretek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.meretID,
            this.meretneve,
            this.pizzaar});
            this.dgmeretek.Location = new System.Drawing.Point(214, 524);
            this.dgmeretek.Name = "dgmeretek";
            this.dgmeretek.RowHeadersWidth = 51;
            this.dgmeretek.RowTemplate.Height = 24;
            this.dgmeretek.Size = new System.Drawing.Size(428, 192);
            this.dgmeretek.TabIndex = 22;
            // 
            // meretID
            // 
            this.meretID.HeaderText = "Méret ID";
            this.meretID.MinimumWidth = 6;
            this.meretID.Name = "meretID";
            this.meretID.ReadOnly = true;
            this.meretID.Width = 125;
            // 
            // meretneve
            // 
            this.meretneve.HeaderText = "Méret Neve";
            this.meretneve.MinimumWidth = 6;
            this.meretneve.Name = "meretneve";
            this.meretneve.ReadOnly = true;
            this.meretneve.Width = 125;
            // 
            // pizzaar
            // 
            this.pizzaar.HeaderText = "Ár";
            this.pizzaar.MinimumWidth = 6;
            this.pizzaar.Name = "pizzaar";
            this.pizzaar.ReadOnly = true;
            this.pizzaar.Width = 125;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.txar45);
            this.panel2.Controls.Add(this.txar32);
            this.panel2.Controls.Add(this.txar25);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.cbtipusrogzites);
            this.panel2.Controls.Add(this.btnmodositas);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.btnrogzites);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.txnev);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.txar);
            this.panel2.Controls.Add(this.rtleiras);
            this.panel2.Location = new System.Drawing.Point(866, 26);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(365, 424);
            this.panel2.TabIndex = 23;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label6.Location = new System.Drawing.Point(63, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(246, 25);
            this.label6.TabIndex = 25;
            this.label6.Text = "Új Termék Hozzá Adása";
            // 
            // btnrogzites
            // 
            this.btnrogzites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnrogzites.Location = new System.Drawing.Point(4, 377);
            this.btnrogzites.Name = "btnrogzites";
            this.btnrogzites.Size = new System.Drawing.Size(158, 44);
            this.btnrogzites.TabIndex = 24;
            this.btnrogzites.Text = "Termék Rögzítése";
            this.btnrogzites.UseVisualStyleBackColor = false;
            this.btnrogzites.Click += new System.EventHandler(this.btnrogzites_Click);
            // 
            // btnmodositas
            // 
            this.btnmodositas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnmodositas.Location = new System.Drawing.Point(204, 377);
            this.btnmodositas.Name = "btnmodositas";
            this.btnmodositas.Size = new System.Drawing.Size(158, 44);
            this.btnmodositas.TabIndex = 26;
            this.btnmodositas.Text = "Termék Módosítása";
            this.btnmodositas.UseVisualStyleBackColor = false;
            this.btnmodositas.Click += new System.EventHandler(this.btnmodositas_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.btntorles);
            this.panel3.Location = new System.Drawing.Point(870, 485);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(365, 106);
            this.panel3.TabIndex = 27;
            // 
            // btntorles
            // 
            this.btntorles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btntorles.Location = new System.Drawing.Point(94, 56);
            this.btntorles.Name = "btntorles";
            this.btntorles.Size = new System.Drawing.Size(158, 44);
            this.btntorles.TabIndex = 27;
            this.btntorles.Text = "Termék Törlése";
            this.btntorles.UseVisualStyleBackColor = false;
            this.btntorles.Click += new System.EventHandler(this.btntorles_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label7.Location = new System.Drawing.Point(89, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(164, 25);
            this.label7.TabIndex = 27;
            this.label7.Text = "Termék Törlése";
            // 
            // cbtipusrogzites
            // 
            this.cbtipusrogzites.FormattingEnabled = true;
            this.cbtipusrogzites.Location = new System.Drawing.Point(120, 59);
            this.cbtipusrogzites.Name = "cbtipusrogzites";
            this.cbtipusrogzites.Size = new System.Drawing.Size(121, 24);
            this.cbtipusrogzites.TabIndex = 22;
            this.cbtipusrogzites.SelectedIndexChanged += new System.EventHandler(this.cbtipusrogzites_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(69, 62);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 16);
            this.label8.TabIndex = 27;
            this.label8.Text = "Típus:";
            // 
            // txar25
            // 
            this.txar25.Location = new System.Drawing.Point(147, 149);
            this.txar25.Name = "txar25";
            this.txar25.Size = new System.Drawing.Size(104, 22);
            this.txar25.TabIndex = 28;
            // 
            // txar32
            // 
            this.txar32.Location = new System.Drawing.Point(147, 177);
            this.txar32.Name = "txar32";
            this.txar32.Size = new System.Drawing.Size(104, 22);
            this.txar32.TabIndex = 29;
            // 
            // txar45
            // 
            this.txar45.Location = new System.Drawing.Point(147, 205);
            this.txar45.Name = "txar45";
            this.txar45.Size = new System.Drawing.Size(104, 22);
            this.txar45.TabIndex = 30;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(94, 149);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 16);
            this.label9.TabIndex = 31;
            this.label9.Text = "25cm:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(94, 177);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(47, 16);
            this.label10.TabIndex = 32;
            this.label10.Text = "32cm:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(94, 205);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 16);
            this.label11.TabIndex = 33;
            this.label11.Text = "45cm:";
            // 
            // Frmtermekek
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1494, 786);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgmeretek);
            this.Controls.Add(this.dgtermekek);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnkilepes);
            this.Controls.Add(this.btnvissza);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Name = "Frmtermekek";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frmtermekek";
            this.Load += new System.EventHandler(this.Frmtermekek_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgtermekek)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgmeretek)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnvissza;
        private System.Windows.Forms.Button btnkilepes;
        private System.Windows.Forms.ComboBox cbtipus;
        private System.Windows.Forms.TextBox txkeres;
        private System.Windows.Forms.TextBox txnev;
        private System.Windows.Forms.TextBox txar;
        private System.Windows.Forms.RichTextBox rtleiras;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgtermekek;
        private System.Windows.Forms.DataGridView dgmeretek;
        private System.Windows.Forms.DataGridViewTextBoxColumn termekID;
        private System.Windows.Forms.DataGridViewTextBoxColumn nev;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ar;
        private System.Windows.Forms.DataGridViewTextBoxColumn leiras;
        private System.Windows.Forms.DataGridViewTextBoxColumn meretID;
        private System.Windows.Forms.DataGridViewTextBoxColumn meretneve;
        private System.Windows.Forms.DataGridViewTextBoxColumn pizzaar;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnrogzites;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnmodositas;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btntorles;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbtipusrogzites;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txar45;
        private System.Windows.Forms.TextBox txar32;
        private System.Windows.Forms.TextBox txar25;
    }
}
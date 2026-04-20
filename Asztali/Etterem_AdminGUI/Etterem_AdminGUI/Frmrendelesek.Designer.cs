namespace Etterem_AdminGUI
{
    partial class Frmrendelesek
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
            this.dgrendelesek = new System.Windows.Forms.DataGridView();
            this.rendeles_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.user_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fizetesmod_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rendeles_ido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fizetendo_osszeg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.szallitasi_cim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teljesites = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teljesitve = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnvissza = new System.Windows.Forms.Button();
            this.btnkilepes = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.btntorles = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.btnTetelhozzaadas = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txdarab = new System.Windows.Forms.TextBox();
            this.cbtermek = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cbtermektipus = new System.Windows.Forms.ComboBox();
            this.cbpizzameret = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbfizetesmod = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnrogzites = new System.Windows.Forms.Button();
            this.btnmodositas = new System.Windows.Forms.Button();
            this.cbfelhasznalo = new System.Windows.Forms.ComboBox();
            this.dtrendelesido = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txosszeg = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.rtszallitasmegjegyzes = new System.Windows.Forms.RichTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txszallitasicim = new System.Windows.Forms.TextBox();
            this.dgtetelek = new System.Windows.Forms.DataGridView();
            this.tetelid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Termek_neve = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tetelek_tipus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tetelek_meret = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tetelek_mennyiseg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.extra_feltet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgujtetelek = new System.Windows.Forms.DataGridView();
            this.TermekTipus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TermekNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MeretNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.egysegar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mennyiseg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.osszeg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.btntetelTorles = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lblExtraInfo = new System.Windows.Forms.Label();
            this.clbalapfeltetek = new System.Windows.Forms.CheckedListBox();
            this.clbpremiumfeltetek = new System.Windows.Forms.CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgrendelesek)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgtetelek)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgujtetelek)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgrendelesek
            // 
            this.dgrendelesek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrendelesek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.rendeles_id,
            this.user_id,
            this.fizetesmod_id,
            this.rendeles_ido,
            this.fizetendo_osszeg,
            this.szallitasi_cim,
            this.teljesites,
            this.teljesitve});
            this.dgrendelesek.Location = new System.Drawing.Point(22, 22);
            this.dgrendelesek.Name = "dgrendelesek";
            this.dgrendelesek.RowHeadersWidth = 51;
            this.dgrendelesek.RowTemplate.Height = 24;
            this.dgrendelesek.Size = new System.Drawing.Size(953, 561);
            this.dgrendelesek.TabIndex = 0;
            this.dgrendelesek.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrendelesek_CellClick);
            this.dgrendelesek.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrendelesek_CellValueChanged);
            this.dgrendelesek.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgrendelesek_CurrentCellDirtyStateChanged);
            // 
            // rendeles_id
            // 
            this.rendeles_id.HeaderText = "Rendelés Id";
            this.rendeles_id.MinimumWidth = 6;
            this.rendeles_id.Name = "rendeles_id";
            this.rendeles_id.ReadOnly = true;
            this.rendeles_id.Width = 75;
            // 
            // user_id
            // 
            this.user_id.HeaderText = "User Id";
            this.user_id.MinimumWidth = 6;
            this.user_id.Name = "user_id";
            this.user_id.ReadOnly = true;
            this.user_id.Width = 75;
            // 
            // fizetesmod_id
            // 
            this.fizetesmod_id.HeaderText = "Fizetesmód Id";
            this.fizetesmod_id.MinimumWidth = 6;
            this.fizetesmod_id.Name = "fizetesmod_id";
            this.fizetesmod_id.ReadOnly = true;
            this.fizetesmod_id.Width = 50;
            // 
            // rendeles_ido
            // 
            this.rendeles_ido.HeaderText = "Rendelés ideje";
            this.rendeles_ido.MinimumWidth = 6;
            this.rendeles_ido.Name = "rendeles_ido";
            this.rendeles_ido.ReadOnly = true;
            this.rendeles_ido.Width = 150;
            // 
            // fizetendo_osszeg
            // 
            this.fizetendo_osszeg.HeaderText = "Fizetendő összeg";
            this.fizetendo_osszeg.MinimumWidth = 6;
            this.fizetendo_osszeg.Name = "fizetendo_osszeg";
            this.fizetendo_osszeg.ReadOnly = true;
            this.fizetendo_osszeg.Width = 125;
            // 
            // szallitasi_cim
            // 
            this.szallitasi_cim.HeaderText = "Szállítási Cím";
            this.szallitasi_cim.MinimumWidth = 6;
            this.szallitasi_cim.Name = "szallitasi_cim";
            this.szallitasi_cim.ReadOnly = true;
            this.szallitasi_cim.Width = 150;
            // 
            // teljesites
            // 
            this.teljesites.HeaderText = "Teljesítés ideje";
            this.teljesites.MinimumWidth = 6;
            this.teljesites.Name = "teljesites";
            this.teljesites.ReadOnly = true;
            this.teljesites.Width = 150;
            // 
            // teljesitve
            // 
            this.teljesitve.HeaderText = "Rendelés Teljesítve";
            this.teljesitve.MinimumWidth = 6;
            this.teljesitve.Name = "teljesitve";
            this.teljesitve.Width = 125;
            // 
            // btnvissza
            // 
            this.btnvissza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnvissza.Location = new System.Drawing.Point(1655, 755);
            this.btnvissza.Name = "btnvissza";
            this.btnvissza.Size = new System.Drawing.Size(110, 67);
            this.btnvissza.TabIndex = 10;
            this.btnvissza.Text = "<- Vissza";
            this.btnvissza.UseVisualStyleBackColor = false;
            this.btnvissza.Click += new System.EventHandler(this.btnvissza_Click);
            // 
            // btnkilepes
            // 
            this.btnkilepes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnkilepes.Location = new System.Drawing.Point(1655, 834);
            this.btnkilepes.Name = "btnkilepes";
            this.btnkilepes.Size = new System.Drawing.Size(110, 69);
            this.btnkilepes.TabIndex = 11;
            this.btnkilepes.Text = "X Kilépés";
            this.btnkilepes.UseVisualStyleBackColor = false;
            this.btnkilepes.Click += new System.EventHandler(this.btnkilepes_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.btntorles);
            this.panel3.Location = new System.Drawing.Point(195, 815);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(407, 100);
            this.panel3.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(137, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(132, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "Rendelés Törlése";
            // 
            // btntorles
            // 
            this.btntorles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btntorles.Location = new System.Drawing.Point(116, 53);
            this.btntorles.Name = "btntorles";
            this.btntorles.Size = new System.Drawing.Size(175, 44);
            this.btntorles.TabIndex = 10;
            this.btntorles.Text = "Rendelés Törlése";
            this.btntorles.UseVisualStyleBackColor = false;
            this.btntorles.Click += new System.EventHandler(this.btntorles_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.btnTetelhozzaadas);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.txdarab);
            this.panel1.Controls.Add(this.cbtermek);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cbtermektipus);
            this.panel1.Controls.Add(this.cbpizzameret);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Location = new System.Drawing.Point(1406, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(291, 261);
            this.panel1.TabIndex = 12;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label13.Location = new System.Drawing.Point(109, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(102, 25);
            this.label13.TabIndex = 16;
            this.label13.Text = "Rendelés";
            // 
            // btnTetelhozzaadas
            // 
            this.btnTetelhozzaadas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnTetelhozzaadas.Location = new System.Drawing.Point(70, 211);
            this.btnTetelhozzaadas.Name = "btnTetelhozzaadas";
            this.btnTetelhozzaadas.Size = new System.Drawing.Size(175, 44);
            this.btnTetelhozzaadas.TabIndex = 15;
            this.btnTetelhozzaadas.Text = "Tétel Hozzá Adása";
            this.btnTetelhozzaadas.UseVisualStyleBackColor = false;
            this.btnTetelhozzaadas.Click += new System.EventHandler(this.btnTetelhozzaadas_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(129, 144);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(86, 16);
            this.label11.TabIndex = 18;
            this.label11.Text = "Mennyiség:";
            // 
            // txdarab
            // 
            this.txdarab.Location = new System.Drawing.Point(230, 140);
            this.txdarab.Name = "txdarab";
            this.txdarab.Size = new System.Drawing.Size(55, 22);
            this.txdarab.TabIndex = 15;
            // 
            // cbtermek
            // 
            this.cbtermek.FormattingEnabled = true;
            this.cbtermek.Location = new System.Drawing.Point(62, 73);
            this.cbtermek.Name = "cbtermek";
            this.cbtermek.Size = new System.Drawing.Size(146, 24);
            this.cbtermek.TabIndex = 17;
            this.cbtermek.SelectedIndexChanged += new System.EventHandler(this.cbtermek_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(3, 76);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(64, 16);
            this.label10.TabIndex = 16;
            this.label10.Text = "Termék:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(3, 46);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(107, 16);
            this.label9.TabIndex = 15;
            this.label9.Text = "Termék Típus:";
            // 
            // cbtermektipus
            // 
            this.cbtermektipus.FormattingEnabled = true;
            this.cbtermektipus.Location = new System.Drawing.Point(116, 43);
            this.cbtermektipus.Name = "cbtermektipus";
            this.cbtermektipus.Size = new System.Drawing.Size(146, 24);
            this.cbtermektipus.TabIndex = 15;
            this.cbtermektipus.SelectedIndexChanged += new System.EventHandler(this.cbtermektipus_SelectedIndexChanged);
            // 
            // cbpizzameret
            // 
            this.cbpizzameret.FormattingEnabled = true;
            this.cbpizzameret.Location = new System.Drawing.Point(178, 109);
            this.cbpizzameret.Name = "cbpizzameret";
            this.cbpizzameret.Size = new System.Drawing.Size(107, 24);
            this.cbpizzameret.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(129, 112);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 16);
            this.label8.TabIndex = 14;
            this.label8.Text = "Méret:";
            // 
            // cbfizetesmod
            // 
            this.cbfizetesmod.FormattingEnabled = true;
            this.cbfizetesmod.Location = new System.Drawing.Point(135, 85);
            this.cbfizetesmod.Name = "cbfizetesmod";
            this.cbfizetesmod.Size = new System.Drawing.Size(164, 24);
            this.cbfizetesmod.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Rendelő Neve:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "fizetésmód:";
            // 
            // btnrogzites
            // 
            this.btnrogzites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnrogzites.Location = new System.Drawing.Point(3, 429);
            this.btnrogzites.Name = "btnrogzites";
            this.btnrogzites.Size = new System.Drawing.Size(175, 44);
            this.btnrogzites.TabIndex = 8;
            this.btnrogzites.Text = "Rendelés Rögzítése";
            this.btnrogzites.UseVisualStyleBackColor = false;
            this.btnrogzites.Click += new System.EventHandler(this.btnrogzites_Click);
            // 
            // btnmodositas
            // 
            this.btnmodositas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnmodositas.Location = new System.Drawing.Point(191, 432);
            this.btnmodositas.Name = "btnmodositas";
            this.btnmodositas.Size = new System.Drawing.Size(175, 44);
            this.btnmodositas.TabIndex = 9;
            this.btnmodositas.Text = "Rendelés Módosítása";
            this.btnmodositas.UseVisualStyleBackColor = false;
            this.btnmodositas.Click += new System.EventHandler(this.btnmodositas_Click);
            // 
            // cbfelhasznalo
            // 
            this.cbfelhasznalo.FormattingEnabled = true;
            this.cbfelhasznalo.Location = new System.Drawing.Point(135, 43);
            this.cbfelhasznalo.Name = "cbfelhasznalo";
            this.cbfelhasznalo.Size = new System.Drawing.Size(227, 24);
            this.cbfelhasznalo.TabIndex = 10;
            // 
            // dtrendelesido
            // 
            this.dtrendelesido.Location = new System.Drawing.Point(64, 138);
            this.dtrendelesido.Name = "dtrendelesido";
            this.dtrendelesido.Size = new System.Drawing.Size(261, 22);
            this.dtrendelesido.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(132, 119);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Rendelés Ideje:";
            // 
            // txosszeg
            // 
            this.txosszeg.Location = new System.Drawing.Point(21, 391);
            this.txosszeg.Name = "txosszeg";
            this.txosszeg.Size = new System.Drawing.Size(194, 22);
            this.txosszeg.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 375);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "fizetendő összeg:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.rtszallitasmegjegyzes);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txszallitasicim);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.txosszeg);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.dtrendelesido);
            this.panel2.Controls.Add(this.cbfelhasznalo);
            this.panel2.Controls.Add(this.btnmodositas);
            this.panel2.Controls.Add(this.btnrogzites);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cbfizetesmod);
            this.panel2.Location = new System.Drawing.Point(1006, 22);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(369, 479);
            this.panel2.TabIndex = 3;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label12.Location = new System.Drawing.Point(135, 9);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(159, 25);
            this.label12.TabIndex = 15;
            this.label12.Text = "Rendelő Adatai";
            // 
            // rtszallitasmegjegyzes
            // 
            this.rtszallitasmegjegyzes.Location = new System.Drawing.Point(186, 211);
            this.rtszallitasmegjegyzes.Name = "rtszallitasmegjegyzes";
            this.rtszallitasmegjegyzes.Size = new System.Drawing.Size(165, 147);
            this.rtszallitasmegjegyzes.TabIndex = 14;
            this.rtszallitasmegjegyzes.Text = "";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(18, 214);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(162, 16);
            this.label7.TabIndex = 13;
            this.label7.Text = "Szállítási Megjegyzes:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 177);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 16);
            this.label1.TabIndex = 12;
            this.label1.Text = "Szállítási Cím:";
            // 
            // txszallitasicim
            // 
            this.txszallitasicim.Location = new System.Drawing.Point(131, 174);
            this.txszallitasicim.Name = "txszallitasicim";
            this.txszallitasicim.Size = new System.Drawing.Size(194, 22);
            this.txszallitasicim.TabIndex = 11;
            // 
            // dgtetelek
            // 
            this.dgtetelek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgtetelek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tetelid,
            this.Termek_neve,
            this.tetelek_tipus,
            this.tetelek_meret,
            this.tetelek_mennyiseg,
            this.extra_feltet});
            this.dgtetelek.Location = new System.Drawing.Point(22, 614);
            this.dgtetelek.Name = "dgtetelek";
            this.dgtetelek.RowHeadersWidth = 51;
            this.dgtetelek.Size = new System.Drawing.Size(805, 186);
            this.dgtetelek.TabIndex = 19;
            // 
            // tetelid
            // 
            this.tetelid.HeaderText = "Tétel ID";
            this.tetelid.MinimumWidth = 6;
            this.tetelid.Name = "tetelid";
            this.tetelid.ReadOnly = true;
            this.tetelid.Width = 125;
            // 
            // Termek_neve
            // 
            this.Termek_neve.HeaderText = "Termék neve";
            this.Termek_neve.MinimumWidth = 6;
            this.Termek_neve.Name = "Termek_neve";
            this.Termek_neve.ReadOnly = true;
            this.Termek_neve.Width = 125;
            // 
            // tetelek_tipus
            // 
            this.tetelek_tipus.HeaderText = "Típus";
            this.tetelek_tipus.MinimumWidth = 6;
            this.tetelek_tipus.Name = "tetelek_tipus";
            this.tetelek_tipus.ReadOnly = true;
            this.tetelek_tipus.Width = 125;
            // 
            // tetelek_meret
            // 
            this.tetelek_meret.HeaderText = "Méret";
            this.tetelek_meret.MinimumWidth = 6;
            this.tetelek_meret.Name = "tetelek_meret";
            this.tetelek_meret.ReadOnly = true;
            this.tetelek_meret.Width = 125;
            // 
            // tetelek_mennyiseg
            // 
            this.tetelek_mennyiseg.HeaderText = "Mennyiség";
            this.tetelek_mennyiseg.MinimumWidth = 6;
            this.tetelek_mennyiseg.Name = "tetelek_mennyiseg";
            this.tetelek_mennyiseg.ReadOnly = true;
            this.tetelek_mennyiseg.Width = 125;
            // 
            // extra_feltet
            // 
            this.extra_feltet.HeaderText = "Extra Feltét";
            this.extra_feltet.MinimumWidth = 6;
            this.extra_feltet.Name = "extra_feltet";
            this.extra_feltet.ReadOnly = true;
            this.extra_feltet.Width = 125;
            // 
            // dgujtetelek
            // 
            this.dgujtetelek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgujtetelek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TermekTipus,
            this.TermekNev,
            this.MeretNev,
            this.egysegar,
            this.mennyiseg,
            this.osszeg});
            this.dgujtetelek.Location = new System.Drawing.Point(850, 589);
            this.dgujtetelek.Name = "dgujtetelek";
            this.dgujtetelek.RowHeadersWidth = 51;
            this.dgujtetelek.Size = new System.Drawing.Size(781, 220);
            this.dgujtetelek.TabIndex = 20;
            // 
            // TermekTipus
            // 
            this.TermekTipus.HeaderText = "Típus";
            this.TermekTipus.MinimumWidth = 6;
            this.TermekTipus.Name = "TermekTipus";
            this.TermekTipus.ReadOnly = true;
            this.TermekTipus.Width = 125;
            // 
            // TermekNev
            // 
            this.TermekNev.HeaderText = "Termék neve";
            this.TermekNev.MinimumWidth = 6;
            this.TermekNev.Name = "TermekNev";
            this.TermekNev.ReadOnly = true;
            this.TermekNev.Width = 125;
            // 
            // MeretNev
            // 
            this.MeretNev.HeaderText = "Méret";
            this.MeretNev.MinimumWidth = 6;
            this.MeretNev.Name = "MeretNev";
            this.MeretNev.ReadOnly = true;
            this.MeretNev.Width = 125;
            // 
            // egysegar
            // 
            this.egysegar.HeaderText = "Egység Ár";
            this.egysegar.MinimumWidth = 6;
            this.egysegar.Name = "egysegar";
            this.egysegar.ReadOnly = true;
            this.egysegar.Width = 125;
            // 
            // mennyiseg
            // 
            this.mennyiseg.HeaderText = "Mennyiség";
            this.mennyiseg.MinimumWidth = 6;
            this.mennyiseg.Name = "mennyiseg";
            this.mennyiseg.ReadOnly = true;
            this.mennyiseg.Width = 125;
            // 
            // osszeg
            // 
            this.osszeg.HeaderText = "Összeg";
            this.osszeg.MinimumWidth = 6;
            this.osszeg.Name = "osszeg";
            this.osszeg.ReadOnly = true;
            this.osszeg.Width = 125;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.White;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label15.Location = new System.Drawing.Point(1115, 552);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(278, 25);
            this.label15.TabIndex = 22;
            this.label15.Text = "Jelenlegi Rendelési Tételek";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.White;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label16.Location = new System.Drawing.Point(271, 586);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(292, 25);
            this.label16.TabIndex = 23;
            this.label16.Text = "Kiválasztott Rendelés Tételei";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Silver;
            this.panel4.Controls.Add(this.label14);
            this.panel4.Controls.Add(this.btntetelTorles);
            this.panel4.Location = new System.Drawing.Point(1027, 815);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(407, 100);
            this.panel4.TabIndex = 11;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(125, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(152, 16);
            this.label14.TabIndex = 10;
            this.label14.Text = "Kijelölt Tétel Törlése";
            // 
            // btntetelTorles
            // 
            this.btntetelTorles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btntetelTorles.Location = new System.Drawing.Point(116, 53);
            this.btntetelTorles.Name = "btntetelTorles";
            this.btntetelTorles.Size = new System.Drawing.Size(175, 44);
            this.btntetelTorles.TabIndex = 10;
            this.btntetelTorles.Text = "Tétel Törlése";
            this.btntetelTorles.UseVisualStyleBackColor = false;
            this.btntetelTorles.Click += new System.EventHandler(this.btntetelTorles_Click);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Silver;
            this.panel5.Controls.Add(this.lblExtraInfo);
            this.panel5.Controls.Add(this.label19);
            this.panel5.Controls.Add(this.clbpremiumfeltetek);
            this.panel5.Controls.Add(this.label18);
            this.panel5.Controls.Add(this.label17);
            this.panel5.Controls.Add(this.clbalapfeltetek);
            this.panel5.Location = new System.Drawing.Point(1406, 313);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(324, 243);
            this.panel5.TabIndex = 11;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label17.Location = new System.Drawing.Point(84, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(161, 25);
            this.label17.TabIndex = 19;
            this.label17.Text = "Kívánság Pizza";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(59, 31);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(86, 16);
            this.label18.TabIndex = 19;
            this.label18.Text = "Alap Feltét:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(31, 124);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(114, 16);
            this.label19.TabIndex = 20;
            this.label19.Text = "Prémium Feltét:";
            // 
            // lblExtraInfo
            // 
            this.lblExtraInfo.AutoSize = true;
            this.lblExtraInfo.Location = new System.Drawing.Point(3, 227);
            this.lblExtraInfo.Name = "lblExtraInfo";
            this.lblExtraInfo.Size = new System.Drawing.Size(71, 16);
            this.lblExtraInfo.TabIndex = 21;
            this.lblExtraInfo.Text = "Extra Info";
            // 
            // clbalapfeltetek
            // 
            this.clbalapfeltetek.FormattingEnabled = true;
            this.clbalapfeltetek.Location = new System.Drawing.Point(188, 28);
            this.clbalapfeltetek.Name = "clbalapfeltetek";
            this.clbalapfeltetek.Size = new System.Drawing.Size(120, 89);
            this.clbalapfeltetek.TabIndex = 22;
            // 
            // clbpremiumfeltetek
            // 
            this.clbpremiumfeltetek.FormattingEnabled = true;
            this.clbpremiumfeltetek.Location = new System.Drawing.Point(188, 138);
            this.clbpremiumfeltetek.Name = "clbpremiumfeltetek";
            this.clbpremiumfeltetek.Size = new System.Drawing.Size(120, 89);
            this.clbpremiumfeltetek.TabIndex = 23;
            // 
            // Frmrendelesek
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1777, 915);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.dgujtetelek);
            this.Controls.Add(this.dgtetelek);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnkilepes);
            this.Controls.Add(this.btnvissza);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgrendelesek);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Name = "Frmrendelesek";
            this.Text = "Frmrendelesek";
            this.Load += new System.EventHandler(this.Frmrendelesek_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgrendelesek)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgtetelek)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgujtetelek)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgrendelesek;
        private System.Windows.Forms.Button btnvissza;
        private System.Windows.Forms.Button btnkilepes;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btntorles;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cbpizzameret;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbfizetesmod;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnrogzites;
        private System.Windows.Forms.Button btnmodositas;
        private System.Windows.Forms.ComboBox cbfelhasznalo;
        private System.Windows.Forms.DateTimePicker dtrendelesido;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txosszeg;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txszallitasicim;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RichTextBox rtszallitasmegjegyzes;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbtermektipus;
        private System.Windows.Forms.ComboBox cbtermek;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txdarab;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnTetelhozzaadas;
        private System.Windows.Forms.DataGridView dgtetelek;
        private System.Windows.Forms.DataGridView dgujtetelek;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridViewTextBoxColumn tetelid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Termek_neve;
        private System.Windows.Forms.DataGridViewTextBoxColumn tetelek_tipus;
        private System.Windows.Forms.DataGridViewTextBoxColumn tetelek_meret;
        private System.Windows.Forms.DataGridViewTextBoxColumn tetelek_mennyiseg;
        private System.Windows.Forms.DataGridViewTextBoxColumn extra_feltet;
        private System.Windows.Forms.DataGridViewTextBoxColumn TermekTipus;
        private System.Windows.Forms.DataGridViewTextBoxColumn TermekNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn MeretNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn egysegar;
        private System.Windows.Forms.DataGridViewTextBoxColumn mennyiseg;
        private System.Windows.Forms.DataGridViewTextBoxColumn osszeg;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btntetelTorles;
        private System.Windows.Forms.DataGridViewTextBoxColumn rendeles_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn user_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn fizetesmod_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn rendeles_ido;
        private System.Windows.Forms.DataGridViewTextBoxColumn fizetendo_osszeg;
        private System.Windows.Forms.DataGridViewTextBoxColumn szallitasi_cim;
        private System.Windows.Forms.DataGridViewTextBoxColumn teljesites;
        private System.Windows.Forms.DataGridViewCheckBoxColumn teljesitve;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lblExtraInfo;
        private System.Windows.Forms.CheckedListBox clbalapfeltetek;
        private System.Windows.Forms.CheckedListBox clbpremiumfeltetek;
    }
}
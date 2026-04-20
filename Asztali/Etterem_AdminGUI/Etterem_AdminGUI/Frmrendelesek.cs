using abbufe;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Etterem_AdminGUI
{
    public partial class Frmrendelesek : Form
    {
        List<RendelesTetelItem> ujTetelek = new List<RendelesTetelItem>();

        public Frmrendelesek()
        {
            InitializeComponent();
        }

        bool KivansagPizza(string nev)
        {
            string szoveg = nev.ToLower();
            return szoveg.Contains("kívánság") || szoveg.Contains("kivansag");
        }

        void ExtraFeltetekTorlese()
        {
            for (int i = 0; i < clbalapfeltetek.Items.Count; i++)
                clbalapfeltetek.SetItemChecked(i, false);

            for (int i = 0; i < clbpremiumfeltetek.Items.Count; i++)
                clbpremiumfeltetek.SetItemChecked(i, false);
        }

        string ExtrasJsonOsszeallitas()
        {
            string alap = "";
            string premium = "";

            for (int i = 0; i < clbalapfeltetek.CheckedItems.Count; i++)
            {
                if (i > 0) alap += ",";
                alap += "\"" + clbalapfeltetek.CheckedItems[i].ToString().Replace("\"", "") + "\"";
            }

            for (int i = 0; i < clbpremiumfeltetek.CheckedItems.Count; i++)
            {
                if (i > 0) premium += ",";
                premium += "\"" + clbpremiumfeltetek.CheckedItems[i].ToString().Replace("\"", "") + "\"";
            }

            return "{\"alap\":[" + alap + "],\"premium\":[" + premium + "]}";
        }

        string TetelJsonOsszeallitas(RendelesTetelItem tetel)
        {
            string nev = tetel.TermekNev.Replace("\"", "").Replace("'", "''");
            string json = "{\"tipus\":\"" + tetel.TermekTipus +
                          "\",\"id\":" + tetel.TermekId +
                          ",\"nev\":\"" + nev + "\"";

            if (!string.IsNullOrEmpty(tetel.MeretNev))
            {
                json += ",\"meret\":\"" + tetel.MeretNev.Replace("\"", "").Replace("'", "''") + "\"";
            }

            if (!string.IsNullOrEmpty(tetel.ExtraFeltet))
            {
                json += ",\"extras\":" + tetel.ExtraFeltet;
            }

            json += "}";

            return json;
        }

        int extraArSzamolas()
        {
            int alapDb = clbalapfeltetek.CheckedItems.Count;
            int premiumDb = clbpremiumfeltetek.CheckedItems.Count;

            int fizetosAlap = 0;
            int fizetosPremium = 0;

            if (alapDb > 2)
                fizetosAlap = alapDb - 2;

            if (premiumDb > 1)
                fizetosPremium = premiumDb - 1;

            return (fizetosAlap * 150) + (fizetosPremium * 500);
        }

        void tablabetoltes()
        {
            dgrendelesek.Rows.Clear();

            string lekerdezes =
                "SELECT r.rendeles_id, u.nev, f.megnevezes, r.rendeles_ido, r.fizetendo_osszeg, r.teljesites, s.szallitasi_cim, s.megjegyzes " +
                "FROM rendelesek r " +
                "INNER JOIN user u ON r.felhasznalok_user_id = u.user_id " +
                "INNER JOIN fizetesmod f ON r.fizetesmod_id = f.fizetesmod_id " +
                "LEFT JOIN szallitas s ON r.rendeles_id = s.rendeles_id " +
                "ORDER BY r.rendeles_id";

            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                string teljesitesido = "";
                bool teljesitve = false;

                if (ab.Dr["teljesites"] != DBNull.Value)
                {
                    teljesitesido = Convert.ToDateTime(ab.Dr["teljesites"]).ToString("yyyy-MM-dd HH:mm:ss");
                    teljesitve = true;
                }

                dgrendelesek.Rows.Add(
                    ab.Dr["rendeles_id"],
                    ab.Dr["nev"],
                    ab.Dr["megnevezes"],
                    Convert.ToDateTime(ab.Dr["rendeles_ido"]).ToString("yyyy-MM-dd HH:mm:ss"),
                    ab.Dr["fizetendo_osszeg"],
                    ab.Dr["szallitasi_cim"].ToString(),
                    teljesitesido,
                    teljesitve
                );
            }

            ab.lezaras();
        }

        void extraFeltetekBetoltese()
        {
            clbalapfeltetek.Items.Clear();
            clbpremiumfeltetek.Items.Clear();

            clbalapfeltetek.Items.Add("Kukorica");
            clbalapfeltetek.Items.Add("Sajt");
            clbalapfeltetek.Items.Add("Gomba");
            clbalapfeltetek.Items.Add("Jalapeno");
            clbalapfeltetek.Items.Add("Olivabogyo");
            clbalapfeltetek.Items.Add("Paradicsom");

            clbpremiumfeltetek.Items.Add("Csirke");
            clbpremiumfeltetek.Items.Add("Sonka");
            clbpremiumfeltetek.Items.Add("Pepperoni");
            clbpremiumfeltetek.Items.Add("Bacon");

            clbalapfeltetek.Visible = false;
            clbpremiumfeltetek.Visible = false;
            lblExtraInfo.Visible = false;
        }

        void tetelekGridFrissites()
        {
            dgujtetelek.Rows.Clear();

            foreach (RendelesTetelItem tetel in ujTetelek)
            {
                dgujtetelek.Rows.Add(
                    tetel.TermekTipus,
                    tetel.TermekNev,
                    tetel.MeretNev,
                    tetel.EgysegAr,
                    tetel.Mennyiseg,
                    tetel.Osszeg
                );
            }

            osszegSzamolas();
        }

        void osszegSzamolas()
        {
            int osszeg = 0;

            foreach (RendelesTetelItem tetel in ujTetelek)
            {
                osszeg += tetel.Osszeg;
            }

            txosszeg.Text = osszeg.ToString();
        }

        void felhasznalokBetoltese()
        {
            cbfelhasznalo.Items.Clear();

            string lekerdezes = "SELECT nev FROM user ORDER BY nev";
            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                cbfelhasznalo.Items.Add(ab.Dr["nev"].ToString());
            }

            ab.lezaras();
        }

        void fizetesmodComboBetoltes()
        {
            cbfizetesmod.Items.Clear();

            string lekerdezes = "SELECT megnevezes FROM fizetesmod ORDER BY fizetesmod_id";
            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                cbfizetesmod.Items.Add(ab.Dr["megnevezes"].ToString());
            }

            ab.lezaras();
        }

        void termekTipusBetoltes()
        {
            cbtermektipus.Items.Clear();
            cbtermektipus.Items.Add("pizza");
            cbtermektipus.Items.Add("udito");
            cbtermektipus.Items.Add("desszert");
        }

        void termekekBetoltese()
        {
            cbtermek.Items.Clear();
            cbpizzameret.Items.Clear();

            if (cbtermektipus.SelectedIndex == -1)
                return;

            string tipus = cbtermektipus.Text.Trim();

            string lekerdezes = "SELECT pizza_id, pizza_neve FROM pizzak " +
                                "WHERE termek_tipus = '" + tipus + "' " +
                                "ORDER BY pizza_neve";

            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                cbtermek.Items.Add(new ComboItem
                {
                    Id = Convert.ToInt32(ab.Dr["pizza_id"]),
                    Nev = ab.Dr["pizza_neve"].ToString()
                });
            }

            ab.lezaras();

            cbpizzameret.Enabled = (tipus == "pizza");
        }

        void pizzaMeretekBetoltese()
        {
            cbpizzameret.Items.Clear();

            if (cbtermektipus.SelectedIndex == -1 || cbtermek.SelectedItem == null)
                return;

            if (cbtermektipus.Text != "pizza")
                return;

            ComboItem pizza = (ComboItem)cbtermek.SelectedItem;

            string lekerdezes = "SELECT pm.meret_id, m.meret_nev, pm.ar " +
                                "FROM pizzak_meretek pm " +
                                "INNER JOIN meretek m ON pm.meret_id = m.meret_id " +
                                "WHERE pm.pizza_id = '" + pizza.Id + "' " +
                                "ORDER BY pm.meret_id";

            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                cbpizzameret.Items.Add(new MeretItem
                {
                    Id = Convert.ToInt32(ab.Dr["meret_id"]),
                    Nev = ab.Dr["meret_nev"].ToString(),
                    Ar = Convert.ToInt32(ab.Dr["ar"])
                });
            }

            ab.lezaras();
        }

        int termekArLekerdezes(int termekId)
        {
            string lekerdezes = "SELECT ar FROM pizzak WHERE pizza_id = '" + termekId + "'";
            Adatbazis ab = new Adatbazis(lekerdezes);

            int ar = 0;

            if (ab.Dr.Read() && ab.Dr["ar"] != DBNull.Value)
            {
                ar = Convert.ToInt32(ab.Dr["ar"]);
            }

            ab.lezaras();
            return ar;
        }

        void tetelekBetolteseEsListaFrissites(int rendelesId)
        {
            dgtetelek.Rows.Clear();
            ujTetelek.Clear();
            dgujtetelek.Rows.Clear();

            string lekerdezes =
                "SELECT rt.rendelesi_tetel_id, p.pizza_neve, p.termek_tipus, m.meret_id, m.meret_nev, rt.mennyiseg, rt.extra_feltet, " +
                "CASE WHEN pm.ar IS NOT NULL THEN pm.ar ELSE p.ar END AS egysegar, rt.termek_id " +
                "FROM rendelesi_tetelek rt " +
                "INNER JOIN pizzak p ON rt.termek_id = p.pizza_id " +
                "LEFT JOIN meretek m ON rt.meret_id = m.meret_id " +
                "LEFT JOIN pizzak_meretek pm ON rt.termek_id = pm.pizza_id AND rt.meret_id = pm.meret_id " +
                "WHERE rt.rendeles_id = '" + rendelesId + "' " +
                "ORDER BY rt.rendelesi_tetel_id";

            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                dgtetelek.Rows.Add(
                    ab.Dr["rendelesi_tetel_id"],
                    ab.Dr["pizza_neve"],
                    ab.Dr["termek_tipus"],
                    ab.Dr["meret_nev"].ToString(),
                    ab.Dr["mennyiseg"],
                    ab.Dr["extra_feltet"].ToString()
                );

                RendelesTetelItem ujTetel = new RendelesTetelItem();
                ujTetel.TermekId = Convert.ToInt32(ab.Dr["termek_id"]);
                ujTetel.TermekNev = ab.Dr["pizza_neve"].ToString();
                ujTetel.TermekTipus = ab.Dr["termek_tipus"].ToString();
                ujTetel.MeretNev = ab.Dr["meret_nev"].ToString();
                ujTetel.Mennyiseg = Convert.ToInt32(ab.Dr["mennyiseg"]);
                ujTetel.ExtraFeltet = ab.Dr["extra_feltet"].ToString();

                if (ab.Dr["meret_id"] != DBNull.Value)
                    ujTetel.MeretId = Convert.ToInt32(ab.Dr["meret_id"]);
                else
                    ujTetel.MeretId = null;

                if (ab.Dr["egysegar"] != DBNull.Value)
                    ujTetel.EgysegAr = Convert.ToInt32(ab.Dr["egysegar"]);
                else
                    ujTetel.EgysegAr = 0;

                ujTetelek.Add(ujTetel);
            }

            ab.lezaras();

            tetelekGridFrissites();
        }

        void mezokTorlese()
        {
            cbfelhasznalo.SelectedIndex = -1;
            cbfizetesmod.SelectedIndex = -1;
            cbtermektipus.SelectedIndex = -1;
            cbtermek.Items.Clear();
            cbpizzameret.Items.Clear();
            cbpizzameret.Enabled = false;

            txdarab.Clear();
            txszallitasicim.Clear();
            rtszallitasmegjegyzes.Clear();
            txosszeg.Clear();

            dtrendelesido.Value = DateTime.Now;

            ujTetelek.Clear();
            dgujtetelek.Rows.Clear();
            dgtetelek.Rows.Clear();

            ExtraFeltetekTorlese();
            clbalapfeltetek.Visible = false;
            clbpremiumfeltetek.Visible = false;
            lblExtraInfo.Visible = false;
        }

        private void Frmrendelesek_Load(object sender, EventArgs e)
        {
            dgrendelesek.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgrendelesek.MultiSelect = false;

            cbfelhasznalo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbfizetesmod.DropDownStyle = ComboBoxStyle.DropDownList;
            cbtermektipus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbtermek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbpizzameret.DropDownStyle = ComboBoxStyle.DropDownList;
            cbpizzameret.Enabled = false;

            dtrendelesido.Value = DateTime.Now;

            cbtermektipus.SelectedIndexChanged += cbtermektipus_SelectedIndexChanged;
            cbtermek.SelectedIndexChanged += cbtermek_SelectedIndexChanged;

            tablabetoltes();
            felhasznalokBetoltese();
            fizetesmodComboBetoltes();
            termekTipusBetoltes();
            extraFeltetekBetoltese();
        }

        private void btnrogzites_Click(object sender, EventArgs e)
        {
            if (cbfelhasznalo.SelectedIndex == -1)
            {
                MessageBox.Show("Válasszon felhasználót!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cbfizetesmod.SelectedIndex == -1)
            {
                MessageBox.Show("Válasszon fizetési módot!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txszallitasicim.TextLength == 0)
            {
                MessageBox.Show("Adja meg a szállítási címet!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ujTetelek.Count == 0)
            {
                MessageBox.Show("Nincs hozzáadott rendelési tétel!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string userlekerdezes = "SELECT user_id FROM user WHERE nev = '" + cbfelhasznalo.Text + "'";
            Adatbazis ab1 = new Adatbazis(userlekerdezes);
            ab1.Dr.Read();
            string userid = ab1.Dr["user_id"].ToString();
            ab1.lezaras();

            string fizeteslekerdezes = "SELECT fizetesmod_id FROM fizetesmod WHERE megnevezes = '" + cbfizetesmod.Text + "'";
            Adatbazis ab2 = new Adatbazis(fizeteslekerdezes);
            ab2.Dr.Read();
            string fizetesmodid = ab2.Dr["fizetesmod_id"].ToString();
            ab2.lezaras();

            string beszurRendeles =
                "INSERT INTO rendelesek (felhasznalok_user_id, fizetesmod_id, rendeles_ido, fizetendo_osszeg, teljesites) VALUES ('" +
                userid + "','" +
                fizetesmodid + "','" +
                dtrendelesido.Value.ToString("yyyy-MM-dd HH:mm:ss") + "','" +
                txosszeg.Text + "', NULL)";

            Adatbazis ab = new Adatbazis(beszurRendeles);
            ab.lezaras();

            string idlekerdezes = "SELECT MAX(rendeles_id) AS utolso FROM rendelesek";
            Adatbazis ab3 = new Adatbazis(idlekerdezes);
            ab3.Dr.Read();
            int rendelesid = Convert.ToInt32(ab3.Dr["utolso"]);
            ab3.lezaras();

            foreach (RendelesTetelItem tetel in ujTetelek)
            {
                string meretIdErtek = "NULL";

                if (tetel.MeretId.HasValue)
                    meretIdErtek = "'" + tetel.MeretId.Value + "'";

                string extraFeltetJson;
                if (!string.IsNullOrEmpty(tetel.ExtraFeltet))
                {
                    extraFeltetJson = tetel.ExtraFeltet;
                }
                else
                {
                    extraFeltetJson = "{\"tipus\":\"" + tetel.TermekTipus +
                                      "\",\"id\":" + tetel.TermekId +
                                      ",\"nev\":\"" + tetel.TermekNev.Replace("'", "''") + "\"}";
                }

                string beszurTetel =
                    "INSERT INTO rendelesi_tetelek (rendeles_id, termek_id, meret_id, extra_feltet, mennyiseg) VALUES ('" +
                    rendelesid + "','" +
                    tetel.TermekId + "', " +
                    meretIdErtek + ", '" +
                    extraFeltetJson.Replace("'", "''") + "', '" +
                    tetel.Mennyiseg + "')";

                Adatbazis abTetel = new Adatbazis(beszurTetel);
                abTetel.lezaras();
            }

            string szallitasiCim = txszallitasicim.Text.Replace("'", "''");
            string szallitasMegjegyzes = rtszallitasmegjegyzes.Text.Replace("'", "''");

            string beszurSzallitas =
                "INSERT INTO szallitas (szallitasi_cim, megjegyzes, rendeles_id, felhasznalok_user_id) VALUES ('" +
                szallitasiCim + "', '" +
                szallitasMegjegyzes + "', '" +
                rendelesid + "', '" +
                userid + "')";

            Adatbazis ab4 = new Adatbazis(beszurSzallitas);
            ab4.lezaras();

            MessageBox.Show("A rendelés rögzítve lett!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

            mezokTorlese();
            tablabetoltes();
        }

        private void btntetelTorles_Click(object sender, EventArgs e)
        {
            if (dgujtetelek.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nincs kijelölt tétel!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int index = dgujtetelek.SelectedRows[0].Index;
            ujTetelek.RemoveAt(index);
            tetelekGridFrissites();
        }

        private void btntorles_Click(object sender, EventArgs e)
        {
            if (dgrendelesek.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nincs kijelölt sor!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int id = Convert.ToInt32(dgrendelesek.SelectedRows[0].Cells[0].Value);

            string lekerdezes = "DELETE FROM rendelesek WHERE rendeles_id = '" + id + "'";
            Adatbazis ab = new Adatbazis(lekerdezes);
            ab.lezaras();

            MessageBox.Show("A rendelés törölve lett!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

            tablabetoltes();
            dgtetelek.Rows.Clear();
            dgujtetelek.Rows.Clear();
            ujTetelek.Clear();
        }

        private void btnvissza_Click(object sender, EventArgs e)
        {
            frmfomenu displayMainForm = new frmfomenu();
            displayMainForm.Show();
            this.Close();
        }

        private void btnkilepes_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnTetelhozzaadas_Click(object sender, EventArgs e)
        {
            if (cbtermektipus.SelectedIndex == -1)
            {
                MessageBox.Show("Válasszon típust!");
                return;
            }

            if (cbtermek.SelectedItem == null)
            {
                MessageBox.Show("Válasszon terméket!");
                return;
            }

            if (txdarab.TextLength == 0)
            {
                MessageBox.Show("Adjon meg mennyiséget!");
                return;
            }

            int db;
            if (!int.TryParse(txdarab.Text, out db) || db <= 0)
            {
                MessageBox.Show("A mennyiség csak pozitív szám lehet!");
                return;
            }

            string tipus = cbtermektipus.Text;
            ComboItem termek = (ComboItem)cbtermek.SelectedItem;

            RendelesTetelItem ujTetel = new RendelesTetelItem();
            ujTetel.TermekId = termek.Id;
            ujTetel.TermekNev = termek.Nev;
            ujTetel.TermekTipus = tipus;
            ujTetel.Mennyiseg = db;
            ujTetel.ExtraFeltet = "";

            if (tipus == "pizza")
            {
                if (cbpizzameret.SelectedItem == null)
                {
                    MessageBox.Show("Válassz méretet!");
                    return;
                }

                MeretItem meret = (MeretItem)cbpizzameret.SelectedItem;
                ujTetel.MeretId = meret.Id;
                ujTetel.MeretNev = meret.Nev;

                int veglegesAr = meret.Ar;

                if (KivansagPizza(termek.Nev))
                {
                    string extras = ExtrasJsonOsszeallitas();
                    ujTetel.ExtraFeltet = extras;
                    veglegesAr += extraArSzamolas();
                }

                ujTetel.EgysegAr = veglegesAr;
            }
            else
            {
                ujTetel.MeretId = null;
                ujTetel.MeretNev = "";
                ujTetel.EgysegAr = termekArLekerdezes(termek.Id);
            }

            ujTetelek.Add(ujTetel);
            tetelekGridFrissites();

            cbtermektipus.SelectedIndex = -1;
            cbtermek.Items.Clear();
            cbpizzameret.Items.Clear();
            cbpizzameret.Enabled = false;
            txdarab.Clear();

            ExtraFeltetekTorlese();
            clbalapfeltetek.Visible = false;
            clbpremiumfeltetek.Visible = false;
            lblExtraInfo.Visible = false;
        }

        private void dgrendelesek_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == 7)
            {
                int id = Convert.ToInt32(dgrendelesek.Rows[e.RowIndex].Cells[0].Value);
                bool teljesitve = Convert.ToBoolean(dgrendelesek.Rows[e.RowIndex].Cells[7].Value);

                string lekerdezes;

                if (teljesitve)
                    lekerdezes = "UPDATE rendelesek SET teljesites = NOW() WHERE rendeles_id = '" + id + "'";
                else
                    lekerdezes = "UPDATE rendelesek SET teljesites = NULL WHERE rendeles_id = '" + id + "'";

                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.lezaras();

                tablabetoltes();
            }
        }

        private void dgrendelesek_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgrendelesek.IsCurrentCellDirty)
            {
                dgrendelesek.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgrendelesek_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow sor = dgrendelesek.Rows[e.RowIndex];
                int rendelesId = Convert.ToInt32(sor.Cells[0].Value);

                cbfelhasznalo.Text = sor.Cells[1].Value.ToString();
                cbfizetesmod.Text = sor.Cells[2].Value.ToString();
                dtrendelesido.Value = Convert.ToDateTime(sor.Cells[3].Value);
                txosszeg.Text = sor.Cells[4].Value.ToString();
                txszallitasicim.Text = sor.Cells[5].Value.ToString();

                string lekerdezes = "SELECT megjegyzes FROM szallitas WHERE rendeles_id = '" + rendelesId + "'";
                Adatbazis ab = new Adatbazis(lekerdezes);

                if (ab.Dr.Read())
                    rtszallitasmegjegyzes.Text = ab.Dr["megjegyzes"].ToString();
                else
                    rtszallitasmegjegyzes.Clear();

                ab.lezaras();

                tetelekBetolteseEsListaFrissites(rendelesId);
            }
        }

        private void cbtermek_SelectedIndexChanged(object sender, EventArgs e)
        {
            pizzaMeretekBetoltese();

            if (cbtermek.SelectedItem != null && cbtermektipus.Text == "pizza")
            {
                ComboItem termek = (ComboItem)cbtermek.SelectedItem;

                if (KivansagPizza(termek.Nev))
                {
                    clbalapfeltetek.Visible = true;
                    clbpremiumfeltetek.Visible = true;
                    lblExtraInfo.Visible = true;
                    lblExtraInfo.Text = "2 alap feltét és 1 prémium feltét ingyenes";
                }
                else
                {
                    clbalapfeltetek.Visible = false;
                    clbpremiumfeltetek.Visible = false;
                    lblExtraInfo.Visible = false;
                    ExtraFeltetekTorlese();
                }
            }
            else
            {
                clbalapfeltetek.Visible = false;
                clbpremiumfeltetek.Visible = false;
                lblExtraInfo.Visible = false;
                ExtraFeltetekTorlese();
            }
        }

        private void cbtermektipus_SelectedIndexChanged(object sender, EventArgs e)
        {
            termekekBetoltese();
        }

        private void btnmodositas_Click(object sender, EventArgs e)
        {
            if (dgrendelesek.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nincs kiválasztott rendelés!");
                return;
            }

            int rendelesId = Convert.ToInt32(dgrendelesek.SelectedRows[0].Cells[0].Value);

            if (cbfelhasznalo.SelectedIndex == -1)
            {
                MessageBox.Show("Válasszon felhasználót!");
                return;
            }

            if (cbfizetesmod.SelectedIndex == -1)
            {
                MessageBox.Show("Válasszon fizetési módot!");
                return;
            }

            if (txszallitasicim.TextLength == 0)
            {
                MessageBox.Show("Adja meg a szállítási címet!");
                return;
            }

            if (ujTetelek.Count == 0)
            {
                MessageBox.Show("Nincs rendelési tétel!");
                return;
            }

            string userlekerdezes = "SELECT user_id FROM user WHERE nev = '" + cbfelhasznalo.Text + "'";
            Adatbazis ab1 = new Adatbazis(userlekerdezes);
            ab1.Dr.Read();
            string userid = ab1.Dr["user_id"].ToString();
            ab1.lezaras();

            string fizeteslekerdezes = "SELECT fizetesmod_id FROM fizetesmod WHERE megnevezes = '" + cbfizetesmod.Text + "'";
            Adatbazis ab2 = new Adatbazis(fizeteslekerdezes);
            ab2.Dr.Read();
            string fizetesmodid = ab2.Dr["fizetesmod_id"].ToString();
            ab2.lezaras();

            string updateRendeles =
                "UPDATE rendelesek SET " +
                "felhasznalok_user_id = '" + userid + "', " +
                "fizetesmod_id = '" + fizetesmodid + "', " +
                "rendeles_ido = '" + dtrendelesido.Value.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                "fizetendo_osszeg = '" + txosszeg.Text + "' " +
                "WHERE rendeles_id = '" + rendelesId + "'";

            new Adatbazis(updateRendeles).lezaras();

            string torles = "DELETE FROM rendelesi_tetelek WHERE rendeles_id = '" + rendelesId + "'";
            new Adatbazis(torles).lezaras();

            foreach (RendelesTetelItem tetel in ujTetelek)
            {
                string meretIdErtek = "NULL";

                if (tetel.MeretId.HasValue)
                    meretIdErtek = "'" + tetel.MeretId.Value + "'";

                string extraJson;
                if (!string.IsNullOrEmpty(tetel.ExtraFeltet))
                {
                    extraJson = tetel.ExtraFeltet;
                }
                else
                {
                    extraJson = "{\"tipus\":\"" + tetel.TermekTipus +
                                "\",\"id\":" + tetel.TermekId +
                                ",\"nev\":\"" + tetel.TermekNev.Replace("'", "''") + "\"}";
                }

                string beszurTetel =
                    "INSERT INTO rendelesi_tetelek (rendeles_id, termek_id, meret_id, extra_feltet, mennyiseg) VALUES ('" +
                    rendelesId + "','" +
                    tetel.TermekId + "', " +
                    meretIdErtek + ", '" +
                    extraJson.Replace("'", "''") + "', '" +
                    tetel.Mennyiseg + "')";

                new Adatbazis(beszurTetel).lezaras();
            }

            string cim = txszallitasicim.Text.Replace("'", "''");
            string megj = rtszallitasmegjegyzes.Text.Replace("'", "''");

            string updateSzallitas =
                "UPDATE szallitas SET " +
                "szallitasi_cim = '" + cim + "', " +
                "megjegyzes = '" + megj + "', " +
                "felhasznalok_user_id = '" + userid + "' " +
                "WHERE rendeles_id = '" + rendelesId + "'";

            new Adatbazis(updateSzallitas).lezaras();

            MessageBox.Show("Módosítás sikeres!");

            tablabetoltes();
            tetelekBetolteseEsListaFrissites(rendelesId);
        }
    }
}
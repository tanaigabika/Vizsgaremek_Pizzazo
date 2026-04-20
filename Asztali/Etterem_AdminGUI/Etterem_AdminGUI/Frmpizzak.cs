using abbufe;
using System;
using System.Windows.Forms;
namespace Etterem_AdminGUI
{
    public partial class Frmtermekek : Form
    {
        public Frmtermekek()
        {
            InitializeComponent();
        }
        //betoltesek
        void tipusBetoltes()
        {
            cbtipus.Items.Clear();
            cbtipus.Items.Add("összes");
            cbtipus.Items.Add("pizza");
            cbtipus.Items.Add("udito");
            cbtipus.Items.Add("desszert");
            cbtipus.SelectedIndex = 0;
        }
        void tablabetoltes()
        {
            dgtermekek.Rows.Clear();
            string feltetel = " WHERE 1=1 ";
            if (cbtipus.SelectedIndex > 0)
            {
                feltetel += " AND termek_tipus = '" + cbtipus.Text + "' ";
            }
            if (txkeres.TextLength > 0)
            {
                feltetel += " AND pizza_neve LIKE '%" + txkeres.Text.Replace("'", "''") + "%' ";
            }
            string lekerdezes = "SELECT pizza_id, pizza_neve, termek_tipus, ar, leiras " +
                                "FROM pizzak " +
                                feltetel +
                                "ORDER BY pizza_id";
            Adatbazis ab = new Adatbazis(lekerdezes);
            while (ab.Dr.Read())
            {
                string ar = "";
                if (ab.Dr["ar"] != DBNull.Value)
                    ar = ab.Dr["ar"].ToString();
                dgtermekek.Rows.Add(
                    ab.Dr["pizza_id"],
                    ab.Dr["pizza_neve"],
                    ab.Dr["termek_tipus"],
                    ar,
                    ab.Dr["leiras"].ToString()
                );
            }
            ab.lezaras();
        }
        void meretekBetoltese(int termekId)
        {
            dgmeretek.Rows.Clear();
            string lekerdezes = "SELECT pm.pizza_meret_id, m.meret_nev, pm.ar " +
                                "FROM pizzak_meretek pm " +
                                "INNER JOIN meretek m ON pm.meret_id = m.meret_id " +
                                "WHERE pm.pizza_id = '" + termekId + "' " +
                                "ORDER BY pm.meret_id";
            Adatbazis ab = new Adatbazis(lekerdezes);
            while (ab.Dr.Read())
            {
                dgmeretek.Rows.Add(
                    ab.Dr["pizza_meret_id"],
                    ab.Dr["meret_nev"],
                    ab.Dr["ar"]
                );
            }
            ab.lezaras();
        }
        void rogzitesTipusBetoltes()
        {
            cbtipusrogzites.Items.Clear();
            cbtipusrogzites.Items.Add("pizza");
            cbtipusrogzites.Items.Add("udito");
            cbtipusrogzites.Items.Add("desszert");
        }
        private void Frmtermekek_Load(object sender, EventArgs e)
        {
            dgtermekek.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgtermekek.MultiSelect = false;
            dgmeretek.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgmeretek.MultiSelect = false;
            cbtipus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbtipusrogzites.DropDownStyle = ComboBoxStyle.DropDownList;
            tipusBetoltes();
            rogzitesTipusBetoltes();
            tablabetoltes();
        }
        //
        void mezokTorlese()
        {
            txnev.Clear();
            rtleiras.Clear();
            txar.Clear();
            txar25.Clear();
            txar32.Clear();
            txar45.Clear();
            cbtipusrogzites.SelectedIndex = -1;
            dgmeretek.Rows.Clear();
            txar.Enabled = true;
            txar25.Enabled = false;
            txar32.Enabled = false;
            txar45.Enabled = false;
        }
        void tipusSzerintFelulet()
        {
            if (cbtipus.Text == "pizza")
            {
                txar.Clear();
                txar.Enabled = false;
            }
            else if (cbtipus.Text == "udito" || cbtipus.Text == "desszert")
            {
                txar.Enabled = true;
            }
            else
            {
                txar.Enabled = true;
            }
        }
        void rogzitesTipusSzerintFelulet()
        {
            if (cbtipusrogzites.Text == "pizza")
            {
                txar.Clear();
                txar.Enabled = false;
            }
            else if (cbtipusrogzites.Text == "udito" || cbtipusrogzites.Text == "desszert")
            {
                txar.Enabled = true;
            }
            else
            {
                txar.Enabled = true;
            }

            bool pizza = cbtipusrogzites.Text == "pizza";
            txar.Enabled = !pizza;
            txar25.Enabled = pizza;
            txar32.Enabled = pizza;
            txar45.Enabled = pizza;
            if (pizza)
            {
                txar.Clear();
            }
            else
            {
                txar25.Clear();
                txar32.Clear();
                txar45.Clear();
            }
        }


        //combo_box
        private void cbtipus_SelectedIndexChanged(object sender, EventArgs e)
        {
            tipusSzerintFelulet();
            tablabetoltes();
        }
        private void cbtipusrogzites_SelectedIndexChanged(object sender, EventArgs e)
        {
            rogzitesTipusSzerintFelulet();        
        }
        //
        private void txkeres_TextChanged(object sender, EventArgs e)
        {
            tablabetoltes();
        }
        private void dgtermekek_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow sor = dgtermekek.Rows[e.RowIndex];
                int termekId = Convert.ToInt32(sor.Cells[0].Value);
                string tipus = sor.Cells[2].Value.ToString();
                txnev.Text = sor.Cells[1].Value.ToString();
                cbtipusrogzites.Text = tipus;
                txar.Text = sor.Cells[3].Value.ToString();
                rtleiras.Text = sor.Cells[4].Value.ToString();
                rogzitesTipusSzerintFelulet();
                if (tipus == "pizza")
                {
                    meretekBetoltese(termekId);
                }
                else
                {
                    dgmeretek.Rows.Clear();
                }
            }
        }
        //gombok
        private void btnrogzites_Click(object sender, EventArgs e)
        {
            if (txnev.TextLength == 0)
            {
                MessageBox.Show("Adja meg a termék nevét!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txnev.Focus();
                return;
            }
            if (cbtipusrogzites.SelectedIndex == -1)
            {
                MessageBox.Show("Válasszon terméktípust!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbtipusrogzites.Focus();
                return;
            }
            string nev = txnev.Text.Replace("'", "''");
            string leiras = rtleiras.Text.Replace("'", "''");
            string tipus = cbtipusrogzites.Text;
            if (tipus == "pizza")
            {
                int ar25, ar32, ar45;
                if (!int.TryParse(txar25.Text, out ar25) ||
                    !int.TryParse(txar32.Text, out ar32) ||
                    !int.TryParse(txar45.Text, out ar45))
                {
                    MessageBox.Show("Pizzánál mindhárom méret árát meg kell adni!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string beszurPizza = "INSERT INTO pizzak (pizza_neve, leiras, ar, termek_tipus) VALUES ('" +
                                     nev + "', '" +
                                     leiras + "', NULL, 'pizza')";
                Adatbazis ab = new Adatbazis(beszurPizza);
                ab.lezaras();
                string idLekerdezes = "SELECT MAX(pizza_id) AS utolso FROM pizzak";
                Adatbazis ab2 = new Adatbazis(idLekerdezes);
                ab2.Dr.Read();
                int pizzaId = Convert.ToInt32(ab2.Dr["utolso"]);
                ab2.lezaras();
                string meret25 = "INSERT INTO pizzak_meretek (pizza_id, meret_id, ar) VALUES ('" + pizzaId + "', '1', '" + ar25 + "')";
                string meret32 = "INSERT INTO pizzak_meretek (pizza_id, meret_id, ar) VALUES ('" + pizzaId + "', '2', '" + ar32 + "')";
                string meret45 = "INSERT INTO pizzak_meretek (pizza_id, meret_id, ar) VALUES ('" + pizzaId + "', '3', '" + ar45 + "')";
                Adatbazis ab3 = new Adatbazis(meret25);
                ab3.lezaras();
                Adatbazis ab4 = new Adatbazis(meret32);
                ab4.lezaras();
                Adatbazis ab5 = new Adatbazis(meret45);
                ab5.lezaras();
            }
            else
            {
                int ar;
                if (!int.TryParse(txar.Text, out ar))
                {
                    MessageBox.Show("Adja meg helyesen az árat!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txar.Focus();
                    return;
                }
                string lekerdezes = "INSERT INTO pizzak (pizza_neve, leiras, ar, termek_tipus) VALUES ('" +
                                    nev + "', '" +
                                    leiras + "', '" +
                                    ar + "', '" +
                                    tipus + "')";
                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.lezaras();
            }
            MessageBox.Show("A termék rögzítve lett!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            mezokTorlese();
            tablabetoltes();
        }
        private void btnmodositas_Click(object sender, EventArgs e)
        {
            if (dgtermekek.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nincs kijelölt termék!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int termekId = Convert.ToInt32(dgtermekek.SelectedRows[0].Cells[0].Value);
            if (txnev.TextLength == 0)
            {
                MessageBox.Show("Adja meg a termék nevét!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txnev.Focus();
                return;
            }
            if (cbtipusrogzites.SelectedIndex == -1)
            {
                MessageBox.Show("Válasszon terméktípust!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbtipus.Focus();
                return;
            }
            string nev = txnev.Text.Replace("'", "''");
            string leiras = rtleiras.Text.Replace("'", "''");
            string tipus = cbtipusrogzites.Text;
            string arResz = "ar = NULL";
            if (tipus != "pizza")
            {
                int ar;
                if (!int.TryParse(txar.Text, out ar))
                {
                    MessageBox.Show("Az ár csak szám lehet!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txar.Focus();
                    return;
                }
                arResz = "ar = '" + ar + "'";
            }
            string lekerdezes = "UPDATE pizzak SET " +
                                "pizza_neve = '" + nev + "', " +
                                "leiras = '" + leiras + "', " +
                                arResz + ", " +
                                "termek_tipus = '" + tipus + "' " +
                                "WHERE pizza_id = '" + termekId + "'";
            Adatbazis ab = new Adatbazis(lekerdezes);
            ab.lezaras();
            MessageBox.Show("A termék módosítva lett!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            mezokTorlese();
            tablabetoltes();
        }
        private void btntorles_Click(object sender, EventArgs e)
        {
            if (dgtermekek.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nincs kijelölt termék!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult valasz = MessageBox.Show(
                "Biztosan törölni szeretné a kijelölt terméket?",
                "Megerősítés",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (valasz == DialogResult.Yes)
            {
                int termekId = Convert.ToInt32(dgtermekek.SelectedRows[0].Cells[0].Value);
                string lekerdezes = "DELETE FROM pizzak WHERE pizza_id = '" + termekId + "'";
                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.lezaras();
                MessageBox.Show("A termék törölve lett!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mezokTorlese();
                tablabetoltes();
            }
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
        //

    }
}
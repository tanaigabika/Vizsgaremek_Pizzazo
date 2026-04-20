using abbufe;
using System;
using System.Windows.Forms;

namespace Etterem_AdminGUI
{
    public partial class Frmfoglalasok : Form
    {
        public Frmfoglalasok()
        {
            InitializeComponent();
        }

        //betoltesek
        void idoBetoltes()
        {
            cbido.Items.Clear();

            cbido.Items.Add("11:00");
            cbido.Items.Add("12:00");
            cbido.Items.Add("13:00");
            cbido.Items.Add("14:00");
            cbido.Items.Add("15:00");
            cbido.Items.Add("16:00");
            cbido.Items.Add("17:00");
            cbido.Items.Add("18:00");
            cbido.Items.Add("19:00");
            cbido.Items.Add("20:00");
            cbido.Items.Add("21:00");
        }
        void tablabetoltes()
        {
            dgfoglalas.Rows.Clear();

            string kereses = "";

            if (txkeresnev.TextLength > 0)
            {
                kereses = " WHERE u.nev LIKE '%" + txkeresnev.Text + "%' " +
                          "OR u.telefonszam LIKE '%" + txkeresnev.Text + "%' ";
            }

            string lekerdezes = "SELECT a.foglalas_id, a.fo_menny, a.mikor, a.megjegyzes, a.elfogadasi_statusz, u.nev, u.telefonszam " +
                                "FROM asztalfoglalas a " +
                                "INNER JOIN user u ON a.felhasznalok_user_id = u.user_id " +
                                kereses +
                                " ORDER BY a.foglalas_id";

            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                DateTime mikor = Convert.ToDateTime(ab.Dr["mikor"]);
                bool megerositve = Convert.ToBoolean(ab.Dr["elfogadasi_statusz"]);

                dgfoglalas.Rows.Add(
                    ab.Dr["foglalas_id"],
                    ab.Dr["fo_menny"],
                    ab.Dr["nev"],
                    ab.Dr["telefonszam"],
                    mikor.ToString("yyyy-MM-dd HH:mm"),
                    ab.Dr["megjegyzes"].ToString(),
                    megerositve
                );
            }

            ab.lezaras();
        }
        private void Frmfoglalasok_Load(object sender, EventArgs e)
        {
            dtdatum.Format = DateTimePickerFormat.Short;
            dtdatum.MinDate = DateTime.Today;
            dtdatum.Value = DateTime.Today;

            cbido.DropDownStyle = ComboBoxStyle.DropDownList;
            idoBetoltes();

            dgfoglalas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgfoglalas.MultiSelect = false;

            tablabetoltes();
        }
        //
        //textboxok
        private void txfomenny_TextChanged(object sender, EventArgs e)
        {
            if (txfomenny.TextLength > 0)
            {
                try
                {
                    Convert.ToInt32(txfomenny.Text);
                }
                catch
                {
                    MessageBox.Show("Számot adjon meg!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txfomenny.Clear();
                    txfomenny.Focus();
                }
            }
        }
        private void txkeresnev_TextChanged(object sender, EventArgs e)
        {
            tablabetoltes();
        }
        private void txnev_Leave(object sender, EventArgs e)
        {
            {
                if (txnev.TextLength == 0)
                    return;
                string lekerdezes = "SELECT telefonszam FROM user WHERE nev = '" + txnev.Text + "'";
                Adatbazis ab = new Adatbazis(lekerdezes);
                if (ab.Dr.Read())
                {
                    txtelefonszam.Text = ab.Dr["telefonszam"].ToString();
                }
                ab.lezaras();
            }
        }
        //
        //gombok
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
        private void btnRogzites_Click(object sender, EventArgs e)
        {
      
            if (txfomenny.TextLength == 0)
            {
                MessageBox.Show("Kérem adja meg a létszámot!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txfomenny.Focus();
                return;
            }
            if (cbido.SelectedIndex == -1)
            {
                MessageBox.Show("Kérem válasszon időpontot!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbido.Focus();
                return;
            }
            if (txnev.TextLength == 0)
            {
                MessageBox.Show("Kérem adja meg a foglaló nevét!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txnev.Focus();
                return;
            }
            if (txtelefonszam.TextLength == 0)
            {
                MessageBox.Show("Kérem adja meg a telefonszámot!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtelefonszam.Focus();
                return;
            }
            string userlekerdezes = "SELECT user_id, telefonszam FROM user WHERE nev = '" + txnev.Text + "'";
            Adatbazis ab = new Adatbazis(userlekerdezes);
            if (!ab.Dr.Read())
            {
                MessageBox.Show("Nincs ilyen felhasználó!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ab.lezaras();
                return;
            }
            int userId = Convert.ToInt32(ab.Dr["user_id"]);
            string telefonszam = ab.Dr["telefonszam"].ToString();
            ab.lezaras();
            DateTime datum = dtdatum.Value.Date;
            TimeSpan ido = TimeSpan.Parse(cbido.SelectedItem.ToString());
            DateTime mikor = datum.Add(ido);
            if (mikor < DateTime.Now)
            {
                MessageBox.Show("Múltbeli időpont nem adható meg!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string megjegyzes = rtmegjegyzes.Text.Replace("'", "''");
            string insert = "INSERT INTO asztalfoglalas " +
                            "(fo_menny, mikor, felhasznalok_user_id, telefonszam, elfogadasi_statusz, megjegyzes) VALUES ('" +
                            txfomenny.Text + "', '" +
                            mikor.ToString("yyyy-MM-dd HH:mm:ss") + "', '" +
                            userId + "', '" +
                            telefonszam + "', '0', '" +
                            megjegyzes + "')";
            Adatbazis ab2 = new Adatbazis(insert);
            ab2.lezaras();
            MessageBox.Show("Sikeres foglalás!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txfomenny.Clear();
            txnev.Clear();
            txtelefonszam.Clear();
            rtmegjegyzes.Clear();
            dtdatum.Value = DateTime.Today;
            cbido.SelectedIndex = -1;
            tablabetoltes();
        }
        //
        //DataGridView
        private void dgfoglalas_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgfoglalas.IsCurrentCellDirty)
            {
                dgfoglalas.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        private void dgfoglalas_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // 5. oszlop = Megerősítés checkbox
            if (e.ColumnIndex == 5)
            {
                int foglalasId = Convert.ToInt32(dgfoglalas.Rows[e.RowIndex].Cells[0].Value);
                bool megerositve = Convert.ToBoolean(dgfoglalas.Rows[e.RowIndex].Cells[5].Value);

                string lekerdezes = "UPDATE asztalfoglalas SET elfogadasi_statusz = '" +
                                    (megerositve ? "1" : "0") +
                                    "' WHERE foglalas_id = '" + foglalasId + "'";

                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.lezaras();
            }
        }
        private void dgfoglalas_CurrentCellDirtyStateChanged_1(object sender, EventArgs e)
        {
            if(dgfoglalas.IsCurrentCellDirty)
            {
                dgfoglalas.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        private void dgfoglalas_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == 6)
            {
                int foglalasId = Convert.ToInt32(dgfoglalas.Rows[e.RowIndex].Cells[0].Value);
                bool megerositve = Convert.ToBoolean(dgfoglalas.Rows[e.RowIndex].Cells[6].Value);
                string lekerdezes;
                if (megerositve)
                {
                    lekerdezes = "UPDATE asztalfoglalas SET elfogadasi_statusz = 1 WHERE foglalas_id = '" + foglalasId + "'";
                }
                else
                {
                    lekerdezes = "UPDATE asztalfoglalas SET elfogadasi_statusz = 0 WHERE foglalas_id = '" + foglalasId + "'";
                }
                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.lezaras();
            }
        }
        //
    }
}
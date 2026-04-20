using abbufe;
using System;
using System.Windows.Forms;

namespace Etterem_AdminGUI
{
    public partial class Frmfelhasznalok : Form
    {
        void tablabetoltes()
        {
            dgfelhasznalok.Rows.Clear();

            string keresesnev = "";
            string keresemail = "";
            string keresid = "";
            if (txkeresnev.TextLength > 0)
            {
                keresesnev = " where nev like '" + txkeresnev.Text + "%'";
            }
            else if(txkeresmail.TextLength > 0)
            {
                keresemail = " where email like '" + txkeresmail.Text + "%'";
            }
            else if(txkeresid.TextLength > 0)
            {
                keresid = "where user_id like '" + txkeresid.Text + "%'";
            }
                string lekerdezes = "select * from user " + keresesnev + keresemail + keresid + " order by user_id";

            Adatbazis ab = new Adatbazis(lekerdezes);

            while (ab.Dr.Read())
            {
                dgfelhasznalok.Rows.Add(
                    ab.Dr["user_id"],
                    ab.Dr["nev"],
                    ab.Dr["email"],
                    ab.Dr["password"],
                    ab.Dr["created_at"],
                    ab.Dr["updated_at"]
                );
            }

            ab.lezaras();
        }

        public Frmfelhasznalok()
        {
            InitializeComponent();
        }
        private void Frmfelhasznalok_Load(object sender, EventArgs e)
        {
            tablabetoltes();
            dgfelhasznalok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgfelhasznalok.MultiSelect = false;
        }
        private void txnev_TextChanged(object sender, EventArgs e)
        {
            if (txnev.TextLength > 0)
            {
                try
                {
                    string betu = Convert.ToString(txnev.Text);
                }
                catch
                {
                    MessageBox.Show("A név nem tartalmazhat sem betűket sempedig speciális karaktereket!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txnev.Clear();
                    txnev.Focus();
                }
            }
        }
        private void dgfelhasznalok_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow sor = dgfelhasznalok.Rows[e.RowIndex];

                txnev.Text = sor.Cells[1].Value.ToString();
                txemail.Text = sor.Cells[2].Value.ToString();
                txjelszo.Text = sor.Cells[3].Value.ToString();
            }
        }
        //gombok

        private void btnadatrogzites_Click(object sender, EventArgs e)
        {
            if (txnev.Text.Length == 0)
            {
                MessageBox.Show("Adja meg a felhasználó nevét!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txnev.Focus();
            }
            else if (txemail.Text.Length == 0)
            {
                MessageBox.Show("Adja meg a felhasználó e-mail címét!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txemail.Focus();
            }
            else if (txjelszo.Text.Length == 0)
            {
                MessageBox.Show("Adja meg a felhasználó jelszavát!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txjelszo.Focus();
            }
            else
            {
                string lekerdezes = "insert into user " +
                                    "(nev,email,password) values ('" +
                                    txnev.Text + "','" +
                                    txemail.Text + "','" +
                                    txjelszo.Text + "')";

                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.lezaras();

                txnev.Clear();
                txemail.Clear();
                txjelszo.Clear();

                tablabetoltes();
            }
        }
        private void btntorles_Click(object sender, EventArgs e)
        {
            if (dgfelhasznalok.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nincs kijelölt sor!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int id = Convert.ToInt32(dgfelhasznalok.SelectedRows[0].Cells["user_id"].Value);

            DialogResult valasz = MessageBox.Show("Biztosan törölni szeretné?", "Megerősítés", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (valasz == DialogResult.Yes)
            {
                string lekerdezes = "delete from user where user_id = '" + id + "'";

                Adatbazis ab = new Adatbazis(lekerdezes);
                ab.lezaras();

                tablabetoltes();
            }
        }
        private void btnvissza_Click(object sender, EventArgs e)
        {
            frmfomenu displayMainForm = new frmfomenu();
            displayMainForm.Show();

            this.Close();
        }
        private void btnmodositas_Click(object sender, EventArgs e)
        {
            if (dgfelhasznalok.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nincs kijelölt sor!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if (txnev.TextLength == 0)
            {
                MessageBox.Show("Adja meg a felhasználó nevét!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txnev.Focus();
                return;
            }

            else if (txemail.TextLength == 0)
            {
                MessageBox.Show("Adja meg a felhasználó e-mail címét!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txemail.Focus();
                return;
            }

            else if (txjelszo.TextLength == 0)
            {
                MessageBox.Show("Adja meg a felhasználó jelszavát!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txjelszo.Focus();
                return;
            }
            int id = Convert.ToInt32(dgfelhasznalok.SelectedRows[0].Cells[0].Value);

            string lekerdezes = "update `user` set " +
                    "nev='" + txnev.Text + "', " +
                    "email='" + txemail.Text + "', " +
                    "password='" + txjelszo.Text + "' " +
                    "where user_id=" + id;

            Adatbazis ab = new Adatbazis(lekerdezes);
            ab.lezaras();

            MessageBox.Show("Sikeres módosítás!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txnev.Clear();
            txemail.Clear();
            txjelszo.Clear();
            tablabetoltes();
        }
        private void btnkilepes_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }
     
        //

        //keresések

        private void txkeresnev_TextChanged(object sender, EventArgs e)
        {
            tablabetoltes();
        }
        private void txkeresmail_TextChanged(object sender, EventArgs e)
        {
            tablabetoltes();
        }
        private void txkeresid_TextChanged(object sender, EventArgs e)
        {
            tablabetoltes();
        }

        //
    }
}

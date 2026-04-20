using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Etterem_AdminGUI
{
    public partial class frmfomenu : Form
    {
        public frmfomenu()
        {
            InitializeComponent();
        }
        private void btnfoglalasok_Click(object sender, EventArgs e)
        {
            Frmfoglalasok formfoglalasok = new Frmfoglalasok();
            formfoglalasok.Show();
            this.Hide();
        }
        private void btnfelhasznalok_Click(object sender, EventArgs e)
        {
            Frmfelhasznalok formfelhasznalok = new Frmfelhasznalok();
            formfelhasznalok.Show();
            this.Hide();
        }

        private void btnrendelesek_Click(object sender, EventArgs e)
        {
            Frmrendelesek formrendelesek = new Frmrendelesek();
            formrendelesek.Show();
            this.Hide();
        }

        private void btnpizzak_Click(object sender, EventArgs e)
        {
            Frmtermekek formpizzak = new Frmtermekek();
            formpizzak.Show();
            this.Hide();
        }

        private void btnkijelentkezes_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppTEST
{
    public partial class PikazKandidata : Form
    {
        public PikazKandidata()
        {
            InitializeComponent();
        }
        private void btnTrazi_Click(object sender, EventArgs e)
        {
            lstKandidati.Items.Clear();
            foreach (string s in Admin.Pretrazi(textBox1.Text))
            {
                lstKandidati.Items.Add(s);
            }
        }

        private void lstKandidati_DoubleClick(object sender, EventArgs e)
        {
            if (lstKandidati.SelectedItem != null)
            {
                MessageBox.Show(lstKandidati.SelectedItem.ToString().Replace("|", "\n"), "Detalji");
            }
        }
        private void PikazKandidata_Load(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppTEST
{
    public partial class UnosKandidata : Form
    {
        public UnosKandidata()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
           
        

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            if (txtIme.Text == "" || txtPrezime.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("Popunite obavezna polja!");
                return;
            }

            Candidate c = new Candidate
            {
                Ime = txtIme.Text,
                Prezime = txtPrezime.Text,
                Email = txtEmail.Text,
                DatumPrijave = dateTimePicker1.Value.ToShortDateString(),
                Pozicija = comboBox1.Text,
                Iskustvo = (int)numericUpDown1.Value,
                Pozvan = checkBox1.Checked
            };

            Admin.SpremiKandidata(c.ToString());
            MessageBox.Show("Spremljeno!");

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            numericUpDown1.Value = 0;
            checkBox1.Checked = false;
        }

    }
}


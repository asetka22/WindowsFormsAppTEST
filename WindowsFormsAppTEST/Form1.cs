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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UnosKandidata f = new UnosKandidata();
            f.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            PikazKandidata f = new PikazKandidata();
            f.ShowDialog();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            StatistikaPozicija f = new StatistikaPozicija();
            f.ShowDialog();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}

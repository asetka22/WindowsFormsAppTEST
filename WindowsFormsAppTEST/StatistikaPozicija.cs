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
    public partial class StatistikaPozicija : Form
    {
        public StatistikaPozicija()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lstStats.Items.Clear();
            List<string> statistika = Admin.GetCountByPosition();
            foreach (string S in statistika)
            {
                lstStats.Items.Add(S);
            
            }
        }

        private void StatistikaPozicija_Load(object sender, EventArgs e)
        {

        }
    }
}

using System;

using System.Windows.Forms;

namespace _2.comboBox_controls
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //a combo box allows user to select one option from several available options.
            string selectedcity = cmbDestination.Text;
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbDestination.Items.Add("lahore");
            cmbDestination.Items.Add("Islamabad");
            cmbDestination.Items.Add("Multan");
        }
    }
}

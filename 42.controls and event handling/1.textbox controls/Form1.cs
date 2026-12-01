using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1.textbox_controls
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtTraveler.Focus();
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name=txtTraveler.Text;
            string destination= cmbdestination.Text;
            string services = "";
            if(chkmeal.Checked)
            {
                services += "Meal ";
            }
            if(chkguide.Checked)
            {
                services += "Guide ";
            }
            MessageBox.Show("Traveler Name: " + txtTraveler.Text + "\nDestination: " + destination + "\nServices: " + services);
        }

        private void txtTraveler_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}

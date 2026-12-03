using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2.trasfering_data_between_forms
{
    public partial class Form2 : Form
    {
        string visitorName;

        public Form2(string name)
        {
            InitializeComponent();
            visitorName = name;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            lblvisitor.Text = "Welcome " + visitorName;
        }
    }
}

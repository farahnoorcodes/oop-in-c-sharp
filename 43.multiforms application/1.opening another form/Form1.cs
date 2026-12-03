using System;
using System.Windows.Forms;

namespace _1.opening_another_form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //an application can have multiple forms. To open another form, you can create an instance of the form and call the Show() method.
        //for example one form can be used to display a list of items, and another form can be used to display the details of a selected item.
        //to create a new form, you can right-click on the project in the Solution Explorer and select Add > Windows Form. Then, you can design the form using the designer and add controls to it.
        private void button1_Click(object sender, EventArgs e)
        {
            Form2 secondform = new Form2();
            secondform.Show();
        }
    }
}

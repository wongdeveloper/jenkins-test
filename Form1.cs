using System;
using System.Windows.Forms;

namespace JenkinsTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Load some dummy data into DataGridView for testing
            dataGrid.ColumnCount = 2;
            dataGrid.Columns[0].Name = "ID";
            dataGrid.Columns[1].Name = "Name";

            dataGrid.Rows.Add("1", "Jenkins Test");
            dataGrid.Rows.Add("2", "Deployment Check");
        }

        private void btnHello_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            MessageBox.Show($"Hello {input}! Jenkins deployment works!", "Info");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

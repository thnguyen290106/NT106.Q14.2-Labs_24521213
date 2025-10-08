using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Code_NT106.Q14._2_Lab01_24521213
{
    public partial class Bai02 : Form
    {
        public Bai02()
        {
            InitializeComponent();
        }

        private void txtFirstNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSecondNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtThirdNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            double FirstNum = double.Parse(txtFirstNum.Text.Trim());
            double SecondNum = double.Parse(txtSecondNum.Text.Trim());
            double ThirdNum = double.Parse(txtThirdNum.Text.Trim());
            double max = Math.Max(FirstNum, Math.Max(SecondNum, ThirdNum));
            double min = Math.Min(FirstNum, Math.Min(SecondNum, ThirdNum));
            txtLargestNum.Text = max.ToString();
            txtSmallestNum.Text = min.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstNum.Text = "";
            txtSecondNum.Text = "";
            txtThirdNum.Text = "";
            txtLargestNum.Text = "";
            txtSmallestNum.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show();
            this.Close();
        }

        private void txtLargestNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSmallestNum_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

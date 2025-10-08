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
    public partial class Bai03 : Form
    {
        public Bai03()
        {
            InitializeComponent();
        }

        private void txtNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            int Number = int.Parse(txtNumber.Text);
            switch (Number)
            {
                case 0: txtResult.Text = "Không"; break;
                case 1: txtResult.Text = "Một"; break;
                case 2: txtResult.Text = "Hai"; break;
                case 3: txtResult.Text = "Ba"; break;
                case 4: txtResult.Text = "Bốn"; break;
                case 5: txtResult.Text = "Năm"; break;
                case 6: txtResult.Text = "Sáu"; break;
                case 7: txtResult.Text = "Bảy"; break;
                case 8: txtResult.Text = "Tám"; break;
                case 9: txtResult.Text = "Chín"; break;
                default:
                    MessageBox.Show("Vui lòng nhập số từ 0 đến 9!");
                    txtResult.Text = "";
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumber.Clear();
            txtResult.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show();
        }
    }
}

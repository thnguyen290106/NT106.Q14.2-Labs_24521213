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
    public partial class Bai05 : Form
    {
        public Bai05()
        {
            InitializeComponent();
        }

        private void txtNumA_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNumB_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbChoose_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private double Fact(int n)
        {
            double result = 1;
            for (int i = 1; i <= n; ++i)
            {
                result = result * i;
            }
            return result;
        }

        private double SumOfS(int A, int B)
        {
            double sum = 0;

            for (int i = 1; i <= B; ++i)
            {
                double power = Math.Pow(A, i);
                sum = sum + power;
            }

            return sum;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            txtResult.Clear();
            int A = int.Parse(txtNumA.Text.Trim());
            int B = int.Parse(txtNumB.Text.Trim());
            if (cmbChoose.SelectedIndex == 0)
            {
                int number = B - A;
                txtResult.AppendText("Bảng cửu chương của " + number + ":\r\n");
                for (int i = 1; i <= 10; ++i)
                {
                    int product = number * i;
                    txtResult.Text += number + " * " + i + " = " + product + "\r\n";
                }
            }
            else if (cmbChoose.SelectedIndex == 1)
            {
                int number = A - B;
                if (A - B < 0)
                {
                    txtResult.AppendText("Không thể tính giai thừa của số âm\r\n");
                }
                else
                {
                    txtResult.AppendText("(" + A + "-" + B + ")! = " + Fact(number) + "\r\n");
                }
                if (B < 0)
                {
                    txtResult.AppendText("B phải là số nguyên dương để tính tổng S!" + "\r\n");
                }
                else
                {
                    for (int i = 1; i <= B-1; ++i)
                    {
                        double power = Math.Pow(A, i);
                        txtResult.AppendText(A + "^" + i + " + ");
                    }
                    txtResult.AppendText(A + "^" + B + " = " + SumOfS(A, B) + "\r\n");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn chức năng cần thực hiện");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumA.Clear();
            txtNumB.Clear();
            txtResult.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard DashboardForm = new Dashboard();
            DashboardForm.Show();
        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

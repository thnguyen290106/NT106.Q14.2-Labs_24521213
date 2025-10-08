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
    public partial class Bai01 : Form
    {
        public Bai01()
        {
            InitializeComponent();
        }

        private void Bai01_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblso1_Click(object sender, EventArgs e)
        {

        }

        private void txtFirstNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSecondNum_TextChanged(object sender, EventArgs e)
        {

        }

        private bool IsNotNumber(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            foreach (char kyTu in str)
            {
                if (!char.IsDigit(kyTu) && kyTu != '-' && kyTu != '+')
                {
                    return true;
                }
            }
            return false;
        }

        private void txtCalculate_Click(object sender, EventArgs e)
        {
            string strFirstNum = txtFirstNum.Text.Trim();
            string strSecondNum = txtSecondNum.Text.Trim();
            if (string.IsNullOrEmpty(strFirstNum) || string.IsNullOrEmpty(strSecondNum))
            {
                MessageBox.Show("Vui lòng nhập số nguyên!");
            }
            else if (IsNotNumber(strFirstNum) || IsNotNumber(strSecondNum))
            {
                MessageBox.Show("Vui lòng nhập số nguyên!");
            }
            else
            {
                int FirstNum, SecondNum;
                bool IsFirstNumInteger = int.TryParse(strFirstNum, out FirstNum);
                bool IsSecondNumInteger = int.TryParse(strSecondNum, out SecondNum);
                if (!IsFirstNumInteger || !IsSecondNumInteger)
                {
                    MessageBox.Show("Vui lòng nhập số nguyên!");
                }
                else
                {
                    int Sum = FirstNum + SecondNum;
                    txtResult.Text = Sum.ToString();
                }

            }
        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show();
        }
    }
}

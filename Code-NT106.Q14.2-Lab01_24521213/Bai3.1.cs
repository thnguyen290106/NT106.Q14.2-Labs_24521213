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
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        private void txtNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private string ReadThreeDigits(int number)
        {
            string[] units = { "", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string result = "";
            int tram = number / 100;
            if (tram > 0)
            {
                result = units[tram] + " trăm";
                number %= 100;
            }
            int chuc = number / 10;
            int donvi = number % 10;
            if (chuc > 1)
            {
                if (result != "")
                    result += " ";
                result += units[chuc] + " mươi";

                if (donvi == 1)
                    result += " mốt";
                else if (donvi == 5)
                    result += " lăm";
                else if (donvi > 0)
                    result += " " + units[donvi];
            }
            else if (chuc == 1)
            {
                if (result != "")
                    result += " ";
                result += "mười";

                if (donvi == 5)
                    result += " lăm";
                else if (donvi > 0)
                    result += " " + units[donvi];
            }
            else if (chuc == 0 && donvi > 0)
            {
                if (result != "")
                    result += " lẻ";
                result += " " + units[donvi];
            }
            return result.Trim();
        }

        private string NumberToWords(long number)
        {
            if (number == 0)
                return "Không";
            if (number < 0)
                return "Âm " + NumberToWords(Math.Abs(number));
            string words = "";
            if (number >= 1000000000)
            {
                words += ReadThreeDigits((int)(number / 1000000000)) + " tỷ";
                number %= 1000000000;
                if (number > 0)
                    words += " ";
            }
            if (number >= 1000000)
            {
                int trieu = (int)(number / 1000000);
                words += ReadThreeDigits(trieu) + " triệu";
                number %= 1000000;
                if (number > 0)
                    words += " ";
            }
            if (number >= 1000)
            {
                int nghin = (int)(number / 1000);
                words += ReadThreeDigits(nghin) + " nghìn";
                number %= 1000;
                if (number > 0)
                    words += " ";
            }
            if (number > 0)
            {
                words += ReadThreeDigits((int)number);
            }
            if (!string.IsNullOrEmpty(words))
            {
                words = char.ToUpper(words[0]) + words.Substring(1);
            }
            return words.Trim();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            string input = txtNumber.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập số.");
            }
            else if (input.Length > 12)
            {
                MessageBox.Show("Vui lòng nhập số có tối đa 12 chữ số!");
            }
            else
            {
                long number = long.Parse(input);
                txtResult.Text = NumberToWords(number);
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

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

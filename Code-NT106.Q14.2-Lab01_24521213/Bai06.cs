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
    public partial class Bai06 : Form
    {
        public Bai06()
        {
            InitializeComponent();
        }

        private void txtDay_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMonth_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtYear_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int Day = int.Parse(txtDay.Text);
            int Month = int.Parse(txtMonth.Text);
            int Year = int.Parse(txtYear.Text);
            try
            {
                DateTime date = new DateTime(Year, Month, Day);
                string Result = "";
                switch (Month)
                {
                    case 1:
                        if (Day >= 21)
                            Result = "Bảo Bình";
                        else
                            Result = "Ma Kết";
                        break;

                    case 2:
                        if (Day >= 20)
                            Result = "Song Ngư";
                        else
                            Result = "Bảo Bình";
                        break;

                    case 3:
                        if (Day >= 21)
                            Result = "Bạch Dương";
                        else
                            Result = "Song Ngư";
                        break;

                    case 4:
                        if (Day >= 21)
                            Result = "Kim Ngưu";
                        else
                            Result = "Bạch Dương";
                        break;

                    case 5:
                        if (Day >= 22)
                            Result = "Song Tử";
                        else
                            Result = "Kim Ngưu";
                        break;

                    case 6:
                        if (Day >= 22)
                            Result = "Cự Giải";
                        else
                            Result = "Song Tử";
                        break;

                    case 7:
                        if (Day >= 23)
                            Result = "Sư Tử";
                        else
                            Result = "Cự Giải";
                        break;

                    case 8:
                        if (Day >= 23)
                            Result = "Xử Nữ";
                        else
                            Result = "Sư Tử";
                        break;

                    case 9:
                        if (Day >= 24)
                            Result = "Thiên Bình";
                        else
                            Result = "Xử Nữ";
                        break;

                    case 10:
                        if (Day >= 24)
                            Result = "Thần Nông";
                        else
                            Result = "Thiên Bình";
                        break;

                    case 11:
                        if (Day >= 23)
                            Result = "Nhân Mã";
                        else
                            Result = "Thần Nông";
                        break;

                    case 12:
                        if (Day >= 22)
                            Result = "Ma Kết";
                        else
                            Result = "Nhân Mã";
                        break;
                }
                txtResult.Text = Result;
            }
            catch
            {
                MessageBox.Show("Ngày tháng không hợp lệ. Vui lòng kiểm tra lại!");
                txtDay.Clear();
                txtMonth.Clear();
                txtYear.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDay.Clear();
            txtMonth.Clear();
            txtYear.Clear();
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

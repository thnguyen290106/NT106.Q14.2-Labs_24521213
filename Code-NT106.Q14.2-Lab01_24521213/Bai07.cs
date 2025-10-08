using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Code_NT106.Q14._2_Lab01_24521213
{
    public partial class Bai07 : Form
    {

        private string Name = "";
        private List<double> ScoreList = new List<double>();
        public Bai07()
        {
            InitializeComponent();
        }

        private void Bai07_Load(object sender, EventArgs e)
        {
            txtScore.Enabled = false;
            btnScore.Enabled = false;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnName_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập tên sinh viên.");
            }
            else
            {
                Name = txtName.Text.Trim();
                MessageBox.Show($"Đã lưu tên sinh viên: {Name}\n Bây giờ bạn có thể nhập điểm!");
                txtScore.Enabled = true;
                btnScore.Enabled = true;
                txtName.Enabled = false;
                btnName.Enabled = false;
            }
        }

        private void txtScore_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnScore_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtScore.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập điểm.");
            }
            else
            {
                double Score = double.Parse(txtScore.Text.Trim());
                if (Score < 0 || Score > 10)
                {
                    MessageBox.Show("Điểm không hợp lệ. Vui lòng nhập điểm từ 0 đến 10.");
                }
                else
                {
                    ScoreList.Add(Score);
                    ShowScoreList();
                    ShowResult();
                    txtScore.Clear();
                }
            }
        }

        private void ShowScoreList()
        {
            txtScoreList.Text = Name + ",";

            for (int i = 0; i < ScoreList.Count; i++)
            {
                txtScoreList.Text += ScoreList[i] + ",";
            }
        }
        private string Ranking(double diemTB, List<double> ScoreList)
        {
            string Ranked = "Xếp loại:  ";
            if (diemTB >= 8.5 && !ScoreList.Any(d => d < 6.5))
            {
                Ranked += "Giỏi";
            }
            else if (diemTB >= 6.5 && !ScoreList.Any(d => d < 5))
            {
                Ranked += "Khá";
            }
            else if (diemTB >= 5 && !ScoreList.Any(d => d < 3.5))
            {
                Ranked += "Trung bình";
            }
            else if (diemTB >= 3.5 && !ScoreList.Any(d => d < 2))
            {
                Ranked += "Yếu";
            }
            else
            {
                Ranked += "Kém";
            }
            return Ranked;
        }

        private void ShowResult()
        {
            string Result = "";
            Result += $"Họ và tên: {Name}\r\n";
            Result += $"Số môn học: {ScoreList.Count}\r\n";
            for (int i = 0; i < ScoreList.Count; i++)
            {
                Result += $"Môn {i + 1}: {ScoreList[i]}    ";
            }
            double Avg = ScoreList.Average();
            Result += "\r\n" + $"Điểm Trung bình: {Avg}\r\n";
            double Max = ScoreList.Max();
            double Min = ScoreList.Min();
            int IndexMax = ScoreList.IndexOf(Max) + 1;
            int IndexMin = ScoreList.IndexOf(Min) + 1;
            Result += $"Điểm cao nhất là môn {IndexMax}: {Max}\r\n";
            Result += $"Điểm thấp nhất là môn {IndexMin}: {Min}\r\n";
            int Pass = ScoreList.Count(d => d >= 5);
            int NotPass = ScoreList.Count(d => d < 5);
            Result += $"Số môn đậu: {Pass}\r\n";
            Result += $"Số môn không đậu: {NotPass}\r\n";
            string Ranked = Ranking(Avg, ScoreList);
            Result += $"{Ranked}\r\n";
            txtResult.Text = Result;
        }

        private void txtScoreList_TextChanged(object sender, EventArgs e)
        {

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

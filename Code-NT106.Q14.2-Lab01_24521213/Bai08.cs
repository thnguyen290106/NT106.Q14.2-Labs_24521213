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
    public partial class Bai08 : Form
    {
        private List<string> DefaultFoods = new List<string>()
        {
            "Bún riêu",
            "Bún thịt nướng",
            "Cơm tấm sườn trứng",
            "Phở",
            "Gỏi cuốn"
        };
        private List<string> Foods = new List<string>();
        private Random random = new Random();
        private void ShowFoods()
        {
            txtFoodList.Text = string.Join(Environment.NewLine, Foods);
        }
        public Bai08()
        {
            InitializeComponent();
            Foods.AddRange(DefaultFoods);
            ShowFoods();
        }

        private void txtFood_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFoodList_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnFoodList_Click(object sender, EventArgs e)
        {
            string NewFood = txtFood.Text.Trim();
            if (string.IsNullOrEmpty(NewFood))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn.");
            }
            else if (Foods.Contains(NewFood, StringComparer.OrdinalIgnoreCase))
            {
                MessageBox.Show("Món ăn đã tồn tại trong danh sách.");
            }
            else
            {
                Foods.Add(NewFood);
                ShowFoods();
                txtFood.Clear();
            }
        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            int IndexRandom = random.Next(Foods.Count);
            txtResult.Text = Foods[IndexRandom];
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Foods.Clear();
            Foods.AddRange(DefaultFoods);
            ShowFoods();
            txtResult.Clear();
            txtFood.Clear();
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

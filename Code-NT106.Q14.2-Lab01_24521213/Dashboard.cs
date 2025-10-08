using System.Diagnostics;
using System.Runtime.Intrinsics.X86;

namespace Code_NT106.Q14._2_Lab01_24521213
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnBai01_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai01 bai01Form = new Bai01();
            bai01Form.Show();    
        }

        private void btnBai02_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai02 bai02Form = new Bai02();
            bai02Form.Show();
        }

        private void btnBai03_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai03 bai03Form = new Bai03();
            bai03Form.Show();
        }

        private void btnBai31_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai3 bai3Form = new Bai3();
            bai3Form.Show();
        }

        private void btnBai04_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai04 bai04Form = new Bai04();
            bai04Form.Show();
        }

        private void btnBai05_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai05 bai05Form = new Bai05();
            bai05Form.Show();
        }

        private void btnBai06_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai06 bai06Form = new Bai06();
            bai06Form.Show();
        }

        private void btnBai07_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai07 bai07Form = new Bai07();
            bai07Form.Show();
        }

        private void btnBai08_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai08 bai08Form = new Bai08();
            bai08Form.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }
        private void Dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}

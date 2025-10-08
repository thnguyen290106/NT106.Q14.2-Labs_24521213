namespace Code_NT106.Q14._2_Lab01_24521213
{
    partial class Bai01
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblFirstNum = new Label();
            lblSecondNum = new Label();
            lblSum = new Label();
            txtFirstNum = new TextBox();
            txtSecondNum = new TextBox();
            txtCalculate = new Button();
            txtResult = new TextBox();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(158, 0);
            label1.Name = "label1";
            label1.Size = new Size(501, 126);
            label1.TabIndex = 0;
            label1.Text = "TÍNH TỔNG HAI SỐ NGUYÊN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // lblFirstNum
            // 
            lblFirstNum.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstNum.Location = new Point(158, 175);
            lblFirstNum.Name = "lblFirstNum";
            lblFirstNum.Size = new Size(124, 41);
            lblFirstNum.TabIndex = 1;
            lblFirstNum.Text = "Số thứ nhất";
            lblFirstNum.Click += lblso1_Click;
            // 
            // lblSecondNum
            // 
            lblSecondNum.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSecondNum.Location = new Point(158, 260);
            lblSecondNum.Name = "lblSecondNum";
            lblSecondNum.Size = new Size(124, 41);
            lblSecondNum.TabIndex = 2;
            lblSecondNum.Text = "Số thứ hai";
            // 
            // lblSum
            // 
            lblSum.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSum.Location = new Point(158, 439);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(124, 41);
            lblSum.TabIndex = 7;
            lblSum.Text = "Tổng";
            lblSum.TextAlign = ContentAlignment.MiddleCenter;
            lblSum.Click += label5_Click;
            // 
            // txtFirstNum
            // 
            txtFirstNum.Location = new Point(268, 175);
            txtFirstNum.Margin = new Padding(3, 4, 3, 4);
            txtFirstNum.Name = "txtFirstNum";
            txtFirstNum.Size = new Size(224, 27);
            txtFirstNum.TabIndex = 8;
            txtFirstNum.TextChanged += txtFirstNum_TextChanged;
            // 
            // txtSecondNum
            // 
            txtSecondNum.Location = new Point(256, 265);
            txtSecondNum.Margin = new Padding(3, 4, 3, 4);
            txtSecondNum.Name = "txtSecondNum";
            txtSecondNum.Size = new Size(236, 27);
            txtSecondNum.TabIndex = 9;
            txtSecondNum.TextChanged += txtSecondNum_TextChanged;
            // 
            // txtCalculate
            // 
            txtCalculate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCalculate.Location = new Point(163, 321);
            txtCalculate.Margin = new Padding(3, 4, 3, 4);
            txtCalculate.Name = "txtCalculate";
            txtCalculate.Size = new Size(189, 66);
            txtCalculate.TabIndex = 10;
            txtCalculate.Text = "Tính";
            txtCalculate.UseVisualStyleBackColor = true;
            txtCalculate.Click += txtCalculate_Click;
            // 
            // txtResult
            // 
            txtResult.BackColor = Color.FromArgb(224, 224, 224);
            txtResult.Location = new Point(244, 449);
            txtResult.Margin = new Padding(3, 4, 3, 4);
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(248, 27);
            txtResult.TabIndex = 11;
            txtResult.TextChanged += txtResult_TextChanged;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(409, 321);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(189, 66);
            btnExit.TabIndex = 12;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Bai01
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 562);
            Controls.Add(btnExit);
            Controls.Add(txtResult);
            Controls.Add(txtCalculate);
            Controls.Add(txtSecondNum);
            Controls.Add(txtFirstNum);
            Controls.Add(lblSum);
            Controls.Add(lblSecondNum);
            Controls.Add(lblFirstNum);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Bai01";
            Text = "Bài 01 – Tính tổng 2 số nguyên (Có điều kiện)";
            Load += Bai01_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFirstNum;
        private System.Windows.Forms.Label lblSecondNum;
        private System.Windows.Forms.Label lblSum;
        private System.Windows.Forms.TextBox txtFirstNum;
        private System.Windows.Forms.TextBox txtSecondNum;
        private System.Windows.Forms.Button txtCalculate;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnExit;
    }
}
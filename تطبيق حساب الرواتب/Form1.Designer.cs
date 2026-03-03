
namespace تطبيق_حساب_الرواتب
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            button1 = new Button();
            labelNet = new Label();
            labelSlip = new Label();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(180, 28);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "تطبيق حساب الرواتب";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 50);
            label1.Name = "label1";
            label1.Size = new Size(110, 20);
            label1.TabIndex = 1;
            label1.Text = "إدخال رقم الموظف";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 73);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(260, 27);
            textBox1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 110);
            label2.Name = "label2";
            label2.Size = new Size(165, 20);
            label2.TabIndex = 3;
            label2.Text = "إدخال عدد ساعات العمل";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 133);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(260, 27);
            textBox2.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 170);
            label3.Name = "label3";
            label3.Size = new Size(195, 20);
            label3.TabIndex = 5;
            label3.Text = "إدخال قيمة الخصومات (إن وجدت)";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(12, 193);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(260, 27);
            textBox3.TabIndex = 2;
            textBox3.Text = "0";
            // 
            // button1
            // 
            button1.Location = new Point(12, 235);
            button1.Name = "button1";
            button1.Size = new Size(260, 35);
            button1.TabIndex = 3;
            button1.Text = "حساب";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelNet
            // 
            labelNet.AutoSize = true;
            labelNet.Location = new Point(12, 283);
            labelNet.Name = "labelNet";
            labelNet.Size = new Size(130, 20);
            labelNet.TabIndex = 7;
            labelNet.Text = "صافي الراتب: ---";
            // 
            // labelSlip
            // 
            labelSlip.AutoSize = true;
            labelSlip.Location = new Point(12, 313);
            labelSlip.Name = "labelSlip";
            labelSlip.Size = new Size(85, 20);
            labelSlip.TabIndex = 8;
            labelSlip.Text = "قسيمة الراتب";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 336);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(360, 120);
            richTextBox1.TabIndex = 6;
            richTextBox1.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 471);
            Controls.Add(richTextBox1);
            Controls.Add(labelSlip);
            Controls.Add(labelNet);
            Controls.Add(button1);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(labelTitle);
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "تطبيق حساب الرواتب";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Label labelNet;
        private Label labelSlip;
        private RichTextBox richTextBox1;
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace تطبيق_حساب_الرواتب
{
    public partial class Form1 : Form
    {
        private List<Employee>? _employees;

        public Form1()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees.json");
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    _employees = JsonSerializer.Deserialize<List<Employee>>(json);
                }
                else
                    _employees = new List<Employee>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل ملف البيانات: " + ex.Message);
                _employees = new List<Employee>();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_employees == null || _employees.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات موظفين. تأكد من وجود ملف employees.json");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int empId))
            {
                MessageBox.Show("أدخل رقم الموظف صحيحاً.");
                return;
            }

            if (!double.TryParse(textBox2.Text, out double hours) || hours < 0)
            {
                MessageBox.Show("أدخل عدد ساعات العمل صحيحاً.");
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out decimal deductions))
                deductions = 0;
            if (deductions < 0) deductions = 0;

            Employee? emp = _employees.Find(x => x.Id == empId);
            if (emp == null)
            {
                MessageBox.Show("رقم الموظف غير موجود في قاعدة البيانات.");
                return;
            }

            decimal totalSalary = (decimal)(hours * emp.HourlyRate) + emp.Bonus;
            decimal tax = totalSalary * 0.10m;
            decimal netSalary = totalSalary - tax - deductions;

            labelNet.Text = "صافي الراتب: " + netSalary.ToString("N2");

            richTextBox1.Text =
                "-------- قسيمة راتب --------\r\n" +
                "رقم الموظف: " + emp.Id + "\r\n" +
                "الاسم: " + emp.Name + "\r\n" +
                "ساعات العمل: " + hours + "\r\n" +
                "إجمالي الراتب: " + totalSalary.ToString("N2") + "\r\n" +
                "الضرائب (10%): " + tax.ToString("N2") + "\r\n" +
                "الخصومات: " + deductions.ToString("N2") + "\r\n" +
                "صافي الراتب: " + netSalary.ToString("N2") + "\r\n" +
                "-----------------------------";
        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public double HourlyRate { get; set; }
        public decimal Bonus { get; set; }
    }
}

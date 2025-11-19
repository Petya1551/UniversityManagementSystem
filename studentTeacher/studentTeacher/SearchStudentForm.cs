using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentTeacher
{
    public partial class SearchStudentForm : Form
    {
        public SearchStudentForm()
        {
            InitializeComponent();
        }

        private void SearchStudentForm_Load(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();

            var students = DataStorage.People
                .Where(p => p.Role == "Student")
                .ToList();

            comboBox1.DataSource = students;
            comboBox1.DisplayMember = "FN";
            comboBox1.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            Person student = (Person)comboBox1.SelectedItem;

            string info = $"Name: {student.Name}\n" +
                          $"Email: {student.Email}\n" +
                          $"Faculty Number: {student.FN}\n" +
                          $"Phone: {student.Phone}\n" +
                          $"EGN: {student.EGN}\n" +
                          $"Role: {student.Role}";

            MessageBox.Show(info);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

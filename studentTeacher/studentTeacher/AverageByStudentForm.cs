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
    public partial class AverageByStudentForm : Form
    {
        public AverageByStudentForm()
        {
            InitializeComponent();
        }

        private void AverageByStudentForm_Load(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();
            DataStorage.LoadMarksFromTxtFile();

            var students = DataStorage.People
                .Where(p => p.Role == "Student")
                .ToList();

            comboBox1.DataSource = students;
            comboBox1.DisplayMember = "Name";
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string studentName = ((Person)comboBox1.SelectedItem).Name;

            var studentGrades = DataStorage.Marks
                .Where(m => m.StudentName == studentName)
                .Select(m => m.Grade)
                .ToList();

            if (studentGrades.Count == 0)
            {
                MessageBox.Show("This student has no grades yet.");
                return;
            }

            double average = studentGrades.Average();

            MessageBox.Show($"The average grade for {studentName} is: {Math.Round(average, 2)}");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

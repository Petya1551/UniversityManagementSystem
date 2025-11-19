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
    public partial class UpdateMark : Form
    {
        public UpdateMark()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            string studentName = ((Person)comboBox1.SelectedItem).Name;

            var studentMarks = DataStorage.Marks
                .Where(m => m.StudentName == studentName)
                .Select(m => m.Subject)
                .Distinct()
                .ToList();

            comboBox2.DataSource = null;
            comboBox2.DataSource = studentMarks;
            comboBox2.SelectedIndex = -1;
        }

        private void UpdateMark_Load(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();
            DataStorage.LoadMarksFromTxtFile();

            var students = DataStorage.People
                .Where(p => p.Role == "Student")
                .ToList();

            comboBox1.DataSource = students;
            comboBox1.DisplayMember = "Name";
            comboBox1.SelectedIndex = -1;

            comboBox2.SelectedIndex = -1;

            comboBox3.Items.Clear();
            comboBox3.Items.AddRange(new string[] { "2", "3", "4", "5", "6" });

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null || comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Please choose a student, class and new mark.");
                return;
            }

            string studentName = ((Person)comboBox1.SelectedItem).Name;
            string subject = comboBox2.SelectedItem.ToString();

            Mark mark = DataStorage.Marks
                .FirstOrDefault(m => m.StudentName == studentName && m.Subject == subject);

            if (mark == null)
            {
                MessageBox.Show("Such mark was not found!");
                return;
            }

            if (!double.TryParse(comboBox3.SelectedItem.ToString(), out double newGrade) || newGrade < 2 || newGrade > 6)
            {
                MessageBox.Show("Please choose a valid mark between 2 and 6.");
                return;
            }

            mark.Grade = newGrade;
            DataStorage.SaveMarksToTxtFile();

            MessageBox.Show($"The mark of {subject} for {studentName} is updated to {newGrade}!");
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace studentTeacher
{
    public partial class AddMark : Form
    {
        public AddMark()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AddMark_Load(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();
            DataStorage.LoadMarksFromTxtFile();

            var students = DataStorage.People.Where(p => p.Role == "Student").ToList();
            comboBox1.DataSource = students;
            comboBox1.DisplayMember = "Name";
            comboBox1.SelectedIndex = -1;

            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new string[] { "Math", "Physics", "Biology", "English", "History" });

            comboBox3.Items.Clear();
            comboBox3.Items.AddRange(new string[] { "2", "3", "4", "5", "6" });
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please choose a student.");
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please choose a class.");
                return;
            }

            if (comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Please choose a mark.");
                return;
            }

            Person student = (Person)comboBox1.SelectedItem;
            string studentName = student.Name;
            string studentFN = student.FN;
            string subject = comboBox2.SelectedItem.ToString();
            double grade = double.Parse(comboBox3.SelectedItem.ToString());

            Mark mark = new Mark
            {
                StudentName = studentName,
                StudentFN = studentFN,
                Subject = subject,
                Grade = grade
            };

            DataStorage.Marks.Add(mark);
            DataStorage.SaveMarksToTxtFile();

            MessageBox.Show("The mark was added successfully!");
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }
    }
}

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
    public partial class Add : Form
    {
        public Add()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            textBox3.Enabled = false;
            textBox5.Enabled = true;
            label3.ForeColor = SystemColors.GrayText;
            label5.ForeColor = SystemColors.ControlText;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            textBox3.Enabled = true;
            textBox5.Enabled = false;
            label5.ForeColor = SystemColors.GrayText;
            label3.ForeColor = SystemColors.ControlText;
        }

        private void Add_Load(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();
            radioButton1.Checked = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                Person person = new Person();

                person.Name = textBox1.Text;
                person.Email = textBox2.Text;
                person.FN = "";
                person.Phone = textBox4.Text;
                person.EGN = int.Parse(textBox5.Text);
                person.Role = "Teacher";

                DataStorage.People.Add(person);
                DataStorage.SaveToTxtFile();
                MessageBox.Show("You added a teacher successfully");
            }

            else if (radioButton2.Checked)
            {
                Person person = new Person();

                person.Name = textBox1.Text;
                person.Email = textBox2.Text;
                person.FN = textBox3.Text;
                person.Phone = textBox4.Text;
                person.EGN = 0;
                person.Role = "Student";

                DataStorage.People.Add(person);
                DataStorage.SaveToTxtFile();
                MessageBox.Show("You added a student successfully");
            }

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}

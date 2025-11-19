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
    public partial class Update : Form
    {
        public Update()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillTextBoxesFromSelectedPerson();
        }

        private void Update_Load(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();

            comboBox1.DataSource = null;
            comboBox1.DataSource = DataStorage.People;
            comboBox1.DisplayMember = "Name";

            comboBox1.SelectedIndex = -1;
            ClearTextBoxes();
        }

        private void ClearTextBoxes()
        {
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";

            textBox3.Enabled = false;
            textBox5.Enabled = false;
        }

        private void FillTextBoxesFromSelectedPerson()
        {
            if (comboBox1.SelectedItem == null)
                return;

            Person person = (Person)comboBox1.SelectedItem;

            textBox2.Text = person.Email;
            textBox3.Text = person.FN;
            textBox4.Text = person.Phone;
            textBox5.Text = person.EGN == 0 ? "" : person.EGN.ToString();

            if (person.Role == "Teacher")
            {
                textBox3.Enabled = false;
                textBox5.Enabled = true;
            }
            else
            {
                textBox3.Enabled = true;
                textBox5.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Person person = (Person)comboBox1.SelectedItem;

            person.Email = textBox2.Text;
            person.Phone = textBox4.Text;

            if (person.Role == "Teacher")
            {
                person.FN = "";
                person.EGN = int.TryParse(textBox5.Text, out int egn) ? egn : 0;
            }
            else
            {
                person.FN = textBox3.Text;
                person.EGN = 0;
            }

            DataStorage.SaveToTxtFile();

            MessageBox.Show("You successfully updated this person's information!");
        }
    }
}

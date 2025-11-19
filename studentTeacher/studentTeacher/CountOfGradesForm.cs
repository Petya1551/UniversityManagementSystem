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
    public partial class CountOfGradesForm : Form
    {
        public CountOfGradesForm()
        {
            InitializeComponent();
        }

        private void CountOfGradesForm_Load(object sender, EventArgs e)
        {
            DataStorage.LoadMarksFromTxtFile();

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "2", "3", "4", "5", "6" });
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double selectedGrade = Convert.ToDouble(comboBox1.SelectedItem);

            int count = DataStorage.Marks.Count(m => m.Grade == selectedGrade);

            MessageBox.Show($"The total number of marks {selectedGrade} is: {count}");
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

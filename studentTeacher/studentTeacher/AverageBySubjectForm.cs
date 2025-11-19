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
    public partial class AverageBySubjectForm : Form
    {
        public AverageBySubjectForm()
        {
            InitializeComponent();
        }

        private void AverageBySubjectForm_Load(object sender, EventArgs e)
        {
            DataStorage.LoadMarksFromTxtFile();

            var subjects = DataStorage.Marks
                .Select(m => m.Subject)
                .Distinct()
                .ToList();

            comboBox1.DataSource = subjects;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedSubject = comboBox1.SelectedItem.ToString();

            var marksForSubject = DataStorage.Marks
                .Where(m => m.Subject == selectedSubject)
                .Select(m => m.Grade)
                .ToList();

            if (marksForSubject.Count == 0)
            {
                MessageBox.Show("There are no marks for this CLass!");
                return;
            }

            double average = marksForSubject.Average();
            MessageBox.Show($"The avarage grade of {selectedSubject} is: {Math.Round(average, 2)}");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

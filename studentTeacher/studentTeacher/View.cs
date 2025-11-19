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
    public partial class View : Form
    {
        public View()
        {
            InitializeComponent();
        }

        private void View_Load(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();
            DataStorage.LoadMarksFromTxtFile();

            LoadUsersView();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadUsersView();
        }

        private void marksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadMarksView();
        }

        private void LoadUsersView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataStorage.People
                .Select(p => new
                {
                    p.Name,
                    p.Email,
                    p.FN,
                    p.Phone,
                    p.EGN,
                    p.Role
                })
                .ToList();
        }

        private void LoadMarksView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataStorage.Marks
                .Select(m => new
                {
                    m.StudentName,
                    m.StudentFN,
                    m.Subject,
                    m.Grade
                })
                .ToList();
        }

        private void avarageMarkForClassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AverageBySubjectForm form = new AverageBySubjectForm();
            form.Show();
        }

        private void countOfGradesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CountOfGradesForm form = new CountOfGradesForm();
            form.Show();
        }

        private void avarageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AverageByStudentForm form = new AverageByStudentForm();
            form.Show();
        }

        private void searchStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchStudentForm form = new SearchStudentForm();
            form.Show();
        }
    }
}

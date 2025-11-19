namespace studentTeacher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DataStorage.LoadFromTxtFile();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add add = new Add();
            add.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Update update = new Update();
            update.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DataStorage.LoadFromTxtFile();
            View view = new View();
            view.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddMark addMark = new AddMark();
            addMark.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UpdateMark updateMark = new UpdateMark();
            updateMark.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

namespace studentTeacher
{
    partial class View
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            button1 = new Button();
            menuStrip1 = new MenuStrip();
            tablesToolStripMenuItem = new ToolStripMenuItem();
            usersToolStripMenuItem = new ToolStripMenuItem();
            marksToolStripMenuItem = new ToolStripMenuItem();
            queriesToolStripMenuItem = new ToolStripMenuItem();
            avarageMarkForClassToolStripMenuItem = new ToolStripMenuItem();
            countOfGradesToolStripMenuItem = new ToolStripMenuItem();
            avarageToolStripMenuItem = new ToolStripMenuItem();
            searchStudentToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(31, 46);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(731, 402);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(694, 469);
            button1.Name = "button1";
            button1.Size = new Size(94, 41);
            button1.TabIndex = 1;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { tablesToolStripMenuItem, queriesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // tablesToolStripMenuItem
            // 
            tablesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usersToolStripMenuItem, marksToolStripMenuItem });
            tablesToolStripMenuItem.Name = "tablesToolStripMenuItem";
            tablesToolStripMenuItem.Size = new Size(64, 24);
            tablesToolStripMenuItem.Text = "Tables";
            // 
            // usersToolStripMenuItem
            // 
            usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            usersToolStripMenuItem.Size = new Size(131, 26);
            usersToolStripMenuItem.Text = "Users";
            usersToolStripMenuItem.Click += usersToolStripMenuItem_Click;
            // 
            // marksToolStripMenuItem
            // 
            marksToolStripMenuItem.Name = "marksToolStripMenuItem";
            marksToolStripMenuItem.Size = new Size(131, 26);
            marksToolStripMenuItem.Text = "Marks";
            marksToolStripMenuItem.Click += marksToolStripMenuItem_Click;
            // 
            // queriesToolStripMenuItem
            // 
            queriesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { avarageMarkForClassToolStripMenuItem, countOfGradesToolStripMenuItem, avarageToolStripMenuItem, searchStudentToolStripMenuItem });
            queriesToolStripMenuItem.Name = "queriesToolStripMenuItem";
            queriesToolStripMenuItem.Size = new Size(73, 24);
            queriesToolStripMenuItem.Text = "Queries";
            // 
            // avarageMarkForClassToolStripMenuItem
            // 
            avarageMarkForClassToolStripMenuItem.Name = "avarageMarkForClassToolStripMenuItem";
            avarageMarkForClassToolStripMenuItem.Size = new Size(244, 26);
            avarageMarkForClassToolStripMenuItem.Text = "Avarage Mark for Class";
            avarageMarkForClassToolStripMenuItem.Click += avarageMarkForClassToolStripMenuItem_Click;
            // 
            // countOfGradesToolStripMenuItem
            // 
            countOfGradesToolStripMenuItem.Name = "countOfGradesToolStripMenuItem";
            countOfGradesToolStripMenuItem.Size = new Size(244, 26);
            countOfGradesToolStripMenuItem.Text = "Count of Grades";
            countOfGradesToolStripMenuItem.Click += countOfGradesToolStripMenuItem_Click;
            // 
            // avarageToolStripMenuItem
            // 
            avarageToolStripMenuItem.Name = "avarageToolStripMenuItem";
            avarageToolStripMenuItem.Size = new Size(244, 26);
            avarageToolStripMenuItem.Text = "Avarage Grades";
            avarageToolStripMenuItem.Click += avarageToolStripMenuItem_Click;
            // 
            // searchStudentToolStripMenuItem
            // 
            searchStudentToolStripMenuItem.Name = "searchStudentToolStripMenuItem";
            searchStudentToolStripMenuItem.Size = new Size(244, 26);
            searchStudentToolStripMenuItem.Text = "Search Student";
            searchStudentToolStripMenuItem.Click += searchStudentToolStripMenuItem_Click;
            // 
            // View
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 530);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "View";
            Text = "View";
            Load += View_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tablesToolStripMenuItem;
        private ToolStripMenuItem usersToolStripMenuItem;
        private ToolStripMenuItem marksToolStripMenuItem;
        private ToolStripMenuItem queriesToolStripMenuItem;
        private ToolStripMenuItem avarageMarkForClassToolStripMenuItem;
        private ToolStripMenuItem countOfGradesToolStripMenuItem;
        private ToolStripMenuItem avarageToolStripMenuItem;
        private ToolStripMenuItem searchStudentToolStripMenuItem;
    }
}
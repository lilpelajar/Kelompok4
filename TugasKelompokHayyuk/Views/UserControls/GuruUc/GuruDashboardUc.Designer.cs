namespace TugasKelompokHayyuk.Views.UserControls.GuruUc
{
    partial class GuruDashboardUc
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GuruDashboardUc));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblWelcomeTeacher = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            panel4 = new Panel();
            label6 = new Label();
            dgvSchedules = new DataGridView();
            panel5 = new Panel();
            flpNotGradedStudent = new FlowLayoutPanel();
            panel6 = new Panel();
            lblSubmited = new Label();
            button1 = new Button();
            lblDescription = new Label();
            label1 = new Label();
            label10 = new Label();
            label7 = new Label();
            panel9 = new Panel();
            dgvCoursesTable = new DataGridView();
            label8 = new Label();
            panel10 = new Panel();
            flpShowAllStudents = new FlowLayoutPanel();
            cmbFilter = new ComboBox();
            txtSearchStudent = new TextBox();
            panel11 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            lblTeachingSchedule = new Label();
            label3 = new Label();
            panel3 = new Panel();
            lblAttendance = new Label();
            label5 = new Label();
            panel2 = new Panel();
            lblNotGraded = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).BeginInit();
            panel5.SuspendLayout();
            flpNotGradedStudent.SuspendLayout();
            panel6.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCoursesTable).BeginInit();
            panel10.SuspendLayout();
            panel11.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblWelcomeTeacher
            // 
            lblWelcomeTeacher.Dock = DockStyle.Top;
            lblWelcomeTeacher.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeTeacher.Location = new Point(0, 0);
            lblWelcomeTeacher.Name = "lblWelcomeTeacher";
            lblWelcomeTeacher.Size = new Size(916, 48);
            lblWelcomeTeacher.TabIndex = 0;
            lblWelcomeTeacher.Text = "Welcome, *Teacher name ";
            lblWelcomeTeacher.TextAlign = ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 49);
            label2.Name = "label2";
            label2.Size = new Size(192, 23);
            label2.TabIndex = 2;
            label2.Text = "Tahun ajaran 2025/2026";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(9, 49);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(19, 23);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label6);
            panel4.Controls.Add(dgvSchedules);
            panel4.Location = new Point(11, 364);
            panel4.Name = "panel4";
            panel4.Size = new Size(543, 226);
            panel4.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 0);
            label6.Name = "label6";
            label6.Size = new Size(160, 25);
            label6.TabIndex = 5;
            label6.Text = "Today's Schedules";
            // 
            // dgvSchedules
            // 
            dgvSchedules.AllowUserToAddRows = false;
            dgvSchedules.AllowUserToDeleteRows = false;
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.BackgroundColor = Color.FromArgb(4, 45, 99);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(15, 46, 87);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.Transparent;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSchedules.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(2, 46, 99);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(31, 92, 173);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSchedules.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSchedules.Dock = DockStyle.Bottom;
            dgvSchedules.Location = new Point(0, 40);
            dgvSchedules.Name = "dgvSchedules";
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.RowHeadersWidth = 51;
            dgvSchedules.ScrollBars = ScrollBars.None;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.Size = new Size(543, 186);
            dgvSchedules.TabIndex = 4;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(15, 46, 87);
            panel5.Controls.Add(flpNotGradedStudent);
            panel5.Controls.Add(label7);
            panel5.Location = new Point(569, 364);
            panel5.Name = "panel5";
            panel5.Size = new Size(320, 226);
            panel5.TabIndex = 10;
            // 
            // flpNotGradedStudent
            // 
            flpNotGradedStudent.AutoScroll = true;
            flpNotGradedStudent.Controls.Add(panel6);
            flpNotGradedStudent.Location = new Point(2, 39);
            flpNotGradedStudent.Name = "flpNotGradedStudent";
            flpNotGradedStudent.Size = new Size(341, 184);
            flpNotGradedStudent.TabIndex = 8;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(lblSubmited);
            panel6.Controls.Add(button1);
            panel6.Controls.Add(lblDescription);
            panel6.Controls.Add(label1);
            panel6.Controls.Add(label10);
            panel6.Location = new Point(3, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(311, 88);
            panel6.TabIndex = 0;
            // 
            // lblSubmited
            // 
            lblSubmited.AutoSize = true;
            lblSubmited.Location = new Point(4, 67);
            lblSubmited.Name = "lblSubmited";
            lblSubmited.Size = new Size(143, 20);
            lblSubmited.TabIndex = 9;
            lblSubmited.Text = "2026-11-10 14:30:00";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(4, 45, 99);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(239, 51);
            button1.Name = "button1";
            button1.Size = new Size(69, 34);
            button1.TabIndex = 8;
            button1.Text = "Rate";
            button1.UseVisualStyleBackColor = false;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.DimGray;
            lblDescription.Location = new Point(4, 30);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(97, 17);
            lblDescription.TabIndex = 7;
            lblDescription.Text = "Base Quantities";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(225, 5);
            label1.Name = "label1";
            label1.Size = new Size(84, 23);
            label1.TabIndex = 6;
            label1.Text = " Liverpool";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(1, 2);
            label10.Name = "label10";
            label10.Size = new Size(140, 28);
            label10.TabIndex = 5;
            label10.Text = "Student name";
            // 
            // label7
            // 
            label7.Dock = DockStyle.Top;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(320, 28);
            label7.TabIndex = 6;
            label7.Text = "Not Graded";
            // 
            // panel9
            // 
            panel9.BackColor = Color.White;
            panel9.Controls.Add(dgvCoursesTable);
            panel9.Controls.Add(label8);
            panel9.Location = new Point(9, 610);
            panel9.Name = "panel9";
            panel9.Size = new Size(338, 615);
            panel9.TabIndex = 11;
            // 
            // dgvCoursesTable
            // 
            dgvCoursesTable.AllowUserToAddRows = false;
            dgvCoursesTable.AllowUserToDeleteRows = false;
            dgvCoursesTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCoursesTable.BackgroundColor = Color.FromArgb(168, 199, 240);
            dgvCoursesTable.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(15, 46, 87);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.Transparent;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCoursesTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCoursesTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(2, 46, 99);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(31, 92, 173);
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvCoursesTable.DefaultCellStyle = dataGridViewCellStyle4;
            dgvCoursesTable.Dock = DockStyle.Bottom;
            dgvCoursesTable.Location = new Point(0, 53);
            dgvCoursesTable.Name = "dgvCoursesTable";
            dgvCoursesTable.ReadOnly = true;
            dgvCoursesTable.RowHeadersVisible = false;
            dgvCoursesTable.RowHeadersWidth = 51;
            dgvCoursesTable.ScrollBars = ScrollBars.None;
            dgvCoursesTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCoursesTable.Size = new Size(338, 562);
            dgvCoursesTable.TabIndex = 12;
            // 
            // label8
            // 
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(31, 92, 173);
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(338, 37);
            label8.TabIndex = 8;
            label8.Text = "Announcement";
            label8.TextAlign = ContentAlignment.BottomCenter;
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(4, 45, 99);
            panel10.Controls.Add(flpShowAllStudents);
            panel10.Controls.Add(cmbFilter);
            panel10.Controls.Add(txtSearchStudent);
            panel10.Location = new Point(366, 610);
            panel10.Name = "panel10";
            panel10.Size = new Size(523, 615);
            panel10.TabIndex = 13;
            // 
            // flpShowAllStudents
            // 
            flpShowAllStudents.AutoScroll = true;
            flpShowAllStudents.Location = new Point(3, 53);
            flpShowAllStudents.Name = "flpShowAllStudents";
            flpShowAllStudents.Size = new Size(540, 559);
            flpShowAllStudents.TabIndex = 15;
            // 
            // cmbFilter
            // 
            cmbFilter.FlatStyle = FlatStyle.Popup;
            cmbFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "ALL", "XII", "XI", "X" });
            cmbFilter.Location = new Point(388, 5);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(131, 31);
            cmbFilter.TabIndex = 10;
            cmbFilter.Text = "ALL";
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // txtSearchStudent
            // 
            txtSearchStudent.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchStudent.Location = new Point(3, 5);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.PlaceholderText = "Search student";
            txtSearchStudent.Size = new Size(379, 31);
            txtSearchStudent.TabIndex = 9;
            txtSearchStudent.TextChanged += txtSearchStudent_TextChanged;
            // 
            // panel11
            // 
            panel11.BackColor = Color.White;
            panel11.Controls.Add(tableLayoutPanel1);
            panel11.Location = new Point(12, 128);
            panel11.Name = "panel11";
            panel11.Size = new Size(877, 215);
            panel11.TabIndex = 14;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4080734F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.2959633F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 2, 0);
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Location = new Point(18, 19);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(842, 179);
            tableLayoutPanel1.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(15, 46, 87);
            panel1.Controls.Add(lblTeachingSchedule);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(274, 171);
            panel1.TabIndex = 4;
            // 
            // lblTeachingSchedule
            // 
            lblTeachingSchedule.Dock = DockStyle.Fill;
            lblTeachingSchedule.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            lblTeachingSchedule.ForeColor = Color.White;
            lblTeachingSchedule.Location = new Point(0, 34);
            lblTeachingSchedule.Name = "lblTeachingSchedule";
            lblTeachingSchedule.Size = new Size(274, 137);
            lblTeachingSchedule.TabIndex = 6;
            lblTeachingSchedule.Text = "label13";
            lblTeachingSchedule.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(274, 34);
            label3.TabIndex = 5;
            label3.Text = "Teaching Schedules";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(15, 46, 87);
            panel3.Controls.Add(lblAttendance);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(564, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(275, 171);
            panel3.TabIndex = 7;
            // 
            // lblAttendance
            // 
            lblAttendance.Dock = DockStyle.Fill;
            lblAttendance.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            lblAttendance.ForeColor = Color.White;
            lblAttendance.Location = new Point(0, 34);
            lblAttendance.Name = "lblAttendance";
            lblAttendance.Size = new Size(275, 137);
            lblAttendance.TabIndex = 8;
            lblAttendance.Text = "label15";
            lblAttendance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(275, 34);
            label5.TabIndex = 5;
            label5.Text = "Attendance";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(15, 46, 87);
            panel2.Controls.Add(lblNotGraded);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(283, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(275, 171);
            panel2.TabIndex = 6;
            // 
            // lblNotGraded
            // 
            lblNotGraded.Dock = DockStyle.Fill;
            lblNotGraded.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            lblNotGraded.ForeColor = Color.White;
            lblNotGraded.Location = new Point(0, 34);
            lblNotGraded.Name = "lblNotGraded";
            lblNotGraded.Size = new Size(275, 137);
            lblNotGraded.TabIndex = 7;
            lblNotGraded.Text = "label14";
            lblNotGraded.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(275, 34);
            label4.TabIndex = 5;
            label4.Text = "Not Graded";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GuruDashboardUc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel11);
            Controls.Add(panel10);
            Controls.Add(panel9);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(lblWelcomeTeacher);
            Name = "GuruDashboardUc";
            Size = new Size(916, 1236);
            Load += GuruDashboardUc_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).EndInit();
            panel5.ResumeLayout(false);
            flpNotGradedStudent.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCoursesTable).EndInit();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel11.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcomeTeacher;
        private Label label2;
        private PictureBox pictureBox1;
        private Panel panel4;
        private DataGridView dgvSchedules;
        private Label label6;
        private Panel panel5;
        private Label label7;
        private Panel panel9;
        private Label label8;
        private DataGridView dgvCoursesTable;
        private Panel panel10;
        private Panel panel11;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Label label3;
        private Panel panel3;
        private Label label5;
        private Panel panel2;
        private Label label4;
        private Label lblTeachingSchedule;
        private Label lblAttendance;
        private Label lblNotGraded;
        private FlowLayoutPanel flpNotGradedStudent;
        private Panel panel6;
        private Label lblSubmited;
        private Button button1;
        private Label lblDescription;
        private Label label1;
        private Label label10;
        private TextBox txtSearchStudent;
        private ComboBox cmbFilter;
        private FlowLayoutPanel flpShowAllStudents;
    }
}

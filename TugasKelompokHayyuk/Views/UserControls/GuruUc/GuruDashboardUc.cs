using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TugasKelompokHayyuk.Models;
using TugasKelompokHayyuk.Repository;
using TugasKelompokHayyuk.Views.UserControls.CardsUc;

namespace TugasKelompokHayyuk.Views.UserControls.GuruUc
{
    public partial class GuruDashboardUc : UserControl
    {
        TeacherDashboardRepo teacherDashboardRepo = new TeacherDashboardRepo();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UserModels LoginUser { get; set; }
        public GuruDashboardUc()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void GuruDashboardUc_Load(object sender, EventArgs e)
        {
            lblWelcomeTeacher.Text = "Welcome, " + LoginUser.Username ?? "guest";
            flpNotGradedStudent.Controls.Clear();
            
                DataTable dt = teacherDashboardRepo.ReadStudentGradeIsNull(LoginUser.Username);
                foreach (DataRow row in dt.Rows)
                {
                    CardNotGradedUc notGradedUc = new CardNotGradedUc
                    {
                        StudentName = row["full_name"].ToString(),
                        Description = row["description"].ToString(),
                        ClassaName = row["class_name"].ToString().PadRight(3).Substring(0, 3).Trim().ToUpper()
                        
                    };
                    flpNotGradedStudent.Controls.Add(notGradedUc);
                }
                
            
            dgvSchedules.DataSource = teacherDashboardRepo.ReadTodaySchedule(LoginUser.Username);
            lblTeachingSchedule.Text = teacherDashboardRepo.GetTeachingScheduleAgg(LoginUser.Username).ToString();
            lblNotGraded.Text = teacherDashboardRepo.GetNotGradedAgg(LoginUser.Username).ToString();

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

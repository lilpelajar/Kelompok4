using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TugasKelompokHayyuk.Models;
using TugasKelompokHayyuk.Repository;
using TugasKelompokHayyuk.Services;
using TugasKelompokHayyuk.Views.UserControls.CardsUc;

namespace TugasKelompokHayyuk.Views.UserControls.GuruUc
{
    public partial class GuruDashboardUc : UserControl
    {
        TeacherDashboardRepo teacherDashboardRepo = new TeacherDashboardRepo();
        TeacherService teacherService = new TeacherService();
        StudentModels studentModels = new StudentModels();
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
            dgvSchedules.DataSource = teacherDashboardRepo.ReadTodaySchedule(LoginUser.Username);
            lblTeachingSchedule.Text = teacherDashboardRepo.GetTeachingScheduleAgg(LoginUser.Username).ToString();
            lblNotGraded.Text = teacherDashboardRepo.GetNotGradedAgg(LoginUser.Username).ToString();

            DataTable dt = teacherDashboardRepo.ReadStudentGradeIsNull(LoginUser.Username);
            FlowLayoutPanel flp = flpNotGradedStudent;
            teacherService.GetNotGradedCard(flp, dt);


            DataTable dt2 = teacherDashboardRepo.ShowAllStudents(studentModels);
            FlowLayoutPanel flp2 = flpShowAllStudents;
            teacherService.ShowAllStudentsCard(flp2, dt2);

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

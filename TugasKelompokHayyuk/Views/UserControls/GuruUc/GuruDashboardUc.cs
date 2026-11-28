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

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UserModels LoginUser { get; set; }
        public GuruDashboardUc()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void LoadCard()
        {
            teacherService.StudentsCardFiltered(flpShowAllStudents, cmbFilter.Text);
        }
        private void GuruDashboardUc_Load(object sender, EventArgs e)
        {
            lblWelcomeTeacher.Text = "Welcome, " + LoginUser.Username ?? "guest";
            dgvSchedules.DataSource = teacherDashboardRepo.ReadTodaySchedule(LoginUser.Username);
            lblTeachingSchedule.Text = teacherDashboardRepo.GetTeachingScheduleAgg(LoginUser.Username).ToString();
            lblNotGraded.Text = teacherDashboardRepo.GetNotGradedAgg(LoginUser.Username).ToString();

            DataTable dt = teacherDashboardRepo.ReadStudentGradeIsNull(LoginUser.Username);
            teacherService.GetNotGradedCard(flpNotGradedStudent, dt);

            LoadCard();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCard();
        }

        private void txtSearchStudent_TextChanged(object sender, EventArgs e)
        {
            teacherService.SearchStudents(txtSearchStudent.Text, flpShowAllStudents);
           
        }
    }
}

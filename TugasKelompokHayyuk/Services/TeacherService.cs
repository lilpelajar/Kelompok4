using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using TugasKelompokHayyuk.Models;
using TugasKelompokHayyuk.Repository;
using TugasKelompokHayyuk.Views.UserControls.CardsUc;

namespace TugasKelompokHayyuk.Services
{
    public class TeacherService
    {
        TeacherDashboardRepo TeacherDashboardRepo = new();
        public void GetNotGradedCard(FlowLayoutPanel flp, DataTable dt)
        {
            flp.Controls.Clear();
            foreach (DataRow row in dt.Rows)
            {
                CardNotGradedUc notGradedUc = new()
                {
                    StudentName = row["full_name"].ToString(),
                    Description = row["description"].ToString(),
                    ClassaName = row["class_name"].ToString().PadRight(3).Substring(0, 3).Trim().ToUpper()
                };
                flp.Controls.Add(notGradedUc);
            }
            
        }

        public CardStudentsUc ShowAllStudentsCard(FlowLayoutPanel flp, DataTable dt)
        {
            flp.Controls.Clear();
            CardStudentsUc cardStudentsUc = new();

            foreach (DataRow row in dt.Rows)
            {
                cardStudentsUc = new()
                {
                    FullName = row["full_name"].ToString(),
                    ClassName = row["grade_level"].ToString() + " " + row["class_name"].ToString(),
                    StudentNumber = row["student_number"].ToString(),
                };
                flp.Controls.Add(cardStudentsUc);
            }
            return cardStudentsUc;
        }

        public void StudentsCardFiltered(FlowLayoutPanel flp, string filtered)
        {

            DataTable dt;
            switch (filtered)
            {
                case "ALL":
                    dt = TeacherDashboardRepo.ShowAllStudents();
                    break;
                case "XII":
                case "XI":
                case "X":
                    dt = TeacherDashboardRepo.ShowStudentsFiltered(filtered);
                    break;
                default:
                    dt = TeacherDashboardRepo.ShowAllStudents();
                    break;
            }

            ShowAllStudentsCard(flp, dt);
        }

        public DataTable SearchStudents(string keyword, FlowLayoutPanel flp)
        {
            DataTable dt = new();
            dt = TeacherDashboardRepo.SearchStudents(keyword);
            ShowAllStudentsCard(flp, dt);
            return TeacherDashboardRepo.SearchStudents(keyword);
        }
        
    }

}

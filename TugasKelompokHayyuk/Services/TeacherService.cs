using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TugasKelompokHayyuk.Models;
using TugasKelompokHayyuk.Views.UserControls.CardsUc;

namespace TugasKelompokHayyuk.Services
{
    public class TeacherService
    {
        public void GetNotGradedCard(FlowLayoutPanel flp, DataTable dt)
        {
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

    }

}

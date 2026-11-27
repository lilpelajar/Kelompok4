using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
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
    }
}

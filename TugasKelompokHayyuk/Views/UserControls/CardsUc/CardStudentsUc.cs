using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TugasKelompokHayyuk.Views.UserControls.CardsUc
{
    public partial class CardStudentsUc : UserControl
    {
        public CardStudentsUc()
        {
            InitializeComponent();
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FullName
        {
            get { return lblFullName.Text; }
            set { lblFullName.Text = value; }   
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ClassName
        {
            get { return lblClassName.Text; }
            set { lblClassName.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StudentNumber
        {
            get { return lblStudentNumber.Text; }
            set { lblStudentNumber.Text = value; }
        }

    }
}

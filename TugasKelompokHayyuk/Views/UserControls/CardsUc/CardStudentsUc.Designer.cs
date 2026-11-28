namespace TugasKelompokHayyuk.Views.UserControls.CardsUc
{
    partial class CardStudentsUc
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
            lblFullName = new Label();
            lblClassName = new Label();
            button1 = new Button();
            lblStudentNumber = new Label();
            SuspendLayout();
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(0, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(311, 31);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Lysander Valerian Baudelaire";
            // 
            // lblClassName
            // 
            lblClassName.AutoSize = true;
            lblClassName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClassName.Location = new Point(3, 66);
            lblClassName.Name = "lblClassName";
            lblClassName.Size = new Size(141, 25);
            lblClassName.TabIndex = 1;
            lblClassName.Text = "X MANCHESTER";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(4, 45, 99);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(416, 59);
            button1.Name = "button1";
            button1.Size = new Size(94, 37);
            button1.TabIndex = 2;
            button1.Text = "Detail";
            button1.UseVisualStyleBackColor = false;
            // 
            // lblStudentNumber
            // 
            lblStudentNumber.AutoSize = true;
            lblStudentNumber.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentNumber.Location = new Point(405, 3);
            lblStudentNumber.Name = "lblStudentNumber";
            lblStudentNumber.Size = new Size(105, 28);
            lblStudentNumber.TabIndex = 3;
            lblStudentNumber.Text = "544251149";
            // 
            // CardStudentsUc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblStudentNumber);
            Controls.Add(button1);
            Controls.Add(lblClassName);
            Controls.Add(lblFullName);
            Name = "CardStudentsUc";
            Size = new Size(513, 99);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFullName;
        private Label lblClassName;
        private Button button1;
        private Label lblStudentNumber;
    }
}

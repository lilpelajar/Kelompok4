using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks.Sources;
using TugasKelompokHayyuk.Config;
using TugasKelompokHayyuk.Models;

namespace TugasKelompokHayyuk.Repository
{
    public class TeacherDashboardRepo : database
    {
       
        public DataTable ReadTodaySchedule(string username)
        {
            DataTable dataTable = new DataTable();
            using (var conn = MyConnection())
            {
                conn.Open();
                string query = @"SELECT classes.class_name, classes.grade_level, subjects.subject_name
                                 FROM teacher_subject
                                 JOIN classes ON classes.id = teacher_subject.class_id
                                 JOIN subjects ON subjects.id = teacher_subject.subject_id
                                 JOIN teachers ON teachers.id = teacher_subject.teacher_id 
                                 JOIN users ON teachers.user_id = users.id
                                 WHERE users.username = @username;";
                using (MySqlCommand cmd = new MySqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    using(MySqlDataAdapter adapter = new (cmd))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }

        public DataTable ReadStudentGradeIsNull(string username)
        {
            DataTable dt = new DataTable();
            using(var conn = MyConnection())
            {
                conn.Open();
                string query = @"SELECT classes.class_name, u.full_name, grades.description, grades.created_at
                                 FROM teacher_subject
                                 JOIN grades ON grades.teacher_subject_id = teacher_subject.id
                                 JOIN students ON students.id = grades.student_id
                                 JOIN classes ON classes.id = students.class_id
                                 JOIN users AS u  ON u.id = students.user_id
                                 JOIN teachers ON teachers.id = teacher_subject.teacher_id
                                 JOIN users AS ug ON ug.id = teachers.user_id
                                 WHERE ug.username = @username AND grades.score = 0;";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    using(MySqlDataAdapter adapter = new(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public int GetTeachingScheduleAgg(string username) 
        {
            int schedule = 0;
            using (var conn = MyConnection())
            {
                conn.Open();
                string query = @"SELECT COUNT(classes.id)
                                 FROM teacher_subject
                                 JOIN classes ON classes.id = teacher_subject.class_id
                                 JOIN teachers ON teachers.id = teacher_subject.teacher_id
                                 JOIN users ON users.id = teachers.user_id
                                 WHERE users.username = @username";
                using(MySqlCommand cmd = new MySqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    schedule = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return schedule;
        }

        public int GetNotGradedAgg(string username)
        {
            int notgraded = 0;
            using (var conn = MyConnection())
            {
                conn.Open();
                string query = @"SELECT COUNT(grades.student_id) 
                                 FROM teacher_subject
                                 JOIN teachers ON teachers.id = teacher_subject.teacher_id
                                 JOIN grades ON grades.teacher_subject_id = teacher_subject.id
                                 JOIN users ON users.id = teachers.user_id
                                 WHERE users.username = @username
                                 AND grades.score = 0;";
                using( MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    notgraded = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }        
            return notgraded;
        }

        public DataTable ShowAllStudents()
        {
            DataTable dataTable = new ();
            
            using (var conn = MyConnection())
            {
                conn.Open();
                string query = @"SELECT users.full_name, students.student_number, classes.grade_level, classes.class_name
                                 FROM students 
                                 JOIN users ON users.id = students.user_id
                                 JOIN classes ON classes.id = students.class_id";
                using (MySqlDataAdapter adapter = new(query, conn))
                {
                    adapter.Fill(dataTable);
                }
            }
           return dataTable;
        }

        public DataTable ShowStudentsFiltered(string grade)
        {
            DataTable dataTable = new();
            using(var conn = MyConnection())
            {
                conn.Open();
                string query = @"SELECT users.full_name, students.student_number, classes.grade_level, classes.class_name
                                 FROM students 
                                 JOIN users ON users.id = students.user_id
                                 JOIN classes ON classes.id = students.class_id
                                 WHERE classes.grade_level = @grade_level";
                using(MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@grade_level", grade);
                    using(MySqlDataAdapter adapter = new(cmd))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }

        public DataTable SearchStudents(string keyword)
        {
            DataTable dt = new();
            using(var conn = MyConnection())
            {
                conn.Open();
                string query = @"SELECT users.full_name, students.student_number, classes.grade_level, classes.class_name
                                 FROM students 
                                 JOIN users ON users.id = students.user_id
                                 JOIN classes ON classes.id = students.class_id
                                 WHERE classes.grade_level LIKE @keyword OR users.full_name LIKE @keyword OR students.student_number LIKE @keyword
                                 OR classes.grade_level LIKE @keyword OR classes.class_name LIKE @keyword;";
                using(MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");
                    using(MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }


    }
}

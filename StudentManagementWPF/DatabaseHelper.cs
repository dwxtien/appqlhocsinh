using StudentManagementWPF.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace StudentManagementWPF
{
    public class DatabaseHelper
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["StudentDb"].ConnectionString;

        // ==========================
        // CHECK LOGIN
        // ==========================
        public bool CheckLogin(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM [User] WHERE Username=@u AND Password=@p";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        // ==========================
        // GET ALL CLASS
        // ==========================
        public List<Class> GetClasses()
        {
            List<Class> classes = new List<Class>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Class";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Class c = new Class();
                        c.Id = (int)reader["Id"];
                        c.ClassName = reader["ClassName"].ToString();
                        c.Room = reader["Room"].ToString();

                        classes.Add(c);
                    }
                }
            }

            return classes;
        }

        // ==========================
        // ADD STUDENT
        // ==========================
        public void AddStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Student(FullName, Gender, BirthDate, ClassId, Address) 
                                 VALUES (@fn, @g, @bd, @cid, @addr)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@fn", student.FullName);
                    cmd.Parameters.AddWithValue("@g", student.Gender);
                    cmd.Parameters.AddWithValue("@bd", student.BirthDate);
                    cmd.Parameters.AddWithValue("@cid", student.ClassId);
                    cmd.Parameters.AddWithValue("@addr", student.Address);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==========================
        // GET ALL STUDENTS
        // ==========================
        public List<Student> GetStudents()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Student";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Student s = new Student();
                        s.Id = (int)reader["Id"];
                        s.FullName = reader["FullName"].ToString();
                        s.Gender = reader["Gender"].ToString();
                        s.BirthDate = (DateTime)reader["BirthDate"];
                        s.ClassId = (int)reader["ClassId"];
                        s.Address = reader["Address"].ToString();

                        students.Add(s);
                    }
                }
            }

            return students;
        }
        public void UpdateStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"UPDATE Student 
                         SET FullName=@fn, Gender=@g, BirthDate=@bd, ClassId=@cid, Address=@addr
                         WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@fn", student.FullName);
                    cmd.Parameters.AddWithValue("@g", student.Gender);
                    cmd.Parameters.AddWithValue("@bd", student.BirthDate);
                    cmd.Parameters.AddWithValue("@cid", student.ClassId);
                    cmd.Parameters.AddWithValue("@addr", student.Address);
                    cmd.Parameters.AddWithValue("@id", student.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==========================
        // DELETE STUDENT
        // ==========================
        public void DeleteStudent(int studentId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "DELETE FROM Student WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", studentId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

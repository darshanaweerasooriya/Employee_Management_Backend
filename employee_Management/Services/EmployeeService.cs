using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using employee_Management.Data;
using employee_Management.Models;

namespace employee_Management.Services
{
    public class EmployeeService
    {
        private readonly DbConnection _db;

        public EmployeeService(DbConnection db)
        {
            _db = db;
        }

        public List<Employee> GetAll()
        {
            var list = new List<Employee>();
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM Employees", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Employee
                            {
                                EmployeeId = (int)reader["EmployeeId"],
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Email = reader["Email"].ToString(),
                                DateOfBirth = (DateTime)reader["DateOfBirth"],
                                Salary = (decimal)reader["Salary"],
                                DepartmentId = (int)reader["DepartmentId"]
                            });
                        }
                    }
                }
            }
            return list;
        }
        public void Add(Employee emp)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO Employees (FirstName, LastName, Email, DateOfBirth, Salary, DepartmentId) VALUES (@fn, @ln, @email, @dob, @salary, @dept)", conn))
                {
                    cmd.Parameters.AddWithValue("@fn", emp.FirstName);
                    cmd.Parameters.AddWithValue("@ln", emp.LastName);
                    cmd.Parameters.AddWithValue("@email", emp.Email);
                    cmd.Parameters.AddWithValue("@dob", emp.DateOfBirth);
                    cmd.Parameters.AddWithValue("@salary", emp.Salary);
                    cmd.Parameters.AddWithValue("@dept", emp.DepartmentId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Update(Employee emp)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Employees SET FirstName=@fn, LastName=@ln, Email=@email, DateOfBirth=@dob, Salary=@salary, DepartmentId=@dept WHERE EmployeeId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@fn", emp.FirstName);
                    cmd.Parameters.AddWithValue("@ln", emp.LastName);
                    cmd.Parameters.AddWithValue("@email", emp.Email);
                    cmd.Parameters.AddWithValue("@dob", emp.DateOfBirth);
                    cmd.Parameters.AddWithValue("@salary", emp.Salary);
                    cmd.Parameters.AddWithValue("@dept", emp.DepartmentId);
                    cmd.Parameters.AddWithValue("@id", emp.EmployeeId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}

using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using employee_Management.Data;
using employee_Management.Models;

namespace employee_Management.Services
{
    public class DepartmentService
    {
        private readonly DbConnection _dbConnection;
        public DepartmentService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public List<department> GetAll()
        {
            var list = new List<department>();
            using (var conn = _dbConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT DepartmentId, DepartmentCode, DepartmentName FROM Departments", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new department
                            {
                                DepartmentId = (int)reader["DepartmentId"],
                                DepartmentCode = reader["DepartmentCode"].ToString(),
                                DepartmentName = reader["DepartmentName"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }
        public void Add(department dept)
        {
            using (var conn = _dbConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO Departments (DepartmentCode, DepartmentName) VALUES (@code, @name)", conn))
                {
                    cmd.Parameters.AddWithValue("@code", dept.DepartmentCode);
                    cmd.Parameters.AddWithValue("@name", dept.DepartmentName);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Update(department dept)
        {
            using (var conn = _dbConnection.GetConnection()) 
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Departments SET DepartmentCode=@code, DepartmentName=@name WHERE DepartmentId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@code", dept.DepartmentCode);
                    cmd.Parameters.AddWithValue("@name", dept.DepartmentName);
                    cmd.Parameters.AddWithValue("@id", dept.DepartmentId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = _dbConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Departments WHERE DepartmentId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}

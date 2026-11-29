using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.DataAccess.Repositories
{
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["TrainingCRUDDB"].ConnectionString;
        }
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("GetEmployees", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Employee employee = new Employee
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Email = reader["Email"].ToString(),
                                Position = reader["Position"].ToString()
                            };

                            employees.Add(employee);
                        }
                    }
                }
            }

            return employees;
        }
        public Employee GetEmployeeByID(int id)
        {
            Employee employee = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("GetEmployeeByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            employee = new Employee
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Email = reader["Email"].ToString(),
                                Position = reader["Position"].ToString()
                            };
                        }
                    }
                }
            }

            return employee;
        }
        public int InsertEmployee(Employee employee)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("InsertEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = employee.FirstName;
                    command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = employee.LastName;
                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = employee.Email;
                    command.Parameters.Add("@Position", SqlDbType.NVarChar, 100).Value = employee.Position;

                    connection.Open();

                    int newEmployeeID = Convert.ToInt32(command.ExecuteScalar());

                    return newEmployeeID;
                }
            }
        }
        public bool UpdateEmployee(int id, Employee employee)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("UpdateEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = employee.FirstName;
                    command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = employee.LastName;
                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = employee.Email;
                    command.Parameters.Add("@Position", SqlDbType.NVarChar, 100).Value = employee.Position;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected > 0;
                }
            }
        }
        public bool DeleteEmployee(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("DeleteEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    connection.Open();
                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());
                    return rowsAffected > 0;
                }
            }
        }
    }
}
using System.Collections.Generic;
using EmployeeManagementAPI.DataAccess.Repositories;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.BusinessLogic
{
    public class EmployeeBusinessLogic
    {
        private readonly EmployeeRepository _repository;

        public EmployeeBusinessLogic()
        {
            _repository = new EmployeeRepository();
        }

        public List<Employee> GetEmployees()
        {
            return _repository.GetEmployees();
        }

        public Employee GetEmployeeByID(int id)
        {
            return _repository.GetEmployeeByID(id);
        }

        public int InsertEmployee(Employee employee)
        {
            return _repository.InsertEmployee(employee);
        }

        public bool UpdateEmployee(int id, Employee employee)
        {
            return _repository.UpdateEmployee(id, employee);
        }

        public bool DeleteEmployee(int id)
        {
            return _repository.DeleteEmployee(id);
        }
    }
}
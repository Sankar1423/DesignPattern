using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    internal interface IEmployeeRepository
    {
        List<Employee> GetEmployees();
    }

    internal class EmployeeRepository(IEmployeeHttpService employeeHttpService) : IEmployeeRepository
    {
        public List<Employee> GetEmployees()
        {
            return employeeHttpService.GetEmployees().Select(employee => new Employee
            {
                FullName = $"{employee.FirstName} {employee.LastName}",
                Address = $"{employee.Address.Line1}, {employee.Address.Country}, {employee.Address.Pin}",
                Salary = employee.Salary
            }).ToList();
        }
    }
    internal class Employee
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public long Salary { get; set; }
    }

}

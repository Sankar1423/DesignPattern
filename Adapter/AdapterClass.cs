using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    internal interface IAdapter
    {
        List<Employee> GetEmployees();
    }

    internal class AdapterClass(IEmployeeHttpService employeeHttpService) : IAdapter
    {
        public List<Employee> GetEmployees()
        {
            //Adapter
            return employeeHttpService.GetEmployees().Select(employee => new Employee
            {
                FullName = $"{employee.FirstName} {employee.LastName}",
                Address = $"{employee.Address.Line1}, {employee.Address.Country}, {employee.Address.Pin}",
                Salary = employee.Salary
            }).ToList();
        }
    }


}

using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Text;

namespace Adapter
{
    internal interface IEmployeeHttpService
    {
        List<EmployeeResponse> GetEmployees();
    }

    internal class EmployeeHttpService : IEmployeeHttpService
    {
        public List<EmployeeResponse> GetEmployees()
        {
            return [
                new ()
                {
                    FirstName = "Rahul",
                    LastName = "Tripathi",
                    Salary = 5000,
                    Address = new ()
                    {
                        Line1 = "Address Line 1",
                        Country = "India",
                        Pin = "123456"
                    }
                },
                new ()
                {
                    FirstName = "Ajay",
                    LastName = "Tandan",
                    Salary = 4000,
                    Address = new ()
                    {
                        Line1 = "Address Line 2",
                        Country = "India",
                        Pin = "789789"
                    }
                },
                new ()
                {
                    FirstName = "Salman",
                    LastName = "Khan",
                    Salary = 3000,
                    Address = new ()
                    {
                        Line1 = "Address Line 3",
                        Country = "India",
                        Pin = "101112"
                    }
                }];
        }

    }

    internal class EmployeeResponse
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int Salary { get; set; }
        public EmployeeAddress Address { get; set; }
    }
    internal class EmployeeAddress
    {
        public string? Line1 { get; set; }
        public string? Country { get; set; }
        public string? Pin { get; set; }
    }



}

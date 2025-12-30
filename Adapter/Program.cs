// DI Registration
using Adapter;
using Microsoft.Extensions.DependencyInjection;

var serviceProvider = new ServiceCollection()
.AddScoped<IEmployeeRepository, EmployeeRepository>()
.AddScoped<IEmployeeHttpService, EmployeeHttpService>()
.BuildServiceProvider();


//Client code
var employeeRepository = serviceProvider.GetService<IEmployeeRepository>();
var employees = employeeRepository?.GetEmployees();
foreach (var employee in employees)
{
    Console.WriteLine($"Employee Name:{employee.FullName}, Address: {employee.Address}, Salary: {employee.Salary}");
}
// Making it compatible to the client(program.cs)

Console.ReadLine();
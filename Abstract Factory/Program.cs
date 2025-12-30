//Abstract Factory provides an interface to create families of related objects without specifying their
//concrete classes.

//In simple words:
//👉 Factory of factories
//👉 Creates related UI components together (Button + TextBox + Checkbox)

using AbstractFactory;
using Microsoft.Extensions.DependencyInjection;

var serviceProvider = new ServiceCollection()
.AddScoped<IEmployeeRepository, EmployeeRepository>()
//.AddScoped<IEmployeeHttpService, EmployeeHttpService>()
.BuildServiceProvider();

var

//Client code

employeeRepository = serviceProvider.GetService<IEmployeeRepository>();
var employees = employeeRepository.GetEmployees();

v foreach (var employee in employees)

Console.WriteLine($"Employee Name:

{employee. FullName}, Address: { employee.Address}, Salary: { employee.Salary}
");
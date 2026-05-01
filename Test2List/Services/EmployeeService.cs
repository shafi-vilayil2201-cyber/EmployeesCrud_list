

using Microsoft.AspNetCore.Http.HttpResults;
using Test2List.Data;
using Test2List.Models;

namespace Test2List.Services;

public class EmployeeService : IEmployeeService
{

    public List<Employee> GetAll()
    {
        return EmployeeStore.employees;
    }
    public bool Create(Employee employee)
    {
        EmployeeStore.employees.Add(employee);

        return true;
    }
    public bool Update(int id, Employee employee)
    {
        var emp = EmployeeStore.employees.FirstOrDefault(e => e.Id == id);

        if(emp == null) return false;
        
        emp.Name = employee.Name;
        emp.Department = employee.Department;
        emp.JoinedDate = employee.JoinedDate;

        return true;
    }
    public bool Delete(int id)
    {
        var emp = EmployeeStore.employees.FirstOrDefault(e=> e.Id == id);

        if(emp == null) return false;

        EmployeeStore.employees.Remove(emp);

        return true;


    }
} 
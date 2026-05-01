

using Test2List.Models;

namespace Test2List.Data;

public class EmployeeStore
{
    public static readonly List<Employee> employees = new List<Employee>
    {
        new Employee {Id = 1, Name = "Akash" , Department="DotNet" ,  JoinedDate= new DateTime(2000,5,23)}
    };
    
}



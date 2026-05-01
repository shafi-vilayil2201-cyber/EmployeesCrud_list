
using Test2List.Models;

namespace Test2List.Services;

public interface IEmployeeService
{
    List<Employee> GetAll();
    bool Create(Employee employee);
    bool Update (int id, Employee employee);
    bool Delete (int id);
}
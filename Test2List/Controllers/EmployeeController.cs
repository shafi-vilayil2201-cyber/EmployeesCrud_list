

using Microsoft.AspNetCore.Mvc;
using Test2List.Data;
using Test2List.Models;
using Test2List.Services;

namespace Test2List.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var emp =  _employeeService.GetAll();

        return Ok(emp);
    }
    [HttpPost]
    public IActionResult Create(Employee employee)
    {
        var emp = _employeeService.Create(employee);

        return Ok("done");
    }
    [HttpPut("{id}")]
    public IActionResult Update(int id,Employee employee)
    {
        var emp = _employeeService.Update(id,employee);

        return Ok("done");
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var emp = _employeeService.Delete(id);

        return Ok("Employee is deleted");
    }
}
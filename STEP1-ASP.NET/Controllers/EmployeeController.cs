using EmployeeManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;
using STEP1_ASP.NET.DTO;
using STEP1_ASP.NET.Interface;
using STEP1_ASP.NET.Models;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]


   
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    Name = "Pujitha",
                    Department = "IT",
                    Salary = 45000
                },

                new Employee
                {
                    Id = 2,
                    Name = "Rahul",
                    Department = "HR",
                    Salary = 35000
                }
            };

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Employee ID");
            }

            var employee = new Employee
            {
                Id = id,
                Name = "Pujitha",
                Department = "IT",
                Salary = 45000
            };

            return Ok(employee);
        }

        [HttpGet("error")]
        public IActionResult GetError()
        {
            throw new Exception("Something went wrong!");
        }
    }
}

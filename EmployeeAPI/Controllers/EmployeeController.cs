using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
      private static readonly List<Employee>employees=new List<Employee>()
      {
          new Employee
          {
              Id=1,
              Name="Chaturanan",
              Department="CSE",
              Designation="Student",
              Salary=100000
          },
            new Employee
          {
              Id=2,
              Name="Abhi",
              Department="CSE",
              Designation="Student",
              Salary=100000
          },
            new Employee
          {
              Id=3,
              Name="Alok",
              Department="CSE",
              Designation="Student",
              Salary=100000
          }
      };
     [HttpGet]
     public ActionResult<List<Employee>>GetEmployees()
        {
            return Ok(employees);
        }
        [HttpGet("id")]
             public ActionResult<List<Employee>>GetEmployeeById(int id)
        {
            var employee=employees.FirstOrDefault(t => t.Id ==id);
            if(employee ==null)
            {
              return NotFound("Employee not found");
            }
            return Ok(employees);
        }

    }
}
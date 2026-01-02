using EmployeeManagementWebApi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementWebApi.Dto;
using EmployeeManagementWebApi.Models;

namespace EmployeeManagementWebApi.Controllers
{
    //localhost:xxxx/api/<controller>

    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly EmpDbContext dbContext;

        public EmployeeController(EmpDbContext dbContext)
        {
           this.dbContext = dbContext;
        }

        [HttpGet]       //READ
        public IActionResult GetAllEmployees()
        {
            var allEmp = dbContext.Employees.ToList();

            return Ok(allEmp); 

        }

        [HttpPost]    //CREATE 

        public IActionResult AddEmployee(AddEmployeeDto addEmpDto)
        {
            var EmpEntity = new Employee()     //employee is what we have in dataabse as a table and addEmpDto is used to validate and pur correct values. DTO IS DATA TRANSFER OBJECTS
            {
                Name = addEmpDto.Name,
                Email = addEmpDto.Email,
                Phone = addEmpDto.Phone,
                Salary = addEmpDto.Salary,
            };

            dbContext.Employees.Add(EmpEntity);
            dbContext.SaveChanges();
            return Ok(EmpEntity);
               
        }

        [HttpPut]    //UPDATE
        [Route("{id:int}")]  
        public IActionResult UpdateEmployee(int id, UpdateEmployeeDto updateEmpDto)
        {
            var ExistingEmp = dbContext.Employees.Find(id);

            if(ExistingEmp == null)
            {
                return NotFound("Employee not found");
            }

            ExistingEmp.Name = updateEmpDto.Name;
            ExistingEmp.Salary = updateEmpDto.Salary;
            ExistingEmp.Email = updateEmpDto.Email;
            ExistingEmp.Phone = updateEmpDto.Phone;

            dbContext.SaveChanges();
            return Ok(ExistingEmp);
        }

        [HttpDelete]   //DELETE
        [Route("{id:int}")]

        public IActionResult DeleteEmployee(int id)
        {
            var EmployeeToDelete = dbContext.Employees.Find(id);

            if(EmployeeToDelete == null)
            {
                return NotFound("Employee does not exist");
            }

            dbContext.Employees.Remove(EmployeeToDelete);   
            dbContext.SaveChanges();
            return Ok(EmployeeToDelete);

        }

    }
}

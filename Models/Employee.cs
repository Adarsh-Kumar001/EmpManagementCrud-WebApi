using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementWebApi.Models
{
    public class Employee
    { 
        public int Id { get; set; }                               //each type shoud be either required or nullabe(?)

        public required string Name { get; set; }                //adding a required before data type makes this required 

        public string? Email { get; set; }                      //adding ? after data type makes it nullabe, means it can be null 

        public string? Phone { get; set; }

        
        public required decimal Salary { get; set; }
    }
}

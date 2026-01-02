namespace EmployeeManagementWebApi.Dto
{
    public class AddEmployeeDto     //use to add a new employee to database, its used to validate if data type and fields matches or not, 
    {
        public required string Name { get; set; }                 //Id is not needed as its added by default by EntityFramework

        public string? Email { get; set; }                      

        public string? Phone { get; set; }

        public required decimal Salary { get; set; }

    }
}

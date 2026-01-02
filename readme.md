# Dot net core web api 

# Setup

- First Install two NuGet packages -> Microsoft.EntityFramweorkCore.SqlServer and Microsoft.EntityFramworkCore.Tools

# Models

- Then create models folder to have the model schema for Employee, each field shoudl be marked reuqired or nullabe based on if its always required or not

# Connection String

- Then in appsettings.json add a new json value of ConnectionString having key as the name of connection string and value as the string.
- The connection string has server name, database name and trustedconection = true. In code first approach the db name should be new so that db and all tables can be created from code,

# Model - DbContext

- Now create a model folder and create a new DbContext for employee. in that inherit the class from DbContext (which comes from EntityFrameworkCore). 
- Now create a constructor for the EmpDbContext with DbContextOptions as a parameter having the controller name as type and name it as options, then send this options to base class.
- Now after this constructor create a DbSet with type as Employee.cs and name it as Employees. 

# Program.cs

- In program.cs which is the start point. We need to inject the DbContext class we created to the builer. using AddDbContext with type as our EmpDbContext and options => the connection string 

# Migration

- IN code first approach, we create the db and tables from code. Db name is there in connection string. Now to create the db and table migration is used. 
- Go to tools, NuGet Package manager then package manager console. In the console we need to write the two commands for migration 
- First write -> add-migration "migration name" then press enter. This creates a new migration folder and it has the migration classes. It has C# way to create tables in db.
- Now we need to run this migration write -> update-database then press enter.
- To check if migration has run sucessfully go to sql server and check if tables have been ceated. 

# Controller 

- Create a new controller with name EmployeeController.cs and Api controller Empty as template. The controller always end with Controller suffix to know its a controller endpoint.
- The controller deines the routes and REST API endpoints -> CRUD operations can be done through it. 
- First a DbContext is created that links to database and a constructor is use dot initialize it 
- This DbContext.Add(), Find() and Remove()..etc can be used to alter table data
- Each route retuns IActionResult which is Ok(), NotFound(), BadRequest() etc
- Dto = Data Transfer Object is used to transfer data to Table. 

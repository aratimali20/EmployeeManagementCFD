# Employee Management System – Code First

## 1. Project Overview

The **Employee Management System** is an ASP.NET Core MVC web application developed using Entity Framework Core Code First approach and SQL Server.

The application helps manage employees, departments, designations, projects, and employee-project assignments. It also provides LINQ-based reports, searching, sorting, pagination, and dashboard statistics.

## 2. Technologies Used

- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- SQL Server
- LINQ
- Razor Views
- HTML5
- CSS3
- Bootstrap
- JavaScript
- Dependency Injection

## 3. Project Structure

```text
EmployeeManagementCFD
│
├── Controllers
│   ├── HomeController.cs
│   ├── EmployeeController.cs
│   ├── DepartmentController.cs
│   ├── DesignationController.cs
│   ├── ProjectController.cs
│   └── EmployeeProjectController.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── Models
│   ├── Employee.cs
│   ├── Department.cs
│   ├── Designation.cs
│   ├── Project.cs
│   └── EmployeeProject.cs
│
├── ViewModels
│
├── Views
│   ├── Home
│   ├── Employee
│   ├── Department
│   ├── Designation
│   ├── Project
│   └── EmployeeProject
│
├── wwwroot
│   ├── css
│   ├── js
│   └── lib
│
├── appsettings.json
└── Program.cs
```

## 4. Main Features

### Employee Management
- Add new employees
- View employee list
- Edit employee information
- View employee details
- Delete employees
- Department and designation dropdowns
- Server-side validation

### Department Management
- Create departments
- View department list
- Edit department information
- Delete departments

### Designation Management
- Create designations
- View designation list
- Edit designation information
- Delete designations

### Project Management
- Create and manage projects
- View project details
- Edit and delete projects

### Employee Project Assignment
- Assign employees to projects
- View employee-project assignments
- Remove project assignments
- Prevent duplicate assignments through controller validation

## 5. Database Relationships

- One Department can have multiple Employees.
- One Designation can be assigned to multiple Employees.
- One Employee can be assigned to multiple Projects.
- One Project can have multiple Employees.
- Employee and Project relationships are maintained through the EmployeeProject table.

## 6. LINQ Modules (D01–D10)

| Module | Functionality |
|---|---|
| D01 | Employees with Salary Above 50000 |
| D02 | Employee Search |
| D03 | Employee Report |
| D04 | Department Summary |
| D05 | Top 5 Highest Paid Employees |
| D06 | Salary Aggregate Functions |
| D07 | Inner Join and Left Join Reports |
| D08 | Sorting and Pagination |
| D09 | Dashboard Statistics |
| D10 | Employee Search Report and CSV Export |

## 7. Validation and Error Handling

- Required field validation
- String length validation
- Email address validation
- Salary range validation
- Unique Employee Email constraint
- Duplicate employee email handling
- Invalid ID handling
- Missing record handling
- Dropdown validation

## 8. Database Configuration

The project uses SQL Server.

Update the connection string in `appsettings.json` according to your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DBCS": "Server=localhost\\SQLEXPRESS;Database=EmployeeManagementCFD_DB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## 9. How to Run the Project

1. Open the solution in Visual Studio.
2. Check the SQL Server connection string.
3. Open Package Manager Console.
4. Select the project containing `ApplicationDbContext` as the Default Project.
5. Run the following commands if migrations need to be created or applied:

```powershell
Add-Migration InitialCreate
Update-Database
```

6. Build the solution.
7. Run the application using Visual Studio.
8. Open the Home/Dashboard page.

**Note:** If migrations already exist and the database is already updated, do not create another InitialCreate migration. Use the existing migrations.

## 10. Testing

The following areas should be tested before submission:

- Employee CRUD operations
- Department CRUD operations
- Designation CRUD operations
- Project CRUD operations
- Employee-project assignment
- Validation messages
- Duplicate email handling
- Search and filtering
- Sorting and pagination
- LINQ reports
- CSV export
- Dashboard statistics

## 11. Screenshots for Submission

Include screenshots of:

1. Home/Dashboard page
2. Employee Create page
3. Employee List page
4. Employee Edit and Details pages
5. Department List and Create pages
6. Designation List and Create pages
7. Project Management page
8. Employee Project Assignment page
9. LINQ Reports
10. SQL Server database tables
11. CSV Export result
12. Validation test cases

## 12. Seed Data Requirement

The assignment requires:

- Minimum 5 Departments
- Minimum 6 Designations
- Minimum 20 Employees

Verify the actual database record counts before final submission.

## 13. Conclusion

The Employee Management System demonstrates ASP.NET Core MVC development using Entity Framework Core Code First, SQL Server, database relationships, CRUD operations, validation, LINQ queries, and reporting features.

**Project Name:** EmployeeManagementCFD  
**Framework:** ASP.NET Core MVC (.NET 10)  
**Database:** SQL Server  
**Approach:** Entity Framework Core Code First

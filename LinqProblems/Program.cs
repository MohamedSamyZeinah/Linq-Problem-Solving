// See https://aka.ms/new-console-template for more information
using LinqProblems.Models;

Console.WriteLine("Hello, World!");
var _context = new Context();

int count = 0;

#region Test Connection
//var emps = _context.Employees.Skip(3000).Take(10).ToList();

//foreach (var emp in emps)
//{
//    Console.WriteLine(emp);
//    Console.WriteLine("------------------------------------------------------------------------ \n");
//} 
#endregion

#region Q1
//Question 1: Get All Employee Names
//Goal: Retrieve and print the names of all employees from the Employees table.

//var empsNames = _context.Employees.Select(e => new { e.Fname, e.Lname }).ToList();

//int count = 0;
//foreach (var emp in empsNames)
//{
//    count++;
//    Console.WriteLine($"{count}: Full name = {emp.Fname} {emp.Lname}");
//    Console.WriteLine("-----------------------------------------------------------------");
//} 
#endregion

#region Q2
//Question 2: Filter Employees by Department
//Goal: Retrieve all employees who work in the “Research” department (or any name you have in your data).


//This Old Solution
//var result = _context.Departments.Where(d => d.Dname == "DP1")
//    .Select(d => d.Employees.Select(e => e.Fname).ToList())
//    .ToList();


//foreach (var emp in result)
//{
//    foreach (var e in emp)
//    {
//        Console.WriteLine(e);
//        Console.WriteLine("------------------------------------------------------------------------ \n");
//    }
//}


//New Optmized Solution:
//var result = _context.Departments.Where(d => d.Dname == "DP3")
//    .SelectMany(d => d.Employees)
//    .Select(e => new { e.Fname, e.Lname });

//foreach (var emp in result)
//{
//    count++;
//    Console.WriteLine($"{count}: Full name = {emp.Fname} {emp.Lname}");
//    Console.WriteLine("-------------------------------------------------------------------------------");
//} 
#endregion

#region Q3
//Question 3: Sort Employees by Name
//Goal: Retrieve all employees sorted alphabetically by their first name, then by last name (as a secondary sort).


//var emps = _context.Employees
//    .OrderBy(e => e.Fname)
//    .ThenBy(e => e.Lname)
//    .Select(e => new { e.Fname, e.Lname })
//    .ToList();

//foreach (var emp in emps)
//{
//    count++;
//    Console.WriteLine($"{count}: Full name = {emp.Fname} {emp.Lname}");
//}


#endregion

#region Q4

//Question 4: Get All Employees Who Have Dependents
//Goal: Retrieve all employees who have at least one dependent (child, spouse, etc.)
//and display their names.


//var empsHaveDependent = _context.Employees.Where(e => e.Dependents.Any())
//    .Select(e => new
//    {
//        e.Fname,
//        e.Lname,
//        DependentCount = e.Dependents.Count()
//    });

//foreach (var emp in empsHaveDependent)
//{
//    count++;
//    Console.WriteLine($"{count}: Full name = {emp.Fname} {emp.Lname}, Dependent Count= {emp.DependentCount}");
//    Console.WriteLine("-------------------------------------------------------------------------------");
//}
#endregion

#region Q5
//Question 5: Get Projects with No Employees Assigned
//Goal: Retrieve all projects that don’t have any employees working on them
//(using the Works_For or navigation property between Projects and Employees).

var empsWithNoProjrcts = _context.Employees.Where(e => !e.Works_fors.Any())
    .Select(e => new
    {
        FullName = e.Fname + " " + e.Lname
    });

foreach (var emp in empsWithNoProjrcts)
{
    count++;
    Console.WriteLine($"{count}: Full name = {emp.FullName} .");
    Console.WriteLine("-------------------------------------------------------------------------------");
}


//var projectsWithNoEmployees = _context.Projects
//    .Where(p => !p.Works_fors.Any())
//    .Select(p => new
//    {
//        p.Pname,
//        Department = p.Department.Dname
//    });

//foreach (var proj in projectsWithNoEmployees)
//{
//    Console.WriteLine($"{proj.Pname} (Department: {proj.Department}) has no employees assigned.");
//}

#endregion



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


#region Phase 1 Core & Filtering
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

//var empsWithNoProjrcts = _context.Employees.Where(e => !e.Works_fors.Any())
//    .Select(e => new
//    {
//        FullName = e.Fname + " " + e.Lname
//    });

//foreach (var emp in empsWithNoProjrcts)
//{
//    count++;
//    Console.WriteLine($"{count}: Full name = {emp.FullName} .");
//    Console.WriteLine("-------------------------------------------------------------------------------");
//}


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

#endregion


#region Q6
//Question 6 — Using First() and FirstOrDefault()
//🎯 Goal:
//Retrieve the first employee in your database and print their full name.
//Then, try to safely handle the case when there are no employees using FirstOrDefault()
//Note : var emp = _context.Employees.FirstOrDefault(e => e.DeptId == 1); gives the first employee in the specific department


//var firstEmp = _context.Employees.First();
//Console.WriteLine($"The First Employee is: {firstEmp.Fname} {firstEmp.Lname}");

//var firstEmp_SaftyCase = _context.Employees.FirstOrDefault();
//if (firstEmp_SaftyCase != null)
//    Console.WriteLine($"The First Employee is: {firstEmp_SaftyCase.Fname} {firstEmp_SaftyCase.Lname}");
//else
//    Console.WriteLine("There is no No employees found.");
#endregion

#region Q7
//🧩 Question 7 — Using Single() and SingleOrDefault()
//🎯 Goal:
//Retrieve a specific employee by their Id (e.g., EmpId = 1),
//using both Single() and SingleOrDefault().
//Single() → Returns exactly one matching element.
//Throws an exception if no elements or more than one element match.
//SingleOrDefault() → Returns one element or null if none match,
//but still throws if multiple matches exist.


//var EmpById = _context.Employees.Single(e => e.SSN == 3);
//Console.WriteLine($"The Employee which founded by Id is : {EmpById.Fname} {EmpById.Lname}");

//var isExistEmp = _context.Employees.SingleOrDefault(e => e.SSN == 7000);
//if (isExistEmp != null)
//    Console.WriteLine($"The Employee which founded by Id is : {isExistEmp.Fname} {isExistEmp.Lname}");
//else
//    Console.WriteLine("There is no Employee with this id");

////still throws if multiple matches exist.
//var multiRows = _context.Employees.SingleOrDefault(e => e.Fname == "Jane");
//Console.WriteLine(multiRows.Address); 
#endregion

#region Q8
//🧩 Question 8 — Using Last() and LastOrDefault()
//🎯 Goal:
//Retrieve the last employee from the Employees table and print their full name.
//Then safely handle the case when the table is empty using LastOrDefault().
//Note:
//Last() returns the last element in a sequence.
//LastOrDefault() returns the last element or null if empty.
//✅ Works only if the sequence is ordered (or inherently ordered like Id or SSN).



//try
//{
//    var lastEmp = _context.Employees.OrderBy(e => e.SSN).Last();
//    Console.WriteLine($"The Last Employee is: {lastEmp.Fname} {lastEmp.Lname}");

//}
//catch (InvalidOperationException)
//{
//    Console.WriteLine("There is not Employess founded");
//}

//var lastEmp_SaftyCase = _context.Employees.OrderBy(e => e.SSN).LastOrDefault();
//if (lastEmp_SaftyCase != null)
//    Console.WriteLine($"The Last Employee is: {lastEmp_SaftyCase.Fname} {lastEmp_SaftyCase.Lname}");
//else
//    Console.WriteLine("There is no employees found."); 
#endregion

#region Q9
//Question 8 — ElementAt() & ElementAtOrDefault()
//Goal:
//Retrieve the 3rd employee (index 2) from _context.Employees and print their full name using ElementAt().
//Then do a safe version using ElementAtOrDefault() and handle the case where there are fewer than 3 employees.
//❌ ElementAt(index) throws if the index is out of range.
//✅ ElementAtOrDefault(index) returns null (or default) when out of range — check for null before accessing properties.
//✅ Pest Practice : Use OrderBy before ElementAt To Enforce the order by custome code not by il generated code.


//var EmpNumber3 = _context.Employees.OrderBy(e => e.SSN).ElementAt(2);
//Console.WriteLine($"The 3rd Employee is: {EmpNumber3.Fname} {EmpNumber3.Lname}");

//var EmpNumber3_Safe = _context.Employees.OrderBy(e => e.SSN).ElementAtOrDefault(8000);
//if (EmpNumber3_Safe != null)
//    Console.WriteLine($"The 3rd Employee is: {EmpNumber3_Safe.Fname} {EmpNumber3_Safe.Lname}");
//else
//    Console.WriteLine("The index is out of range"); 
#endregion

#region Q10
//🧩 Question 10 — Skip() and Take()
//Goal:
//Get a small “page” of employees from your database.
//Requirements:
//Retrieve employees ordered by SSN.
//Skip the first 3 employees.
//Take the next 2 employees.
//Print their full names and SSNs.
//Hints:
//.Skip(n) ignores the first n records.
//.Take(m) returns the next m records.
//They are often used together for paging (e.g., page 2 of 5).

//var PaginatedEmps = _context.Employees
//    .OrderBy(e => e.SSN)
//    .Skip(3)
//    .Take(2)
//    .Select(e => new {e.Fname, e.Lname, e.SSN});

//foreach (var employee in PaginatedEmps)
//{
//    count++;
//    Console.WriteLine($"{count}: {employee.Fname} {employee.Lname}, SSN= {employee.SSN}");
//    Console.WriteLine("----------------------------------------------------------------------");
//}

//int pageNumber = 2;
//int pageSize = 2;
//var page = _context.Employees
//    .OrderBy(e => e.SSN)
//    .Skip((pageNumber - 1) * pageSize)
//    .Take(pageSize);

#endregion

//Question 11 — TakeWhile() & SkipWhile()
//Order employees by their SSN.
//Use TakeWhile to get all employees with SSN < 5.
//Then use SkipWhile to skip all employees with SSN < 5, and print the rest.
//Print both lists with clear headers.

//TakeWhile(predicate) Takes elements as long as the condition is true — stops at the first false.
//SkipWhile(predicate) Skips elements while the condition is true — starts including once it becomes false.
//⚠ Note: Both depend on order, so always use .OrderBy(...) to get predictable results.
//⚠ TakeWhile and SkipWhile are LINQ-to-Objects operators only — they depend on the order of an in-memory sequence, not the database engine.
//❌❌❌ EF Core tries to translate TakeWhile into SQL —  it cannot, because SQL doesn’t have a native “take while condition true” concept.



var takeWhileEmps = _context.Employees
    .OrderBy(e => e.SSN)
    .AsEnumerable()
    .TakeWhile(e => e.SSN < 5)
    .Select(e => e.SSN);

foreach (var item in takeWhileEmps)
{
    count++;
    Console.WriteLine($"SSN= {item}");    // 1, 2, 3, 4
    Console.WriteLine("--------------------------------------");
}

var skipWhileEmps = _context.Employees
    .OrderBy(e => e.SSN)
    .AsEnumerable()
    .SkipWhile(e => e.SSN < 5)  // 5, 6, 7, 8, .....
    .Select(e => e.SSN);
Console.WriteLine("---------------------------------------------------------------------------");

foreach (var item in skipWhileEmps)
{
    count++;
    Console.WriteLine($"SSN= {item}");
    Console.WriteLine("--------------------------------------");
}
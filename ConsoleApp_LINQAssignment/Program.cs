using ConsoleApp_LINQAssignment;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQAssignment
{
   

   

    class Program
    {
        static List<Employee> employees = new List<Employee>();
        static List<Department> departments = new List<Department>();

        static void Main()
        {
            SeedData();

            Console.WriteLine("\n===== LINQ Assignment Results =====\n");

            FilteringExamples();
            ProjectionExamples();
            OrderingExamples();
            GroupingExamples();
            DistinctExamples();
            PaginationExamples();
            JoiningExamples();

            Console.WriteLine("\n===== End of Results =====");
        }

        // 🔹 Seed Employee and Department Data
        static void SeedData()
        {
            employees = new List<Employee>
            {
                new Employee{Id=101, Name="Arun", Branch="Hyd", Department="Admin", Salary=48000},
                new Employee{Id=102, Name="Bala", Branch="Chn", Department="Developer", Salary=55000},
                new Employee{Id=103, Name="Charan", Branch="Pune", Department="IT", Salary=60000},
                new Employee{Id=104, Name="Deepa", Branch="Hyd", Department="Developer", Salary=47000},
                new Employee{Id=105, Name="Esha", Branch="Chn", Department="IT", Salary=62000},
                new Employee{Id=106, Name="Farhan", Branch="Pune", Department="Admin", Salary=51000},
                new Employee{Id=107, Name="Gopi", Branch="Hyd", Department="Developer", Salary=57000},
                new Employee{Id=108, Name="Harini", Branch="Chn", Department="Admin", Salary=49000},
                new Employee{Id=109, Name="Isha", Branch="Pune", Department="Developer", Salary=59000},
                new Employee{Id=110, Name="Jaya", Branch="Hyd", Department="IT", Salary=61000},
                new Employee{Id=111, Name="Kiran", Branch="Chn", Department="Admin", Salary=52000},
                new Employee{Id=112, Name="Lalitha", Branch="Pune", Department="Developer", Salary=48000},
                new Employee{Id=113, Name="Mohan", Branch="Hyd", Department="IT", Salary=60000},
                new Employee{Id=114, Name="Neha", Branch="Chn", Department="Developer", Salary=57000},
                new Employee{Id=115, Name="Omkar", Branch="Pune", Department="Admin", Salary=54000},
                new Employee{Id=116, Name="Priya", Branch="Hyd", Department="Developer", Salary=59000},
                new Employee{Id=117, Name="Qadir", Branch="Chn", Department="IT", Salary=61000},
                new Employee{Id=118, Name="Rohit", Branch="Pune", Department="Developer", Salary=58000},
                new Employee{Id=119, Name="Sita", Branch="Hyd", Department="Admin", Salary=47000},
                new Employee{Id=120, Name="Teja", Branch="Chn", Department="IT", Salary=60000}
            };

            departments = new List<Department>
            {
                new Department{DepartmentName="Admin", Head="Mr. Rao"},
                new Department{DepartmentName="Developer", Head="Ms. Devi"},
                new Department{DepartmentName="IT", Head="Mr. Kumar"}
            };
        }

        // 🔹 Filtering
        static void FilteringExamples()
        {
            Console.WriteLine("=== Filtering Examples ===");

            var hydEmployees = employees.Where(e => e.Branch == "Hyd");
            Console.WriteLine("\nEmployees in Hyd:");
            PrintEmployees(hydEmployees);

            var startsWithA = employees.Where(e => e.Name.StartsWith("A"));
            Console.WriteLine("\nEmployees whose name starts with 'A':");
            PrintEmployees(startsWithA);

            var endsWithA = employees.Where(e => e.Name.EndsWith("a"));
            Console.WriteLine("\nEmployees whose name ends with 'a':");
            PrintEmployees(endsWithA);

            var hydDevelopers = employees.Where(e => e.Branch == "Hyd" && e.Department == "Developer");
            Console.WriteLine("\nEmployees in Hyd and Developer Department:");
            PrintEmployees(hydDevelopers);

            var nameContainsHa = employees.Where(e => e.Name.IndexOf("ha", StringComparison.OrdinalIgnoreCase) >= 0);
            Console.WriteLine("\nEmployees whose name contains 'ha':");
            PrintEmployees(nameContainsHa);

            var salaryBelow50K = employees.Where(e => e.Salary < 50000);
            Console.WriteLine("\nEmployees with salary < 50000:");
            PrintEmployees(salaryBelow50K);
        }

        // 🔹 Projection
        static void ProjectionExamples()
        {
            Console.WriteLine("\n=== Projection Examples ===");

            var allNames = employees.Select(e => e.Name);
            Console.WriteLine("\nAll Employee Names: " + string.Join(", ", allNames));

            var idsAndNames = employees.Select(e => new { e.Id, e.Name });
            Console.WriteLine("\nEmployee IDs and Names:");
            foreach (var e in idsAndNames)
                Console.WriteLine($"ID: {e.Id}, Name: {e.Name}");
        }

        // 🔹 Ordering
        static void OrderingExamples()
        {
            Console.WriteLine("\n=== Ordering Examples ===");

            var descById = employees.OrderByDescending(e => e.Id);
            Console.WriteLine("\nEmployees in descending order by ID:");
            PrintEmployees(descById);

            var ascBySalary = employees.OrderBy(e => e.Salary);
            Console.WriteLine("\nEmployees in ascending order by Salary:");
            PrintEmployees(ascBySalary);

            var descBySalary = employees.OrderByDescending(e => e.Salary);
            Console.WriteLine("\nEmployees in descending order by Salary:");
            PrintEmployees(descBySalary);
        }

        // 🔹 Grouping
        static void GroupingExamples()
        {
            Console.WriteLine("\n=== Grouping Examples ===");

            var groupByBranch = employees.GroupBy(e => e.Branch)
                .Select(g => new { Branch = g.Key, Count = g.Count() });
            Console.WriteLine("\nGroup by Branch (Employee Count):");
            foreach (var g in groupByBranch)
                Console.WriteLine($"{g.Branch} - {g.Count} employees");

            var groupByDept = employees.GroupBy(e => e.Department)
                .Select(g => new { Department = g.Key, AvgSalary = g.Average(e => e.Salary) });
            Console.WriteLine("\nGroup by Department (Average Salary):");
            foreach (var g in groupByDept)
                Console.WriteLine($"{g.Department} - Avg Salary: Rs.{g.AvgSalary}");
        }

        // 🔹 Distinct
        static void DistinctExamples()
        {
            Console.WriteLine("\n=== Distinct Examples ===");

            var distinctDept = employees.Select(e => e.Department).Distinct();
            Console.WriteLine("\nDistinct Departments: " + string.Join(", ", distinctDept));

            var distinctBranch = employees.Select(e => e.Branch).Distinct();
            Console.WriteLine("Distinct Branches: " + string.Join(", ", distinctBranch));
        }

        // 🔹 Pagination
        static void PaginationExamples()
        {
            Console.WriteLine("\n=== Pagination Examples ===");

            var skip10Take10 = employees.Skip(10).Take(10);
            Console.WriteLine("\nEmployees (Skip 10, Take 10):");
            PrintEmployees(skip10Take10);

            var alternateEmployees = employees.Where((e, index) => index % 2 == 0);
            Console.WriteLine("\nAlternate Employees (IDs 101, 103, 105...):");
            PrintEmployees(alternateEmployees);
        }

        // 🔹 Joining
        static void JoiningExamples()
        {
            Console.WriteLine("\n=== Joining Examples ===");

            var empDeptJoin = employees.Join(
                departments,
                e => e.Department,
                d => d.DepartmentName,
                (e, d) => new
                {
                    e.Name,
                    e.Department,
                    DepartmentHead = d.Head
                });

            Console.WriteLine("\nEmployee | Department | Department Head");
            Console.WriteLine("--------------------------------------");
            foreach (var item in empDeptJoin)
            {
                Console.WriteLine($"{item.Name,-10} | {item.Department,-10} | {item.DepartmentHead}");
            }
        }

        // 🔹 Helper: Print Employee List
        static void PrintEmployees(IEnumerable<Employee> list)
        {
            foreach (var e in list)
                Console.WriteLine($"ID: {e.Id}, Name: {e.Name}, Branch: {e.Branch}, Dept: {e.Department}, Salary: Rs.{e.Salary}");
        }
    }
}

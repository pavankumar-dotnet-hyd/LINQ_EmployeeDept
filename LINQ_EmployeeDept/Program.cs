using LINQ_EmployeeDept;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqHandsOn
{
    class Program
    {
        static void Main(string[] args)
        {
            var employees = GetEmployees();
            var departments = GetDepartments();

            // 1. Filtering (Where)
            Console.WriteLine("Employees with Salary > 60000:");
            PrintEmployees(GetHighSalary(employees, 60000));

            // 2. Projection (Select)
            Console.WriteLine("Employee Names and Salaries:");
            PrintNameSalary(GetNameAndSalary(employees));

            // 3. Sorting (OrderByDescending)
            Console.WriteLine("Employees Sorted by Salary (Descending):");
            PrintEmployees(GetSortedBySalaryDescending(employees));

            // 4. Grouping (GroupBy)
            Console.WriteLine("Grouped by Department:");
            PrintGroupedByDepartment(employees);

            // 5. Joining (Join)
            Console.WriteLine("Joined Data (Employee + Department):");
            PrintJoinedEmployeeDepartment(employees, departments);

            // 6. Distinct
            Console.WriteLine("Distinct Employee Names:");
            PrintDistinctNames(employees);

            // 7. Pagination
            Console.WriteLine("Pagination (Page 2, PageSize 2):");
            PrintEmployees(GetPaged(employees, pageNumber: 2, pageSize: 2));
        }

        // --- Data setup ---
        static List<Employee> GetEmployees() => new List<Employee>
        {
            new Employee { Id = 1, Name = "Pavan Kumar",  Department = "IT",      Salary = 60000, DepartmentId = 1 },
            new Employee { Id = 2, Name = "Samith", Department = "HR",      Salary = 50000, DepartmentId = 2 },
            new Employee { Id = 3, Name = "Akhil", Department = "IT",      Salary = 70000, DepartmentId = 1 },
            new Employee { Id = 4, Name = "Jayanth",  Department = "Finance", Salary = 80000, DepartmentId = 3 },
            new Employee { Id = 5, Name = "Dhanunjai",  Department = "Finance", Salary = 65000, DepartmentId = 3 },
            new Employee { Id = 6, Name = "Pavan Kumar",  Department = "IT",      Salary = 60000, DepartmentId = 1 }
        };

        static List<Department> GetDepartments() => new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" },
            new Department { DepartmentId = 2, DepartmentName = "HR" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" }
        };

        // --- LINQ Methods ---
        static IEnumerable<Employee> GetHighSalary(IEnumerable<Employee> employees, decimal threshold)
        {
            return employees.Where(e => e.Salary > threshold);
        }

        static IEnumerable<(string Name, decimal Salary)> GetNameAndSalary(IEnumerable<Employee> employees)
        {
            return employees.Select(e => (e.Name, e.Salary));
        }

        static IEnumerable<Employee> GetSortedBySalaryDescending(IEnumerable<Employee> employees)
        {
            return employees.OrderByDescending(e => e.Salary);
        }

        static IEnumerable<IGrouping<string, Employee>> GetGroupedByDepartment(IEnumerable<Employee> employees)
        {
            return employees.GroupBy(e => e.Department);
        }

        static IEnumerable<(string Name, string DepartmentName)> GetJoinedEmployeeDepartment(
            IEnumerable<Employee> employees,
            IEnumerable<Department> departments)
        {
            return employees.Join(departments,
                                  e => e.DepartmentId,
                                  d => d.DepartmentId,
                                  (e, d) => (e.Name, d.DepartmentName));
        }

        static IEnumerable<string> GetDistinctNames(IEnumerable<Employee> employees)
        {
            return employees.Select(e => e.Name).Distinct();
        }

        static IEnumerable<Employee> GetPaged(IEnumerable<Employee> employees, int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            return employees.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        // --- Output Helpers ---
        static void PrintEmployees(IEnumerable<Employee> list)
        {
            foreach (var e in list)
                Console.WriteLine($"{e.Name} - {e.Salary}");
            Console.WriteLine();
        }

        static void PrintNameSalary(IEnumerable<(string Name, decimal Salary)> list)
        {
            foreach (var item in list)
                Console.WriteLine($"{item.Name} - {item.Salary}");
            Console.WriteLine();
        }

        static void PrintGroupedByDepartment(IEnumerable<Employee> employees)
        {
            var grouped = GetGroupedByDepartment(employees);
            foreach (var grp in grouped)
            {
                Console.WriteLine($"{grp.Key} Department:");
                foreach (var e in grp)
                    Console.WriteLine($" - {e.Name}");
                Console.WriteLine();
            }
        }

        static void PrintJoinedEmployeeDepartment(IEnumerable<Employee> employees, IEnumerable<Department> departments)
        {
            var joined = GetJoinedEmployeeDepartment(employees, departments);
            foreach (var item in joined)
                Console.WriteLine($"{item.Name} - {item.DepartmentName}");
            Console.WriteLine();
        }

        static void PrintDistinctNames(IEnumerable<Employee> employees)
        {
            var names = GetDistinctNames(employees);
            Console.WriteLine(string.Join(", ", names));
            Console.WriteLine();
        }
    }
}

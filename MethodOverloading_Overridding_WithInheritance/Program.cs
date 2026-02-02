using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverloading_Overridding_WithInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("---- Static Members ----");
            Person.showCompany();
            Employee.ShowEmployeeCount();

            // Default constructor
            Employee e1 = new Employee();
            e1.ShowPersonInfo();
            e1.ShowEmpInfo();
            e1.calSalary();
            e1.calSalary(40000);
            e1.calSalary(40000, 5000);

            Console.WriteLine("\n-------------------------");

            // Parameterized constructor
            Developer d1 = new Developer("Chandu", 23, 101, "C# & Spring Boot");
            d1.ShowPersonInfo();
            d1.ShowDeveloperInfo();

            Console.WriteLine("\n---- Runtime Polymorphism ----");

            // Parent reference, child object (Polymorphism)
            Person p1 = d1;
            p1.Work();   // calls Developer Work() (Overriding)

            Console.WriteLine("\n---- Static Members After Creating Objects ----");
            Employee.ShowEmployeeCount();

            Console.WriteLine("\nProgram Completed Successfully!");
        }
    }
}

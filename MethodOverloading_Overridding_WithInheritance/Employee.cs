using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverloading_Overridding_WithInheritance
{
    internal class Employee:Person
    {
        //Static variable
        public static int EmployeeCount = 0;
        //Instance Variable
        public int EmpID;
        //Default Constructor
        public Employee():base()
        {
            Console.WriteLine("Employee Default Constructor Called");
            EmpID = 0;
            EmployeeCount++;
        }
        //Parametrized Constructor
        public Employee(string name,int age,int empId):base(name,age)
        {
            Console.WriteLine("Employee Parameterized Constructor Called");
            this.EmpID = empId;
            EmployeeCount++;
        }
        //MethodOverloading(Compile time polymorphism)
        public void calSalary()
        {
               Console.WriteLine("Emp Salary: 25000(Default Salary)");

        }
        public void calSalary(int basicSalary)
        {
            Console.WriteLine($"Salry={basicSalary}");

        }
        public void calSalary(int basicSalary,int bonus)
        {
            Console.WriteLine($"Salry={basicSalary+bonus}");

        }
        //Method Overridding

        public override void Work()
        {
            Console.WriteLine("Employee is Working On Tasks");
        }
        //Non-Static Method
        public void ShowEmpInfo()
        {
            Console.WriteLine($"EmpId:{EmpID},Name:{Name}");

        }
        //Static method
        public static void ShowEmployeeCount()
        {
            Console.WriteLine($"Total Employees Created: {EmployeeCount}");
        }
    }
}

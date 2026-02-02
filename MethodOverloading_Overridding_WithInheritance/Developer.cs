using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverloading_Overridding_WithInheritance
{
    internal class Developer: Employee
    {
        public string skill;
        public Developer() : base()
        {
            Console.WriteLine("Developer Default Constructor Called");
            skill = "Not Assigned";
        }
        public Developer(string name,int age,int empid,string skill) : base(name, age, empid)
        {
            Console.WriteLine("Developer Default Constructor Called");
            this.skill = skill;
        }
        // Overriding again
        public override void Work()
        {
            Console.WriteLine($"Developer is coding using {skill}...");
        }
        public void ShowDeveloperInfo()
        {
            Console.WriteLine($"Developer => EmpId: {EmpID}, Name: {Name}, Skill: {skill}");
        }
    }
}

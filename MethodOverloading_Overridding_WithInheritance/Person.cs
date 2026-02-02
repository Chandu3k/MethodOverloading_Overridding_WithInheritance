using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverloading_Overridding_WithInheritance
{
    internal class Person
    {
        public static string CompanyName = "Tech Solutions";
        private int age;
        public string Name;

        //Default Constructor
        public Person()
        {
            Console.WriteLine("Person Default Constructor Called");
            Name = "Unknown";
            age = 0;

        }
        //Parametrized Constructor
        public Person(string name,int age)
        {
            this.Name = name;
           this.age = age;
        }
        //Instance Method
        public void ShowPersonInfo()
        {
            Console.WriteLine($"NAme:{Name},Age{age}");

        }
        //Static Method
        public static void showCompany()
        {
            Console.WriteLine($"Company:{CompanyName}");

        }
        //Virtual Method to overridden
        public virtual void Work()
        {
            Console.WriteLine("Person is Working");

        }

    }
}

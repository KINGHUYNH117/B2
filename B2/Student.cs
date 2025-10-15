using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B2
{
    internal class Student
    {
        private int Id;
        private string Name;
        private int Age;


        public Student()
        {
        }
        public Student(int id, string name, int age)
        {
            Id1 = id;
            Name1 = name;
            Age1 = age;
        }

        public int Id1 { get => Id; set => Id = value; }
        public string Name1 { get => Name; set => Name = value; }
        public int Age1 { get => Age; set => Age = value; }

        public void Show()
        {
            Console.WriteLine("Id: {0} Name: {1} Age: {2}", Id1, Name1, Age1);
        }
    }
}

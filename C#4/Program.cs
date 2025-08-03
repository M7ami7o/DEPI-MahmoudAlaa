using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_4
{
    internal class Student
    {
        public string _College = "Faculty of Science";
        private int _id;
        private string _name;
        private string _gender;
        private string _email;
        private string _phone;
        private double _CGPA;

        public Student() { }

        public int Id { get { return _id; } set { _id = value; } }

        public string Name { get { return _name; } set { _name = value; } }

        public string Gender { get { return _gender; } set { _gender = value; } }


        public string Email { get { return _email; } set { _email = value; } }

        public string Phone { get { return _phone; } set { _phone = value; } }

        public string Address { get; set; }

        public Double CGPA { get { return _CGPA; } set { _CGPA = value; } }

        public void getInfo()
        {
            Console.WriteLine($"My Name is {_name}\n College name is {_College}\n Id is {_id} \n CGPA is {_CGPA} \n Gender is {_gender} \n Email is {_email} \n Phone is {_phone} \n Address is {Address}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // First Student object
            Student student1 = new Student();
            student1.Id = 1;
            student1.Name = "Mahmoud Alaa";
            student1.Gender = "Male";
            student1.Email = "MahmoudAlaa@gmail.com";
            student1.Phone = "01210500636";
            student1.Address = "Alex, Egypt";
            student1.CGPA = 3.6;

            student1.getInfo();
            Console.WriteLine("-----------------------------");
            // Second Student object
            Student student2 = new Student();
            student2.Id = 2;
            student2.Name = "Mohamed Mohamed";
            student2.Gender = "male";
            student2.Email = "Mohamed@gmail.com";
            student2.Phone = "01234567";
            student2.Address = "Cairo, Egypt";
            student2.CGPA = 3.5;

            student2.getInfo();
        }
    }
}

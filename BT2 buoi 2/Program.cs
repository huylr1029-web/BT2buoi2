using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT2_buoi_2
{
    class Student
    {
        public int Id;
        public string Name;
        public int Age;
        
        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
        public void Xuat()
        {
            Console.WriteLine($"Ma so hoc sinh la: {Id}");
            Console.WriteLine($"Ten hoc sinh la : {Name}");
            Console.WriteLine($"Tuoi hoc sinh la: {Age}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> danhsachhocsinh = new List<Student>();
            danhsachhocsinh.Add(new Student(1, "huy", 21));
            danhsachhocsinh.Add(new Student(2, "thuong", 18));
            danhsachhocsinh.Add(new Student(3, "tan", 30));
            danhsachhocsinh.Add(new Student(4, "anh", 15));
            danhsachhocsinh.Add(new Student(5, "hoang", 26));
            Console.WriteLine("Cau a");

            foreach (Student a in danhsachhocsinh)
            {
                a.Xuat();
                Console.WriteLine("\n");
            }
            Console.WriteLine("Cau b");
            foreach (Student a in danhsachhocsinh.Where(i => i.Age >= 15 && i.Age <= 18))
            {
                a.Xuat();
                Console.WriteLine("\n");
            }
            Console.WriteLine("Cau c");
            foreach (Student a in danhsachhocsinh.Where(i => i.Name.StartsWith("a")))
            {
                a.Xuat();
                Console.WriteLine("\n");
            }
            Console.WriteLine("Cau d");
            Console.WriteLine($"Tong so tuoi cua danh sach la:{danhsachhocsinh.Sum(i => i.Age)}"); 
            Console.WriteLine("\n");

            Console.WriteLine("Cau e");
            int maxAge = danhsachhocsinh.Max(i => i.Age);
            foreach (Student a in danhsachhocsinh.Where(i => i.Age == maxAge))
            {
                a.Xuat();
                Console.WriteLine("\n");
            }

            Console.WriteLine("Cau f");
            foreach (Student a in danhsachhocsinh.OrderBy(i => i.Age))
            {
                a.Xuat();
                Console.WriteLine("\n");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace B2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            List<Student> students = new List<Student>(){
                new Student { Id1 = 1, Name1 = "An", Age1 = 16 },
                new Student { Id1 = 2, Name1 = "Bình", Age1 = 14 },
                new Student { Id1 = 3, Name1 = "Anh", Age1 = 17 },
                new Student { Id1 = 4, Name1 = "Cường", Age1 = 18 },
                new Student { Id1 = 5, Name1 = "Duy", Age1 = 19 },
            };

            // a. In ra danh sách toàn bộ học sinh
            Console.WriteLine("=== a. Danh sách toàn bộ học sinh ===");
            foreach (var s in students) s.Show();

            // b. Học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\n=== b. Học sinh có tuổi từ 15 đến 18 ===");
            var queryB = from s in students
                         where s.Age1 >= 15 && s.Age1 <= 18
                         select s;
            foreach (var s in queryB) s.Show();

            // c. Học sinh có tên bắt đầu bằng chữ 'A'
            Console.WriteLine("\n=== c. Học sinh có tên bắt đầu bằng chữ 'A' ===");
            var queryC = from s in students
                         where s.Name1.StartsWith("A", StringComparison.OrdinalIgnoreCase)
                         select s;
            foreach (var s in queryC) s.Show();

            // d. Tổng tuổi của tất cả học sinh
            Console.WriteLine("\n=== d. Tổng tuổi của tất cả học sinh ===");
            var totalAge = students.Sum(s => s.Age1);
            Console.WriteLine($"Tổng tuổi: {totalAge}");

            // e. Học sinh có tuổi lớn nhất
            Console.WriteLine("\n=== e. Học sinh có tuổi lớn nhất ===");
            int maxAge = students.Max(s => s.Age1);
            var queryE = from s in students
                         where s.Age1 == maxAge
                         select s;
            foreach (var s in queryE) s.Show();

            // f. Sắp xếp danh sách tăng dần theo tuổi
            Console.WriteLine("\n=== f. Danh sách sắp xếp tăng dần theo tuổi ===");
            var queryF = from s in students
                         orderby s.Age1 ascending
                         select s;
            foreach (var s in queryF) s.Show();

            Console.WriteLine("\n--- Kết thúc chương trình ---");
        }
    }
}

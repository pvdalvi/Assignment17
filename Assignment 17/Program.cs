using System;
using System.Linq;
using Assignment_17.Data;
using Assignment_17.Models;

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();

        // ✅ Insert sample Student
        var student = new Student { Name = "Prajakta", Email = "prajakta@example.com" };
        context.Students.Add(student);

        // ✅ Insert sample Employee
        var employee = new Employee { FullName = "Ava Thompson", Department = "Design" };
        context.Employees.Add(employee);

        // ✅ Insert sample User (Trainer's credentials)
        var user = new User { Username = "postgres", Password = "Vyshu@1999" };
        context.Users.Add(user);

        context.SaveChanges();
        Console.WriteLine("✅ Sample data inserted successfully.\n");

        // 🔍 Display all Students
        Console.WriteLine("📚 Students:");
        foreach (var s in context.Students.ToList())
        {
            Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Email: {s.Email}");
        }

        // 🔍 Display all Employees
        Console.WriteLine("\n👩‍💼 Employees:");
        foreach (var e in context.Employees.ToList())
        {
            Console.WriteLine($"ID: {e.Id}, Name: {e.FullName}, Dept: {e.Department}");
        }

        // 🔍 Display all Users
        Console.WriteLine("\n🔐 Users:");
        foreach (var u in context.Users.ToList())
        {
            Console.WriteLine($"ID: {u.Id}, Username: {u.Username}, Password: {u.Password}");
        }
    }
}
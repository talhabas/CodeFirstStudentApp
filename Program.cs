using System;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new StudentContext())
        {
            context.Database.EnsureCreated();

            var student = new Student
            {
                Name = "Talha",
                Age = 22
            };

            context.Students.Add(student);
            context.SaveChanges();

            Console.WriteLine("Student added!");
        }
    }
}
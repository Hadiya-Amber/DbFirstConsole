using DbFirstConsole.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        using var context = new KaniniTrainingDbContext();

        while (true)
        {
            Console.WriteLine("\n=== Kanini Employee Training Console ===");
            Console.WriteLine("1. Add New Employee");
            Console.WriteLine("2. Assign Training (SessionId + Score)");
            Console.WriteLine("3. View All Employee Trainings");
            Console.WriteLine("4. View Employees and Avg Score");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddEmployee(context);
                    break;
                case "2":
                    AssignTraining(context);
                    break;
                case "3":
                    ViewAllTrainings(context);
                    break;
                case "4":
                    ViewEmployeeScores(context);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("❌ Invalid option. Try again.");
                    break;
            }
        }
    }

    static void AddEmployee(KaniniTrainingDbContext context)
    {
        Console.Write("Enter employee name: ");
        string name = Console.ReadLine();

        Console.Write("Enter department: ");
        string dept = Console.ReadLine();

        var emp = new Employee
        {
            Name = name,
            Department = dept
        };

        context.Employees.Add(emp);
        context.SaveChanges();

        Console.WriteLine("✅ Employee added successfully.");
    }

    static void AssignTraining(KaniniTrainingDbContext context)
    {
        Console.Write("Enter Employee ID: ");
        if (!int.TryParse(Console.ReadLine(), out int empId))
        {
            Console.WriteLine("❌ Invalid Employee ID.");
            return;
        }

        var emp = context.Employees.Find(empId);
        if (emp == null)
        {
            Console.WriteLine("❌ Employee not found.");
            return;
        }

        Console.Write("Enter Session ID: ");
        int sessionId = int.Parse(Console.ReadLine());

        Console.Write("Enter Score (0-100): ");
        int score = int.Parse(Console.ReadLine());

        var training = new EmployeeTraining
        {
            EmployeeId = empId,
            SessionId = sessionId,
            Score = score
        };

        context.EmployeeTrainings.Add(training);
        context.SaveChanges();

        Console.WriteLine("✅ Training assigned.");
    }

    static void ViewAllTrainings(KaniniTrainingDbContext context)
    {
        var trainings = context.EmployeeTrainings
            .Include(t => t.Employee)
            .ToList();

        Console.WriteLine("\n--- All Training Records ---");
        foreach (var t in trainings)
        {
            Console.WriteLine($"Emp: {t.Employee?.Name} | Dept: {t.Employee?.Department} | Session: {t.SessionId} | Score: {t.Score}");
        }
    }

    static void ViewEmployeeScores(KaniniTrainingDbContext context)
    {
        var scoreData = context.Employees
            .Include(e => e.EmployeeTrainings)
            .ToList();

        Console.WriteLine("\n--- Employee Avg Scores ---");
        foreach (var emp in scoreData)
        {
            var scores = emp.EmployeeTrainings.Select(t => t.Score ?? 0);
            double avg = scores.Any() ? scores.Average() : 0;

            Console.WriteLine($"{emp.Name} ({emp.Department}) → Trainings: {scores.Count()}, Avg Score: {avg:F2}");
        }
    }
}

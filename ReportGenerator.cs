using System;
using System.Collections.Generic;

// Abstract Class: Base class for different report formats
// Why abstract class? Because we want to define common report behavior
// while forcing subclasses to implement their own report generation logic.
abstract class ReportGenerator
{
    protected readonly IEnumerable<Student> Students;

    protected ReportGenerator(IEnumerable<Student> students)
    {
        Students = students;
    }

    // Template method pattern - defines the algorithm skeleton
    public void GenerateReport()
    {
        GenerateHeader();
        GenerateBody();
        GenerateFooter();
    }

    protected abstract void GenerateHeader();
    protected abstract void GenerateBody();
    protected abstract void GenerateFooter();

    // Common helper method for all report types
    protected string GetReportDate() => DateTime.Now.ToString("yyyy-MM-dd");
}

// Concrete implementation for console reports
class ConsoleReportGenerator : ReportGenerator
{
    public ConsoleReportGenerator(IEnumerable<Student> students) : base(students) { }

    protected override void GenerateHeader()
    {
        Console.WriteLine("=== STUDENT REPORT ===");
        Console.WriteLine($"Date: {GetReportDate()}");
        Console.WriteLine(new string('-', 30));
    }

    protected override void GenerateBody()
    {
        foreach (var student in Students)
        {
            Console.WriteLine($"{student.Name} - Grade: {student.Grade} - Percentage: {student.Percentage:F2}%");
        }
    }

    protected override void GenerateFooter()
    {
        Console.WriteLine(new string('-', 30));
        Console.WriteLine($"Total Students: {Students.Count()}");
        Console.WriteLine($"Class Average: {GradeCalculator.CalculateClassAverage(Students):F2}%");
    }
}
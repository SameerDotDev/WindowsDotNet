using System;

// Static Class: Contains utility methods for grade calculations
// Why static class? Because it contains helper methods that don't need instance state
// and should be available without creating an object instance.
public static class GradeCalculator
{
    // Calculate grade average for a list of students
    public static double CalculateClassAverage(IEnumerable<Student> students)
    {
        if (!students.Any()) return 0;
        return students.Average(s => s.Percentage);
    }

    // Get grade distribution (how many As, Bs, etc.)
    public static Dictionary<string, int> GetGradeDistribution(IEnumerable<Student> students)
    {
        var distribution = new Dictionary<string, int>
        {
            ["A"] = 0,
            ["B"] = 0,
            ["C"] = 0,
            ["D"] = 0,
            ["F"] = 0
        };

        foreach (var student in students)
        {
            distribution[student.GetLetterGrade()]++;
        }

        return distribution;
    }
}
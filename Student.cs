using System;

// Regular Class: Represents a concrete student entity with properties and behavior
// Why regular class? Because we need to create multiple instances of Student objects
// with their own state (name, grades, marks, etc.)
public partial class Student
{
    // --------------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------------

    // Holds the student's full name
    public string Name { get; set; }

    // Holds the grade level (whole number / int data type), e.g. 1–10
    public int Grade { get; set; }

    // Subject marks
    public int EnglishMarks { get; set; }
    public int MathMarks { get; set; }
    public int ScienceMarks { get; set; }
    public int SocialMarks { get; set; }
    public int LanguageMarks { get; set; }

    public int TotalMarks = 500;

    // --------------------------------------------------------
    // READ-ONLY / COMPUTED PROPERTY  (Expression-bodied)
    // --------------------------------------------------------
    // FIXED: Enclosed subject scores in parentheses so they are summed completely before dividing.
    public double Percentage =>
        TotalMarks > 0 ? Math.Round(((double)(EnglishMarks + MathMarks + SocialMarks + ScienceMarks + LanguageMarks) / TotalMarks) * 100, 2) : 0;

    // --------------------------------------------------------
    // CONSTRUCTOR
    // --------------------------------------------------------
    public Student(string name, int grade, int englishmarks, int mathmarks, int sciencemarks, int languagemarks, int socialsciencemarks)
    {
        Name = name;
        Grade = grade;
        EnglishMarks = englishmarks;
        ScienceMarks = sciencemarks;
        MathMarks = mathmarks;
        SocialMarks = socialsciencemarks;
        LanguageMarks = languagemarks;
    }
}
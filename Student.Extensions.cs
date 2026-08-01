using System;

// Partial Class: Extension of Student class for additional functionality
// Why partial class? To split a large class across multiple files while keeping
// it logically as one class. Makes code organization cleaner.
public partial class Student
{
    // Method to get letter grade based on percentage
    public string GetLetterGrade()
    {
        return Percentage switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };
    }

    // Method to check if student passed all subjects
    public bool HasPassedAllSubjects()
    {
        return EnglishMarks >= 50 && 
               MathMarks >= 50 && 
               ScienceMarks >= 50 && 
               SocialMarks >= 50 && 
               LanguageMarks >= 50;
    }
}
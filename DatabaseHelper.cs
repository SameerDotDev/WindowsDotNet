using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Collections.Generic;

// Sealed Class: Database access helper that shouldn't be inherited from
// Why sealed class? Because this is a complete implementation that shouldn't
// be extended or modified through inheritance (composition over inheritance).
public sealed class DatabaseHelper
{
    // --------------------------------------------------------
    // CONNECTION STRING
    // --------------------------------------------------------
    private readonly string connectionString =
        @"Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // ============================================================
    // METHOD: SaveStudent
    // ============================================================
    public bool SaveStudent(Student student)
    {
        // SQL INSERT QUERY
        string query =
            "INSERT INTO Students (Name, Grade, englishmarks, sciencemarks, languagemark, socialsciencemark, mathmarks, TotalMarks, Percentage) " +
            "VALUES (@Name, @Grade, @englishmarks, @sciencemarks, @languagemark, @socialsciencemark, @mathmarks, @Total, @Perc)";

        try
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand(query, conn);

            // Bind values to placeholders safely
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = student.Name ?? string.Empty;
            cmd.Parameters.Add("@Grade", SqlDbType.Int).Value = student.Grade;
            cmd.Parameters.Add("@englishmarks", SqlDbType.Int).Value = student.EnglishMarks;
            cmd.Parameters.Add("@sciencemarks", SqlDbType.Int).Value = student.ScienceMarks;
            cmd.Parameters.Add("@languagemark", SqlDbType.Int).Value = student.LanguageMarks;

            // FIXED: Standardized placeholder to match @socialsciencemark in query string
            cmd.Parameters.Add("@socialsciencemark", SqlDbType.Int).Value = student.SocialMarks;
            cmd.Parameters.Add("@mathmarks", SqlDbType.Int).Value = student.MathMarks;

            cmd.Parameters.Add("@Total", SqlDbType.Int).Value = student.TotalMarks;
            cmd.Parameters.Add("@Perc", SqlDbType.Float).Value = student.Percentage;

            conn.Open();
            cmd.ExecuteNonQuery();

            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving student to database: {ex.Message}");
            return false;
        }
    }

    // ============================================================
    // METHOD: GetAvailableGrades
    // ============================================================
}
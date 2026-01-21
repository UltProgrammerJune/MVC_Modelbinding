namespace MVC_Modelbinding.Models;

/// <summary>
/// Represents an individual student.
/// </summary>
public class Student
{
    /// <summary>
    /// A unique identifier for students.
    /// </summary>
    public int StudentId { get; set; }
    public int GradeYear { get; set; }
    public int Age { get; set; }
    /// <summary>
    /// The name of a student.
    /// </summary>
    public required string Name { get; set; }
}

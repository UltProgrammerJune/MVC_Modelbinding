using System.ComponentModel.DataAnnotations;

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
    [Range(1, 13)] /// Grade year from Kindergarten (1) to 12th Grade (13)
    public int GradeYear { get; set; }
    public int Age { get; set; }
    /// <summary>
    /// The name of a student.
    /// </summary>
    [StringLength(25)]
    [Required(ErrorMessage ="Please insert valid student name.")]
    public required string Name { get; set; }
}

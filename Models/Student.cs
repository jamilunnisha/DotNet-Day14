using System.ComponentModel.DataAnnotations;
public class Student
{
    [Required]
    public string? Name { get; set; }
    [Range(1, 100)]
    public int Age { get; set; }
}
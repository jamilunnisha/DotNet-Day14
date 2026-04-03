using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    static List<Student> students = new List<Student>();
    [HttpGet]
    public IActionResult GetStudents()
    {
        return Ok(students);
    }
    [HttpPost]
    public IActionResult AddStudent(Student student)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        students.Add(student);
        return Ok(student);
    }
    [HttpDelete("{name}")]
    public IActionResult DeleteStudent(string name)
    {
        var student = students.FirstOrDefault(s => s.Name == name);
        if (student == null)
            return NotFound("Student not found");
        students.Remove(student);
        return Ok("Deleted successfully");
    }
}
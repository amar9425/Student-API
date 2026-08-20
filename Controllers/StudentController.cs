using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using System.Collections.Immutable;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public StudentController(StudentDbContext context)
        {
            _context = context;
        }

        // GET: api/student
        [HttpGet]
        public IActionResult GetStudent()
        {
            var student = _context.Student.ToList();
            return Ok(student);
        }

        // GET: api/student/{id}
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            var student = _context.Student.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        //POST: api/student/
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            _context.Student.Add(student);
            _context.SaveChanges();
            return Ok(student);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            var existingStudent = _context.Student.Find(id);

            if (existingStudent == null)
                return NotFound();

            existingStudent.Id = student.Id;
            existingStudent.Name = student.Name;
            existingStudent.DateOfBirth = student.DateOfBirth;

            _context.SaveChanges();

            return Ok(existingStudent);
        }

        [HttpPatch("{id}")]
        public IActionResult UpdateStudentAge(int id, string name, DateOnly dateofbirth)
        {
            var student = _context.Student.Find(id);

            if (student == null)
                return NotFound();

            student.Id = id;

            _context.SaveChanges();

            return Ok(student);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _context.Student.Find(id);

            if (student == null)
                return NotFound();

            _context.Student.Remove(student);
            _context.SaveChanges();

            return Ok("Student Deleted Successfully");
        }
    }
}
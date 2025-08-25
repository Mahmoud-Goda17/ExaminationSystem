using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Services.Abstraction;
using Shared.StudentDtos;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController(IStudentService studentService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllStudent()
        {
            var result = await studentService.GetAllStudentAsync();
            if (result is null) return BadRequest();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result= await studentService.GetStudentByIdAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpGet("{id}/courses")]
        public async Task<IActionResult> GetStudentWithCourses(int id)
        {
            var student = await studentService.GetStudentWithCourseAsync(id);
            if (student is null) return NotFound();
            return Ok(student);
        }
        [HttpGet("{id}/exams")]
        public async Task<IActionResult> GetStudentWithExams(int id)
        {
            var student = await studentService.GetStudentWithExamAsync(id);
            if (student is null) return NotFound();
            return Ok(student);
        }
        [HttpPost]
        public async Task<IActionResult> AddStudent([FromBody] AddUpdateDeleteStudentDto dto)
        {
            var result = await studentService.AddStudentAsync(dto);
            if (result <= 0) return BadRequest("Failed to add student");
            return Ok("Student created successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] AddUpdateDeleteStudentDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var result = await studentService.UpdateStudent(dto);
            if (result <= 0) return NotFound("Student not found");

            return Ok("Student updated successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id, [FromBody] AddUpdateDeleteStudentDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var result = await studentService.DeleteStudent(dto);
            if (result <= 0) return NotFound("Student not found");

            return Ok("Student deleted successfully");
        }
    }
}

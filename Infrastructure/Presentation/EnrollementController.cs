using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]

    public class EnrollementController(IEnrollementService service) : ControllerBase
    {
        [HttpPost("Enroll-Student-To-Course")]
        public async Task<IActionResult> EnrollStudent(int StudentId, int CourseId)
        {
            var result= await service.EnrollmentStudentToCourseAsync(StudentId, CourseId);
            if (!result)
                return BadRequest("Enrollment failed: student not found or course not found or already enrolled.");
            return Ok("Enrolled successfully");
        }
        [HttpGet("Student/{StudentId}")]
        public async Task<IActionResult> GetStudentEnrollment(int StudentId)
        {
            var courses=await service.GetStudentEnrollementAsync(StudentId);
            if (!courses.Any()) return NotFound();
            return Ok(courses);

        }
        [HttpDelete("Delete-Student-From-Course")]
        public async Task<IActionResult> UnEnrollement(int StudentId, int CourseId)
        {
            var result = await service.UnEnrollmentStudentFromCourseAsync(StudentId, CourseId);
            if (!result)
                return BadRequest("UnEnrollment failed: student not found or not Enrolled in this course ");
            return Ok("UnEnrolled successfully");

        }

    }
}

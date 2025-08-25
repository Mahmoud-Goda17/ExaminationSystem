using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared.CourseDto;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]

    public class CourseController(ICourseService courseService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result= await courseService.GetAllCourseAsync();
            if (result is null) return BadRequest();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result=await courseService.GetByIdAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpGet("{id}/Instructor")]
        public async Task<IActionResult> GetWitInstructor(int id)
        {
            var result= await courseService.GetcourseWithInstructorAsync(id);
            if (result is null) return NotFound();
            return Ok(result);

        }
        [HttpGet("{id}/Students")]
        public async Task<IActionResult> GetWitStudents(int id)
        {
            var result = await courseService.GetCourseWithStudentAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddCourse( [FromBody] AddUpdateDeleteCourseDto dto)
        {
            var result= await courseService.AddCourseAsync(dto);
            if(result<=0) return BadRequest("Failed to add course");
            return Ok("course created successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id,[FromBody] AddUpdateDeleteCourseDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await courseService.UpdateCourse(dto);
            if (result <= 0) return NotFound("Course not found");

            return Ok("course updated successfully");

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id, [FromBody] AddUpdateDeleteCourseDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result=await courseService.DeleteCourse(dto);
            if (result <= 0) return NotFound("course not found");

            return Ok("course Deleted successfully");

        }


    }
}

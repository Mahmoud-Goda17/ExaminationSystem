using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared.InstructorDtos;
using Shared.StudentDtos;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorController(IInstructorService service):ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllInstructor()
        {
            var result= await service.GetAllInstructorAsync();
            if (result is null) return BadRequest();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result= await service.GetInstructorByIdAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpGet("{id}/courses")]
        public async Task<IActionResult> GetWithCourses(int id)
        {
            var result=await service.GetInstructorWithCourseAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddInstructor([FromBody] AddUpdateDeleteInstructorDto dto)
        {
            var result= await service.AddInstructorAsync(dto);
            if (result <= 0) return BadRequest("Failed to add Instructor");
            return Ok("Instructor created successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInstructor (int id, [FromBody] AddUpdateDeleteInstructorDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var result = await service.UpdateInstructorAsync(dto);
            if (result <= 0) return NotFound("Instructor not found");

            return Ok("Instructor updated successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInstructor(int id, [FromBody] AddUpdateDeleteInstructorDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var result = await service.DeleteInstructorAsync(dto);
            if (result <= 0) return NotFound("Instructor not found");

            return Ok("Instructor deleted successfully");
        }

    }
}

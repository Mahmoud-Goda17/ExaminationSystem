using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared.ChoicesDto;
using Shared.StudentAnserDto;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]


    public class StudentAnswerController(IStudentAnswerService service) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await service.GetStudentAnsweByIdAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddAnswer([FromBody] AddUpdateDeleteStudentAnswerDto dto)
        {
            var result = await service.AddStudentAnsweAsync(dto);
            if (result <= 0) return BadRequest("Failed to add Answer");
            return Ok("Answe Added successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnswer(int id, [FromBody] AddUpdateDeleteStudentAnswerDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.UpdateStudentAnswe(dto);
            if (result <= 0) return NotFound("Answer not found");

            return Ok("Answer updated successfully");

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnswer(int id, [FromBody] AddUpdateDeleteStudentAnswerDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.DeleteStudentAnswe(dto);
            if (result <= 0) return NotFound("Answer not found");

            return Ok("Answer Deleted successfully");

        }



    }
}

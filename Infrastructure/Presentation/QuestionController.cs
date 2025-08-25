using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared.CourseDto;
using Shared.QuestionDtos;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]


    public class QuestionController(IQuestionService service) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await service.GetQuestion(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpGet("{id}/Choices")]
        public async Task<IActionResult> GetWithChoices(int id)
        {
            var result = await service.GetQuestionWithChoicesAsync(id);
            if (result is null) return NotFound();
            return Ok(result);

        }
        [HttpPost]
        public async Task<IActionResult> AddQuestion([FromBody]AddUpdateDeleteQuestionDto dto)
        {
            var result = await service.AddQuestionAsync(dto);
            if (result <= 0) return BadRequest("Failed to add Question");
            return Ok("Question created successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] AddUpdateDeleteQuestionDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.UpdateQuestion(dto);
            if (result <= 0) return NotFound("Question not found");

            return Ok("Question updated successfully");

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id, [FromBody] AddUpdateDeleteQuestionDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.DeleteQuestion(dto);
            if (result <= 0) return NotFound("Question not found");

            return Ok("Question Deleted successfully");

        }



    }
}

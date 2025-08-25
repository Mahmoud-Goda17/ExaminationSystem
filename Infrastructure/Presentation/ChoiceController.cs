using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared.ChoicesDto;
using Shared.QuestionDtos;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]

    public class ChoiceController(IChoiceService service) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await service.GetChoiceAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpGet("{id}/Questions")]
        public async Task<IActionResult> GetWithQuestion(int id)
        {
            var result = await service.GetChoiceWithQuestionAsync(id);
            if (result is null) return NotFound();
            return Ok(result);

        }
        [HttpPost]
        public async Task<IActionResult> AddChoice([FromBody] AddUpdateDeletChoiceDtocs dto)
        {
            var result = await service.AddChoiceAsync(dto);
            if (result <= 0) return BadRequest("Failed to add Choice");
            return Ok("Choice created successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateChoice(int id, [FromBody] AddUpdateDeletChoiceDtocs dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.UpdateChoice(dto);
            if (result <= 0) return NotFound("Choice not found");

            return Ok("Choice updated successfully");

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChoice(int id, [FromBody] AddUpdateDeletChoiceDtocs dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.DeleteChoice(dto);
            if (result <= 0) return NotFound("Choice not found");

            return Ok("Choice Deleted successfully");

        }

    }
}

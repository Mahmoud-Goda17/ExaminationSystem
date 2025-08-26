using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared.CourseDto;
using Shared.ExamDto;
using Shared.QuestionDtos;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]


    public class ExamController(IExamService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await service.GetAllExamsAsync();
            if (result is null) return BadRequest();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await service.GetExamByIdAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        [HttpGet("{id}/Course")]
        public async Task<IActionResult> GetWitCourse(int id)
        {
            var result = await service.GetExamWithCourseAsync(id);
            if (result is null) return NotFound();
            return Ok(result);

        }
        [HttpGet("{id}/Students")]
        public async Task<IActionResult> GetWitStudents(int id)
        {
            var result = await service.GetExamWithStudentsAsync(id);
            if (result is null) return NotFound();
            return Ok(result);

        }
        [HttpGet("{id}/Questions")]
        public async Task<IActionResult> GetWitQuestions(int id)
        {
            var result = await service.GetExamWithQuestionsAsync(id);
            if (result is null) return NotFound();
            return Ok(result);

        }
        [HttpPost]
        public async Task<IActionResult> AddExam([FromBody] AddUpdateDeleteExamDto dto)
        {
            var result = await service.AddExamAsync(dto);
            if (result <= 0) return BadRequest("Failed to add Exam");
            return Ok("Exam created successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExam(int id, [FromBody] AddUpdateDeleteExamDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.UpdateExam(dto);
            if (result <= 0) return NotFound("Exam not found");

            return Ok("Exam updated successfully");

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id, [FromBody] AddUpdateDeleteExamDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var result = await service.DeleteExam(dto);
            if (result <= 0) return NotFound("Exam not found");

            return Ok("Exam Deleted successfully");

        }


        [HttpPost("{examId}/Add-questions-to-exam-manualy")]
        public async Task<IActionResult> AddQuestionsToExamManually(int examId, [FromBody] List<AddUpdateDeleteQuestionDto> dtos)
        {
            var result = await service.AddQuestionsToExamManualyAsync(examId, dtos);
            if (!result) return NotFound("Exam not found");

            return Ok("Questions added successfully");
        }
        [HttpPost("{examId}/Replace-questions-of-exam")]
        public async Task<IActionResult> ReplaceQuestionsofExam(int examId, [FromBody] List<AddUpdateDeleteQuestionDto> dtos)
        {
            var result = await service.ReplaceQuestionsExamAsync(examId, dtos);
            if (!result) return NotFound("Exam not found");

            return Ok(new
            {
                Message = "Questions replaced successfully",
                TotalQuestions = dtos.Count
            });

        }
        [HttpPost("start-exam")]
        public async Task<IActionResult> StartExam(int examId,int studentid)
        {
            var StartExam= await service.StartExamAsync(examId, studentid);
            if (!StartExam) return BadRequest("Exam not found,Student Started Exam");
            return Ok("Student Start Exam");
        }
        [HttpGet("Get-Last-Result-student/{studentId}")]
        public async Task<IActionResult> GetLastResult(int studentId)
        {
            var result = await service.GetLastResultAsync(studentId);
            if (result == null) return NotFound("No exam results found for this student");

            return Ok(result);
        }
        [HttpGet("Get-Specific-Result-student/{studentId}/exam/{examId}")]
        public async Task<IActionResult> GetSpecificResult(int studentId, int examId)
        {
            var result = await service.GetSpecificResultAsync(studentId, examId);

            if (result == null)
                return NotFound("No result found for this student in this exam");

            return Ok(new
            {
                StudentId = result.StudentId,
                ExamId = result.ExamId,
                Score = result.Score,
                SubmittedAt = result.SubmitedAt
            });
        }
        [HttpPost("{examId}/submit")]
        public async Task<IActionResult> SubmitExam(int examId, int studentId)
        {
            var result = await service.SubmitExamAsync(examId, studentId);
            if (!result) return BadRequest("Failed to submit exam. Please ensure the exam and student IDs are correct");
            return Ok("Exam submitted successfully");
        }
        [HttpPost("{examId}/generate-questions-automatically")]
        public async Task<IActionResult> GenerateQuestionsToExamAutomatically(int examId)
        {
            var result = await service.GenerateQuestionsToExamAutomatically(examId);
            if (!result) return NotFound("Exam not found or failed to generate questions");
            return Ok("Questions generated and added to the exam successfully");
        }                                                           
    }
}

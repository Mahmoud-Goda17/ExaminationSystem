using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.QuestionDtos;

namespace Services.Abstraction
{
    public interface IQuestionService
    {
        Task<QuestionDto?> GetQuestion(int id);
        Task<QuestionWithChoices?> GetQuestionWithChoicesAsync(int id);
        Task<int> AddQuestionAsync(AddUpdateDeleteQuestionDto dto);
        Task<int> UpdateQuestion(AddUpdateDeleteQuestionDto dto);
        Task<int> DeleteQuestion(AddUpdateDeleteQuestionDto dto);

    }
}

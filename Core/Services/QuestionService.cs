using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Services.Abstraction;
using Shared;
using Shared.QuestionDtos;

namespace Services
{
    public class QuestionService(IQuestionRepository repository) : IQuestionService
    {
        public async Task<QuestionDto?> GetQuestion(int id)
        {
            var Question = await repository.GetAsync(id);
            if (Question is null)  return null;
            var result = new QuestionDto()
            {
                Level = Question.Level,
                Score = Question.Score,
                Text = Question.Text,
            };
            return result;
        }

        public async Task<QuestionWithChoices?> GetQuestionWithChoicesAsync(int id)
        {
            var Question= await repository.GetQuestionWithChoiceAsync(id);
            if (Question is null) return null;
            var result = new QuestionWithChoices()
            {
                Level = Question.Level,
                Score = Question.Score,
                Text = Question.Text,
                choicesForQuestions = Question.Choices.Select(C => new ChoicesForQuestions
                {
                    IsCorrect = C.IsCorrect,
                    Text = C.Text,
                }).ToList()
            };
            return result;
        }

        public async Task<int> AddQuestionAsync(AddUpdateDeleteQuestionDto dto)
        {
            var Question= dto.ToQuestion();
            await repository.AddAsync(Question);    
            return await repository.SaveChangesAsync();
        }

        public async Task<int> UpdateQuestion(AddUpdateDeleteQuestionDto dto)
        {
            var Question = dto.ToQuestion();
            repository.Update(Question);
            return await repository.SaveChangesAsync();
        }
        public async Task<int> DeleteQuestion(AddUpdateDeleteQuestionDto dto)
        {
            var Question = dto.ToQuestion();
            repository.Delete(Question);
            return await repository.SaveChangesAsync();
        }

    }
}

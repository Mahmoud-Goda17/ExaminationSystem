using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Services.Abstraction;
using Shared;
using Shared.ChoicesDto;

namespace Services
{
    public class ChoiceService(IChoiceRepository repository) : IChoiceService
    {
        public async Task<ChoiceDto?> GetChoiceAsync(int id)
        {
            var Choice = await repository.GetAsync(id);
            if (Choice is null) return null;
            var result = new ChoiceDto()
            {
                IsCorrect = Choice.IsCorrect,
                Text = Choice.Text,
            };
            return result;
        }
        public async Task<ChoiceWithQuestion?> GetChoiceWithQuestionAsync(int id)
        {
            var Choice= await repository.GetChoicesWithQuestionAsync(id);
            if (Choice is null) return null;
            var result = new ChoiceWithQuestion()
            {
                IsCorrect = Choice.IsCorrect,
                Text = Choice.Text,
                questionForChoice = new QuestionForChoice
                {
                    Level = Choice.Question.Level,
                    Text = Choice.Question.Text,
                    Score = Choice.Question.Score,
                }
            };
            return result;
        }

        public async Task<int> AddChoiceAsync(AddUpdateDeletChoiceDtocs dto)
        {
            var Choice= dto.ToChoice();
            await repository.AddAsync(Choice);
            return await repository.SaveChangesAsync();
        }
        public async Task<int> UpdateChoice(AddUpdateDeletChoiceDtocs dto)
        {
            var Choice = dto.ToChoice();
            repository.Update(Choice);
            return await repository.SaveChangesAsync();
        }

        public async Task<int> DeleteChoice(AddUpdateDeletChoiceDtocs dto)
        {
            var Choice = dto.ToChoice();
            repository.Delete(Choice);
            return await repository.SaveChangesAsync();
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.ChoicesDto;
using Shared.ExamDto;

namespace Services.Abstraction
{
    public interface IChoiceService
    {
        Task<ChoiceDto?> GetChoiceAsync(int id);
        Task<ChoiceWithQuestion?> GetChoiceWithQuestionAsync(int id);
        Task<int> AddChoiceAsync(AddUpdateDeletChoiceDtocs dto);
        Task<int> UpdateChoice(AddUpdateDeletChoiceDtocs dto);
        Task<int> DeleteChoice(AddUpdateDeletChoiceDtocs dto);

    }
}

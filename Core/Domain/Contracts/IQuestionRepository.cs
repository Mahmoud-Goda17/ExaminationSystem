using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Contracts
{
    public interface IQuestionRepository:IGenericRepository<Questions>
    {
        Task<Questions?> GetQuestionWithChoiceAsync(int id);
    }
}

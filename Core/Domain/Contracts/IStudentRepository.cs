using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Contracts
{
    public interface IStudentRepository:IGenericRepository<Students>
    {
        Task<Students?> GetStudentWihCourseAsync (int id);
        Task<Students?> GetStudentWihExamAsync(int id);

    }
}

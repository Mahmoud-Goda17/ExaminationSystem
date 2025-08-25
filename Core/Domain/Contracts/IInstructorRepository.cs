using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Contracts
{
    public interface IInstructorRepository:IGenericRepository<Instructor>
    {
        Task<Instructor?> InstructorWithCoursesAsync(int id);
    }
}

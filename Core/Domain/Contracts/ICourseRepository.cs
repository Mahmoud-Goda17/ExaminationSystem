using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Contracts
{
    public interface ICourseRepository:IGenericRepository<Courses>
    {
        Task<Courses?> CourseWithInstructorAsync(int id);
        Task<Courses?> CourseWithStudentAsync(int id);
        
                
    }
}

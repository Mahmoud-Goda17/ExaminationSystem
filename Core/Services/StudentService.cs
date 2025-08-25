using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using Services.Abstraction;
using Shared;
using Shared.StudentDtos;

namespace Services
{
    public class StudentService(IStudentRepository studentRepository) : IStudentService
    {
        public async Task<IEnumerable<StudentDto?>> GetAllStudentAsync()
        {
            var Students= await studentRepository.GetAllAsync();
            var result = Students.Select(S=>new StudentDto
            {
              FullName = S.FullName,
            }).ToList();
            return result;
        }
        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            var student=await studentRepository.GetAsync(id);
            if (student is null) return null;
            var result = new StudentDto()
            {
                FullName = student.FullName,
            };
            return result;
        }

        public async Task<StudentWithCourseDto?> GetStudentWithCourseAsync(int id)
        {
            var student= await studentRepository.GetStudentWihCourseAsync(id);
            if (student is null) return null;
            var result = new StudentWithCourseDto()
            {
                FullName = student.FullName,
                courseForStudentDtos = student.StudentCourses.Select(SC => new CourseForStudentDto
                {
                  Name=SC.Course.Name
                }).ToList()
            };
            return result;
        }
        public async Task<StudentWithExamDto?> GetStudentWithExamAsync(int id)
        {
            var student=await studentRepository.GetStudentWihExamAsync(id);
            if (student is null) return null;
            var result = new StudentWithExamDto()
            {
                FullName = student.FullName,
                examForStudentDtos = student.StudentExams.Select(SE => new ExamForStudentDto
                {
                  Title=SE.Exam.Title,
                  TotalQuestion=SE.Exam.TotalQuestion
                }).ToList()
            };
            return result;
        }

        public async Task<int> AddStudentAsync(AddUpdateDeleteStudentDto addUpdateDeleteStudentDto)
        {
            var student = addUpdateDeleteStudentDto.TOStudent();
            await studentRepository.AddAsync(student);
            return await studentRepository.SaveChangesAsync();
        }
        public async Task<int> UpdateStudent(AddUpdateDeleteStudentDto addUpdateDeleteStudentDto)
        {
            var student = addUpdateDeleteStudentDto.TOStudent();
            studentRepository.Update(student);
           return await studentRepository.SaveChangesAsync();
           ;

        }

        public async Task<int> DeleteStudent(AddUpdateDeleteStudentDto addUpdateDeleteStudentDto)
        {
            var student = addUpdateDeleteStudentDto.TOStudent();
            studentRepository.Delete(student);
            return await studentRepository.SaveChangesAsync();
        }




    }
}

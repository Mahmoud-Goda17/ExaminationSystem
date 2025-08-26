using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using Services.Abstraction;
using Shared;
using Shared.ExamDto;
using Shared.QuestionDtos;
using Domain.Enums;
using System.Runtime.CompilerServices;

namespace Services
{
    public class ExamService(IExamRepository repository) : IExamService
    {
        public async Task<IEnumerable<ExamDto>> GetAllExamsAsync()
        {
            var exams = await repository.GetAllAsync();
            var result= exams.Select(x => new ExamDto
            {
                Title = x.Title,
                TotalQuestion = x.TotalQuestion,
                Type = x.Type,
            }).ToList();
            return result;
        }

        public async Task<ExamDto?> GetExamByIdAsync(int id)
        {
            var exam = await repository.GetAsync(id);
            if (exam is null) return null;
            var result = new ExamDto()
            {
                Title = exam.Title,
                TotalQuestion = exam.TotalQuestion,
                Type = exam.Type,
            };
            return result;
        }

        public async Task<ExamWithCourse?> GetExamWithCourseAsync(int id)
        {
            var exam= await repository.GetExamWithCourseAsync(id);
            if (exam is null) return null;
            var result = new ExamWithCourse()
            {
                Title = exam.Title,
                TotalQuestion = exam.TotalQuestion,
                Type = exam.Type,
                courseForExam = new CourseForExam()
                {
                    Name = exam.Course.Name,
                }
            };
            return result;
        }

        public async Task<ExamWithQuestions?> GetExamWithQuestionsAsync(int id)
        {
            var exam= await repository.GetExamWithQuestionsAsync(id);
            if (exam is null) return null;
            var result = new ExamWithQuestions()
            {
                Title = exam.Title,
                TotalQuestion = exam.TotalQuestion,
                Type = exam.Type,
                questionForExams = exam.ExamQuestions.Select(EQ => new QuestionForExam
                {
                    Text = EQ.Question.Text,
                    Level = EQ.Question.Level,
                    Score = EQ.Question.Score,
                }).ToList(),

            };
            return result;
        }

        public async Task<ExamWithStudents?> GetExamWithStudentsAsync(int id)
        {
            var exam= await repository.GetExamWithStudentAsync(id);
            if (exam is null) return null;
            var result = new ExamWithStudents()
            {
                Title = exam.Title,
                TotalQuestion = exam.TotalQuestion,
                Type = exam.Type,
                studentForExams = exam.StudentExams.Select(SE => new StudentForExam
                {
                    FullName = SE.Student.FullName,
                }).ToList()

            };
            return result;
        }
        public async Task<int> AddExamAsync(AddUpdateDeleteExamDto addUpdateDeleteExamDto)
        {
            var exam=addUpdateDeleteExamDto.Toexams();
            await repository.AddAsync(exam);
            return await repository.SaveChangesAsync();
        }

        public async Task<int> UpdateExam(AddUpdateDeleteExamDto addUpdateDeleteExamDto)
        {
            var exam = addUpdateDeleteExamDto.Toexams();
            repository.Update(exam);
            return await repository.SaveChangesAsync();

        }
        public async Task<int> DeleteExam(AddUpdateDeleteExamDto addUpdateDeleteExamDto)
        {
            var exam = addUpdateDeleteExamDto.Toexams();
            repository.Delete(exam);
            return await repository.SaveChangesAsync();
        }

        public async Task<bool> AddQuestionsToExamManualyAsync(int Examid, List<AddUpdateDeleteQuestionDto> addUpdateDeleteQuestionDtos)
        {
            var Exam = await repository.GetExamWithQuestionsAsync(Examid);
            if (Exam is null) return false;
            foreach (var dto in addUpdateDeleteQuestionDtos)
            {
                var question = dto.ToQuestion();

                if (question.Id > 0)
                {
                    // سؤال موجود من قبل
                    Exam.ExamQuestions.Add(new ExamQuestions
                    {
                        ExamId = Examid,
                        QuestionId = question.Id
                    });
                }
                else
                {
                    // سؤال جديد
                    Exam.ExamQuestions.Add(new ExamQuestions
                    {
                        ExamId = Examid,
                        Question = question
                    });
                }
            }
            await repository.SaveChangesAsync();
            return true;

        }

        public async Task<bool> ReplaceQuestionsExamAsync(int Examid, List<AddUpdateDeleteQuestionDto> addUpdateDeleteQuestionDtos)
        {
            var Exam = await repository.GetExamWithQuestionsAsync(Examid);
            if (Exam is null) return false;
            Exam.ExamQuestions.Clear();
            foreach (var dto in addUpdateDeleteQuestionDtos)
            {
                var question = dto.ToQuestion();

                if (question.Id > 0)
                {
                    // سؤال موجود من قبل
                    Exam.ExamQuestions.Add(new ExamQuestions
                    {
                        ExamId = Examid,
                        QuestionId = question.Id
                    });
                }
                else
                {
                    // سؤال جديد
                    Exam.ExamQuestions.Add(new ExamQuestions
                    {
                        ExamId = Examid,
                        Question = question
                    });
                }
            }
            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> StartExamAsync(int ExamId, int StudentId)
        {
            var Exam=await repository.GetExamWithStudentAsync(ExamId);
            if (Exam is null) return false;
            var exam= await repository.GetExamWithCourseAsync(ExamId);
            if (exam is null) return false;


            var isEnrolled = exam.Course.StudentCourses.Any(SC=>SC.StudentId==StudentId);
            if (!isEnrolled) return false;

            if (Exam.Type==ExamType.Final)
            {
                if (Exam.StudentExams.Any(SE => SE.StudentId == StudentId))
                    return false;
            }
            Exam.StudentExams.Add(new StudentExams
            {
                StudentId = StudentId,
                ExamId = Exam.Id,
                Score = 0,
                SubmitedAt = null,
             });
            await repository.SaveChangesAsync();
            return true;
                

        }
        public async Task<StudentExamResultDto?> GetLastResultAsync(int studentId)
        {
            var studentExam = await repository.GetLastStudentExamAsync(studentId);
            if (studentExam == null) return null;

            return new StudentExamResultDto
            {
                ExamId = studentExam.ExamId,
                ExamName = studentExam.Exam.Title,
                Score = studentExam.Score,
                SubmitedAt = studentExam.SubmitedAt!.Value,
                StudentName=studentExam.Student.FullName,
                
            };
        }
        public async Task<StudentExams?> GetSpecificResultAsync(int studentId, int examId)
        {
            return await repository.GetSpecificResultAsync(studentId, examId);
        }

        public async Task<bool> SubmitExamAsync(int examId, int studentId)
        {
            var studentexam= await repository.GetStudentExamAsync(studentId, examId);
            if (studentexam is null || studentexam.SubmitedAt!=null) return false;
            int totalScore = 0;
            foreach (var answer in studentexam.studentAnswers)
            {
                var CorrectChoice = answer.Question.Choices.FirstOrDefault(c => c.IsCorrect);
                if (CorrectChoice != null && answer.ChoiceId == CorrectChoice.Id)
                {
                    totalScore += 1;
                }
            }
            studentexam.SubmitedAt = DateTime.UtcNow;
            studentexam.Score = totalScore;
            await repository.SaveChangesAsync();
            return true;

        }

        public async Task<bool> GenerateQuestionsToExamAutomatically(int Examid)
        {
            var exam= await repository.GetExamWithCourseAndExamQuestion(Examid);
            if (exam is null) return false;
            int questionCount = exam.Type == ExamType.Final ? 50 : 10;
            var questions = exam.Course.Questions
                .ToList();
            var random = new Random();
            var selectedQuestions = questions
                .OrderBy(x => random.Next())
                .Take(questionCount)
                .ToList();
            exam.ExamQuestions.Clear();
            foreach (var question in selectedQuestions)
            {
                exam.ExamQuestions.Add(new ExamQuestions
                {
                    ExamId = exam.Id,
                    QuestionId = question.Id
                });
            }
            await repository.SaveChangesAsync();
            return true;
        }
    }
}

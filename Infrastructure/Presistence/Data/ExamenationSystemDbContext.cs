using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Presistence.Data
{
    public class ExamenationSystemDbContext:IdentityDbContext<AppUser>
    {
        public ExamenationSystemDbContext(DbContextOptions<ExamenationSystemDbContext> options):base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentExams>()
                        .HasKey(SE => new { SE.StudentId, SE.ExamId });

            modelBuilder.Entity<StudentExams>()
                        .HasOne(SE => SE.Student)
                        .WithMany(S => S.StudentExams)
                        .HasForeignKey(SE => SE.StudentId);

            modelBuilder.Entity<StudentExams>()
                        .HasOne(SE => SE.Exam)
                        .WithMany(E => E.StudentExams)
                        .HasForeignKey(SE => SE.ExamId);




            modelBuilder.Entity<StudentCourses>()
                        .HasKey(SC => new { SC.StudentId, SC.CourseId });

            modelBuilder.Entity<StudentCourses>()
                .HasOne(SC => SC.Course)
                .WithMany(C => C.StudentCourses)
                .HasForeignKey(Sc => Sc.CourseId);

            modelBuilder.Entity<StudentCourses>()
                       .HasOne(SC => SC.Student)
                       .WithMany(S => S.StudentCourses)
                       .HasForeignKey(SC => SC.StudentId);




            modelBuilder.Entity<ExamQuestions>()
                        .HasKey(EQ => new { EQ.ExamId, EQ.QuestionId });

            modelBuilder.Entity<ExamQuestions>()
                        .HasOne(EQ => EQ.Exam)
                        .WithMany(E => E.ExamQuestions)
                        .HasForeignKey(EQ => EQ.ExamId)
                        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExamQuestions>()
                        .HasOne(EQ => EQ.Question)
                        .WithMany(Q => Q.ExamQuestions)
                        .HasForeignKey(EQ => EQ.QuestionId)
                        .OnDelete(DeleteBehavior.Cascade);




            modelBuilder.Entity<Courses>()
                        .HasOne(C => C.Instructor)
                        .WithMany(I => I.Courses)
                        .HasForeignKey(C => C.InstructorId);




            modelBuilder.Entity<Choices>()
                        .HasOne(C => C.Question)
                        .WithMany(Q => Q.Choices)
                        .HasForeignKey(c => c.QuistionId);



            modelBuilder.Entity<Exams>()
                        .HasOne(E => E.Course)
                        .WithMany(C => C.Exams)
                        .HasForeignKey(E => E.CourseId);



            modelBuilder.Entity<Questions>()
                        .HasOne(Q => Q.Instructor)
                        .WithMany(I => I.Questions)
                        .HasForeignKey(Q => Q.InstructorId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Questions>()
                        .HasOne(Q => Q.course)
                        .WithMany(c => c.Questions)
                        .HasForeignKey(Q => Q.CoursesId)
                        .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<StudentAnswer>()
                        .HasOne(SA => SA.StudentExam)
                        .WithMany(Se => Se.studentAnswers)
                        .HasForeignKey(SA => new {SA.StudentID,SA.ExamId})
                        .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<StudentAnswer>()
                        .HasOne(SA => SA.Question)
                        .WithMany(Q => Q.studentAnswers)
                        .HasForeignKey(SA => SA.QuestionId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentAnswer>()
                        .HasOne(SA => SA.Choice)
                        .WithMany(c => c.studentAnswers)
                        .HasForeignKey(SA => SA.ChoiceId)
                        .OnDelete(DeleteBehavior.Cascade);


        }
        public DbSet<Choices> Choices { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Exams> exams { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Questions> Questions { get; set; }
        public DbSet<StudentAnswer> studentAnswers { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<StudentExams> StudentExams { get; set; }
        public DbSet<StudentCourses> StudentCourses { get; set; }
        public DbSet<ExamQuestions> ExamQuestions { get; set; }

    }
}

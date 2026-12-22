using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationTracker
{
    public class Repository : IGraduationRepository
    {
        private readonly Student[] _students;
        private readonly Course[] _courses;
        private readonly Requirement[] _requirements;
        private readonly Diploma[] _diplomas;

        public Repository()
            : this(InitializeStudents(), InitializeCourses(), InitializeRequirements(), InitializeDiplomas())
        {
        }

        public Repository(Student[] students, Course[] courses, Requirement[] requirements, Diploma[] diplomas)
        {
            _students = students;
            _courses = courses;
            _requirements = requirements;
            _diplomas = diplomas;
        }
        public Student GetStudent(int id)
        {
            return _students.FirstOrDefault(student => student.Id == id);
        }

        public Course GetCourse(int id)
        {
            return _courses.FirstOrDefault(course => course.Id == id);
        }

        public Requirement GetRequirement(int id)
        {
            return _requirements.FirstOrDefault(requirement => requirement.Id == id);
        }

        public Diploma GetDiploma(int id)
        {
            return _diplomas.FirstOrDefault(diploma => diploma.Id == id);
        }

        private static Student[] InitializeStudents()
        {
            return new Student[]
            {
                new Student
                {
                    Id = 1,
                    Courses = new CourseResult[]
                    {
                        new CourseResult{CourseId = 1, Mark=95 },
                        new CourseResult{CourseId = 2, Mark=95 },
                        new CourseResult{CourseId = 3, Mark=95 },
                        new CourseResult{CourseId = 4, Mark=95 }
                    }

                },
                new Student
                {
                    Id = 2,
                    Courses = new CourseResult[]
                    {
                        new CourseResult{CourseId = 1, Mark=80 },
                        new CourseResult{CourseId = 2, Mark=80 },
                        new CourseResult{CourseId = 3, Mark=80 },
                        new CourseResult{CourseId = 4, Mark=80 }
                    }
                },
                new Student
                {
                    Id = 3,
                    Courses = new CourseResult[]
                    {
                        new CourseResult{CourseId = 1, Mark=50 },
                        new CourseResult{CourseId = 2, Mark=50 },
                        new CourseResult{CourseId = 3, Mark=50 },
                        new CourseResult{CourseId = 4, Mark=50 }
                    }
                },
                new Student
                {
                    Id = 4,
                    Courses = new CourseResult[]
                    {
                        new CourseResult{CourseId = 1, Mark=40 },
                        new CourseResult{CourseId = 2, Mark=40 },
                        new CourseResult{CourseId = 3, Mark=40 },
                        new CourseResult{CourseId = 4, Mark=40 }
                    }
                }
            };
        }

        private static Course[] InitializeCourses()
        {
            return new Course[]
            {
                new Course { Id = 1, Name = "Math", Credits = 1 },
                new Course { Id = 2, Name = "Science", Credits = 1 },
                new Course { Id = 3, Name = "Literature", Credits = 1 },
                new Course { Id = 4, Name = "Physical Education", Credits = 1 }
            };
        }

        private static Diploma[] InitializeDiplomas()
        {
            return new[]
            {
                new Diploma
                {
                    Id = 1,
                    RequiredCredits = 4,
                    RequirementIds = new[] { 100, 102, 103, 104 }
                }
            };
        }

        private static Requirement[] InitializeRequirements()
        {
            return new Requirement[]
            {
                new Requirement{
                    Id = 100,
                    Name = "Math",
                    RequiredCredits=1,
                    Courses = new CourseRequirement[]
                    {
                        new CourseRequirement{ CourseId=1, MinimumMark=50 }
                    }
                },
                new Requirement{
                    Id = 102,
                    Name = "Science",
                    RequiredCredits=1,
                    Courses = new CourseRequirement[]
                    {
                        new CourseRequirement{ CourseId=2, MinimumMark=50 }
                    }
                },
                new Requirement{
                    Id = 103,
                    Name = "Literature",
                    RequiredCredits=1,
                    Courses = new CourseRequirement[]
                    {
                        new CourseRequirement{ CourseId=3, MinimumMark=50 }
                    }
                },
                new Requirement{
                    Id = 104,
                    Name = "Physical Education",
                    RequiredCredits=1,
                    Courses = new CourseRequirement[]
                    {
                        new CourseRequirement{ CourseId=4, MinimumMark=50 }
                    }
                }
            };
        }
    }
}

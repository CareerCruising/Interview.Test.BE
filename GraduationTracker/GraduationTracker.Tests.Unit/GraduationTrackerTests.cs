using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace GraduationTracker.Tests.Unit
{
    [TestClass]
    public class GraduationTrackerTests
    {
        [TestMethod]
        public void TestHasCredits()
        {
            // TODO: Refactor existing unit tests and expand test coverage.
            // Only references to the updated domain models and repository have been corrected at this stage.
            var repository = new Repository();
            var tracker = new GraduationTracker(repository);
            var diploma = new Diploma
            {
                Id = 1,
                RequiredCredits = 4,
                RequirementIds = new int[] { 100, 102, 103, 104 }
            };

            var students = new[]
            {
                new Student
                {
                    Id = 1,
                    Courses = new CourseResult[]
                    {
                        new CourseResult { CourseId = 1, Mark = 95 },
                        new CourseResult { CourseId = 2, Mark = 95 },
                        new CourseResult { CourseId = 3, Mark = 95 },
                        new CourseResult { CourseId = 4, Mark = 95 }
                    }
                },
                new Student
                {
                    Id = 2,
                    Courses = new CourseResult[]
                    {
                        new CourseResult { CourseId = 1, Mark = 80 },
                        new CourseResult { CourseId = 2, Mark = 80 },
                        new CourseResult { CourseId = 3, Mark = 80 },
                        new CourseResult { CourseId = 4, Mark = 80 }
                    }
                },
                new Student
                {
                    Id = 3,
                    Courses = new CourseResult[]
                    {
                        new CourseResult { CourseId = 1, Mark = 50 },
                        new CourseResult { CourseId = 2, Mark = 50 },
                        new CourseResult { CourseId = 3, Mark = 50 },
                        new CourseResult { CourseId = 4, Mark = 50 }
                    }
                },
                new Student
                {
                    Id = 4,
                    Courses = new CourseResult[]
                    {
                        new CourseResult { CourseId = 1, Mark = 40 },
                        new CourseResult { CourseId = 2, Mark = 40 },
                        new CourseResult { CourseId = 3, Mark = 40 },
                        new CourseResult { CourseId = 4, Mark = 40 }
                    }
                }
            };

            var graduated = new List<Tuple<bool, Standing>>();

            foreach (var student in students)
            {
                graduated.Add(tracker.HasGraduated(diploma, student));
            }

            // TODO: Replace this assertion with assertions that verify graduation eligibility and academic standing.
            // The existing assertion only checks whether the list is empty.
            Assert.IsFalse(graduated.Any());
        }
    }
}

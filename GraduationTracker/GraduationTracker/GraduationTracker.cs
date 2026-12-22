using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationTracker
{
    // TODO: Refactor the graduation logic to align with the updated domain models.
    // Address credit calculation, requirement validation, and graduation eligibility using a more declarative approach.
    // Updated model references and corrected the highest academic standing.
    // Further business logic improvements are pending.
    public partial class GraduationTracker
    {
        private readonly IGraduationRepository _repository;
        public GraduationTracker(IGraduationRepository repository)
        {
            _repository = repository;
        }

        public Tuple<bool, Standing> HasGraduated(Diploma diploma, Student student)
        {
            var credits = 0;
            var average = 0;

            for (int i = 0; i < diploma.RequirementIds.Length; i++)
            {
                for (int j = 0; j < student.Courses.Length; j++)
                {
                    var requirement = _repository.GetRequirement(diploma.RequirementIds[i]);

                    for (int k = 0; k < requirement.Courses.Length; k++)
                    {
                        if (requirement.Courses[k].CourseId == student.Courses[j].CourseId)
                        {
                            average += student.Courses[j].Mark;
                            if (student.Courses[j].Mark > requirement.Courses[k].MinimumMark)
                            {
                                credits += requirement.RequiredCredits;
                            }
                        }
                    }
                }
            }

            average = average / student.Courses.Length;

            var standing = Standing.None;

            if (average < 50)
                standing = Standing.Remedial;
            else if (average < 80)
                standing = Standing.Average;
            else if (average < 95)
                standing = Standing.MagnaCumLaude;
            else
                standing = Standing.SummaCumLaude;

            switch (standing)
            {
                case Standing.Remedial:
                    return new Tuple<bool, Standing>(false, standing);
                case Standing.Average:
                    return new Tuple<bool, Standing>(true, standing);
                case Standing.SummaCumLaude:
                    return new Tuple<bool, Standing>(true, standing);
                case Standing.MagnaCumLaude:
                    return new Tuple<bool, Standing>(true, standing);

                default:
                    return new Tuple<bool, Standing>(false, standing);
            }
        }
    }
}
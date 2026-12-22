using System;
using System.Collections.Generic;
using System.Text;

namespace GraduationTracker
{
    public interface IGraduationRepository
    {
        Requirement GetRequirement(int id);
        Course GetCourse(int id);
    }
}

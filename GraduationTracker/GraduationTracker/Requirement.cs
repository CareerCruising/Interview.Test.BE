namespace GraduationTracker
{
    public class Requirement
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int RequiredCredits { get; set; }
        public CourseRequirement[] Courses { get; set; } = [];
    }
}

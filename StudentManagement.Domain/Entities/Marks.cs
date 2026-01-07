using StudentManagement.Domain.Base;

namespace StudentManagement.Domain.Entities
{
    public class Marks : BaseEntity
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int ObtainedMarks { get; set; }

        public int TotalMarks { get; set; }
    }
}

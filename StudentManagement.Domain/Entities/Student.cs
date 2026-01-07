using StudentManagement.Domain.Base;

namespace StudentManagement.Domain.Entities
{
    public class Student : BaseEntity
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public int CreatedByTeacherId { get; set; }
    }
}

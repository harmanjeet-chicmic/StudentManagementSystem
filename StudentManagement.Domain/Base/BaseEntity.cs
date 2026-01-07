namespace StudentManagement.Domain.Base
{
    public abstract class BaseEntity
    {
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

namespace StudentManagement.Application.DTOs.Marks
{
    public class MarksCreateDto
    {
        public int StudentId { get; set; }
        public int ObtainedMarks { get; set; }
        public int TotalMarks { get; set; }
    }
}

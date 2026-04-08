namespace APIproject.Data
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public decimal CourseFees { get; set; }
        public string Duration { get; set; }
        public string TrainerName { get; set; }
        public DateTime StartDate { get; set; }
       public bool IsActive { get; set; }
    }
}

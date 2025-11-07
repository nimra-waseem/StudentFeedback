namespace WebApplication2.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string Course { get; set; }
        public string Comments { get; set; }
        public int Ratings { get; set; }
        public readonly DateTime DateSubmitted = DateTime.Now;
    }
}

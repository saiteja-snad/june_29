using System.ComponentModel.DataAnnotations;

namespace CourseManagementSystem.Models
{
    public class Course
    {
        [Required]
        private int courseId;
        private string courseName;
        [Required]
        private int duration;
        
        private int fee;
        [Required]
        private string trainer;

        public Course()
        {
        }

        public Course(int courseId, string courseName, int duration, int fee, string trainer)
        {
            this.CourseId = courseId;
            this.CourseName = courseName;
            this.Duration = duration;
            this.Fee = fee;
            this.Trainer = trainer;
        }

        public int CourseId { get => courseId; set => courseId = value; }
        public string CourseName { get => courseName; set => courseName = value; }
        public int Duration { get => duration; set => duration = value; }
        public string Trainer { get => trainer; set => trainer = value; }
        public int Fee { get => fee; set => fee = value; }
    }
}

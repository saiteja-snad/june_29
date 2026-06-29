using System.ComponentModel.DataAnnotations;

namespace CourseManagementSystem.DTOS
{
    public class UpdateDtos
    {
        private string courseName;
        [Required]
        private int duration;

        private int fee;
        [Required]
        private string trainer;

        public string CourseName { get => courseName; set => courseName = value; }
        public int Duration { get => duration; set => duration = value; }
        public int Fee { get => fee; set => fee = value; }
        public string Trainer { get => trainer; set => trainer = value; }
    }
}

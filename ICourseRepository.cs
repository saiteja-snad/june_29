using CourseManagementSystem.Models;

namespace CourseManagementSystem.Repository
{
    public interface ICourseRepository
    {
        List<Course> GetAll();
        Course GetByCourseId(int courseId);
        Course AddCourse(Course course);

        bool DeleteCourse(int courseId);

        Course UpdateCourse(int courseId ,Course course);
    }
}

using CourseManagementSystem.Models;

namespace CourseManagementSystem.Services
{
    public interface ICourseServices
    {
        List<Course> GetAllCourse();
        Course GetCoureById(int courseId);
     Course AddCourse(Course course);

        bool DeleteCourse(int courseId);
        Course UpdateCoures(int  courseId,Course course);
    }
}

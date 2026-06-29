using CourseManagementSystem.Models;
using CourseManagementSystem.Repository;

namespace CourseManagementSystem.Services
{
    public class CourseServices : ICourseServices
    {
        private readonly ICourseRepository _repo;
        public CourseServices(ICourseRepository repo)
        {
            _repo= repo;
        }
        Course ICourseServices.AddCourse(Course course)
        {
           return  _repo.AddCourse(course);
        }

       bool  ICourseServices.DeleteCourse(int courseId)
        {
            
           return  _repo.DeleteCourse(courseId);

        }

        List<Course> ICourseServices.GetAllCourse()
        {
            return _repo.GetAll();
        }

        Course ICourseServices.GetCoureById(int courseId)
        {
            return _repo.GetByCourseId(courseId);
        }

        Course ICourseServices.UpdateCoures(int courseId, Course course)
        {
           return _repo.UpdateCourse(courseId, course);
        }
    }
}

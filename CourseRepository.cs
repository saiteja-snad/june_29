using CourseManagementSystem.Data;
using CourseManagementSystem.Models;

namespace CourseManagementSystem.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbcontext _context;

        public CourseRepository(ApplicationDbcontext  context)
        {
            _context=context ;
        }

       
        Course ICourseRepository.AddCourse(Course course)
        {
          _context.Courses.Add(course);
            _context.SaveChanges();
           return course;

        }

        bool ICourseRepository.DeleteCourse(int courseId)
        { 
            var course=_context.Courses.Find(courseId);
            if (course == null)
            {
                return false;
            }
            _context.Courses.Remove(course);
            _context.SaveChanges ();
            return true;
        }

        List<Course> ICourseRepository.GetAll()
        {
            return _context.Courses.ToList();
        }

        Course ICourseRepository.GetByCourseId(int courseId)
        {
            return _context.Courses.Find(courseId);
        }

        Course ICourseRepository.UpdateCourse(int courseId  ,Course course)
        {
            var emp1 = _context.Courses.Find(courseId);

            emp1.CourseName = course.CourseName;
            emp1.Duration= course.Duration;
            emp1.Trainer= course.Trainer;
            emp1.Fee= course.Fee;
       
            _context.SaveChanges() ;
            return emp1;
        }
    }
}

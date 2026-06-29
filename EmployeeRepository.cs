using SNAD_Developers_Employee_Management.Data;
using SNAD_Developers_Employee_Management.DTOS;
using SNAD_Developers_Employee_Management.Models;

namespace SNAD_Developers_Employee_Management.Repositorys
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context= context;
        }

        public Employee AddEmployee(AddEmployeeDto dto)
        {
            //_context.Employees.Add(dto);
            Employee emp = new Employee();
           emp.EmployeeName = dto.EmployeeName;
           emp.Email1 = dto.Email1;
            emp.Phone= dto.Phone;
            emp.Address= dto.Address;
            emp.Department= dto.Department;
            emp.Designation= dto.Designation;
            emp.Salary= dto.Salary;
            emp.Experience= dto.Experience;
            emp.Manager= dto.Manager;
            emp.TeamLead= dto.TeamLead;
            emp.ReportingManager= dto.ReportingManager;
            emp.SystemNumber= dto.SystemNumber;
            emp.JoiningDate= dto.JoiningDate;
            emp.Status= dto.Status;
            _context.Employees.Add(emp);
            _context.SaveChanges();
            return emp;
        }

       
        public bool DeleteEmployee(int id)
        {
            var r = _context.Employees.Find(id);
            if (r == null)
            {
                return false;
            }
            _context.Employees.Remove(r);
            _context.SaveChanges();
            return true;
        }

        public List<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            return _context.Employees.Find(id);
        }

        public List<Employee> getPages(int pageNumber, int pageSize)
        {
            return _context.Employees.Skip((pageNumber - 1) * (pageSize)).Take(pageSize).ToList();
        }

        public Employee Search(int id)
        {
            return _context.Employees.FirstOrDefault(e => e.EmployeeId == id);
        }

        public List<Employee> sorting(int price)
        {
            return _context.Employees.OrderBy(e => e.Salary).ToList();
        }

        public Employee UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            var r= _context.Employees.Find(id);
            if (r == null)
            {
                return null;
            }
            r.Phone = dto.Phone;
            r.Address = dto.Address;
            r.Department = dto.Department;
            r.Designation = dto.Designation;
            r.Salary = dto.Salary;
            r.Experience = dto.Experience;
            r.Manager = dto.Manager;
            r.TeamLead = dto.TeamLead;
            r.ReportingManager = dto.ReportingManager;
           r.SystemNumber = dto.SystemNumber;
            r.Status = dto.Status;
            _context.SaveChanges ();
            return r;


        }

    }
}

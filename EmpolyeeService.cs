using SNAD_Developers_Employee_Management.DTOS;
using SNAD_Developers_Employee_Management.Models;
using SNAD_Developers_Employee_Management.Repositorys;

namespace SNAD_Developers_Employee_Management.Services
{
    public class EmpolyeeService : IEmpolyeeService
    {
        private readonly IEmployeeRepository _rep;

        public EmpolyeeService(IEmployeeRepository rep)
        {
            _rep= rep;
        }

        public Employee AddEmployee(AddEmployeeDto dto)
        {
            return _rep.AddEmployee(dto);
        }

        public bool DeleteEmployee(int id)
        {
            return (_rep.DeleteEmployee(id));
        }

        public List<Employee> GetAll()
        {
            return _rep.GetAll();
        }

        public Employee GetById(int id)
        {
            return _rep.GetById(id);
        }
        public List<Employee> getPages(int pageNumber, int pageSize)
        {
            return _rep.getPages(pageNumber, pageSize);
        }

        public Employee Search(int id)
        {
            return _rep.Search(id);
        }

        public List<Employee> sorting(int price)
        {
            return _rep.sorting(price);
        }

        public Employee UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
           return _rep.UpdateEmployee(id, dto);
        }
    }
}

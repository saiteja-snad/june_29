using SNAD_Developers_Employee_Management.DTOS;
using SNAD_Developers_Employee_Management.Exceptions;
using SNAD_Developers_Employee_Management.Models;

namespace SNAD_Developers_Employee_Management.Repositorys
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        Employee GetById(int id);
        Employee AddEmployee(AddEmployeeDto dto);
        Employee UpdateEmployee(int id, UpdateEmployeeDto dto);
        bool DeleteEmployee(int id);
        List<Employee> getPages(int pageNumber, int pageSize);

        Employee Search(int id);

        List<Employee> sorting(int price);
    }
}

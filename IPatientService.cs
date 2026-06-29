using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public interface IPatientService
    {
        List<Patient> GetAllPatients();
        Patient GetById(int id);

        Patient Addall(AddPatient patient);
        Patient Update(int id, UpdatePatientDto patient);
        bool Delete(int id);
        List<Patient> getAllPage(PaginationDto  paginationDto1);
        List<Patient> getdisease(string disease);
        
    }
}

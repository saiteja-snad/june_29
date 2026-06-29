using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repositorys
{
    public interface IPatientRepository
    {
        List<Patient> GetAllPatients();
        Patient GetById(int id);

        Patient Addall(AddPatient patient);
        Patient Update(int id,UpdatePatientDto patient);
        bool Delete(int id);
        List<Patient> GetAllPages(PaginationDto paginationDto);
        List<Patient> Getlistofdisease(string disease);

    }
}

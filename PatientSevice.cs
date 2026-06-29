using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repositorys;

namespace HospitalManagementSystem.Services
{
    public class PatientSevice : IPatientService
    {
        private readonly IPatientRepository _repo;

        public PatientSevice(IPatientRepository repo)
        {
            _repo = repo;
        }

        public Patient Addall(AddPatient patientdto)
        {
            return _repo.Addall(patientdto);
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }

        public List<Patient> getAllPage(PaginationDto paginationDto)
        {
            return _repo.GetAllPages(paginationDto);
        }

        public List<Patient> GetAllPatients()
        {
            return _repo.GetAllPatients();
        }

        public Patient GetById(int id)
        {
           return _repo.GetById(id);
        }

        public List<Patient> getdisease(string disease)
        {return _repo.Getlistofdisease(disease);
        }

        public Patient Update(int id, UpdatePatientDto patientdto)
        {
           return (_repo.Update(id, patientdto));
        }
    }
}   

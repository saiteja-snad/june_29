using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection.Metadata.Ecma335;

namespace HospitalManagementSystem.Repositorys
{
    public class patientRepository:IPatientRepository
    {
        private readonly ApplicationDbContext _context;

       

        public patientRepository(ApplicationDbContext context) {
            _context= context;
        }

        public Patient Addall(AddPatient patientdto)
        {
            var patient = new Patient
            {
                PatientName = patientdto.PatientName,
                Disease=patientdto.Disease,
                Doctor=patientdto.Doctor,
                Age1=patientdto.Age1,
            };
            _context.Patients.Add(patient);
            _context.SaveChanges();
            return patient;

        }

        public bool Delete(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null)
            {
                return false;
            }
            _context.Patients.Remove(patient);
            _context.SaveChanges();
            return true;
        }

        public List<Patient> GetAllPages(PaginationDto paginationDto)
        {
            return _context.Patients.Skip((paginationDto.PageNumber - 1) * paginationDto.PageSize).Take(paginationDto.PageSize).ToList();
        }

        public List<Patient> GetAllPatients()
        {
            return _context.Patients.ToList();
        }

        public Patient GetById(int id)
        {
            return _context.Patients.Find(id);
        }

        public Patient Update(int id,UpdatePatientDto patient)
        {
            var host= _context.Patients.Find(id);
            if (host == null)
            {
                return null;
            }
            host.PatientName = patient.PatientName;
            host.Disease= patient.Disease;
            host.Doctor= patient.Doctor;
            host.Age1 = patient.Age1;
            _context.SaveChanges();
            return host;
        }

        public List<Patient> Getlistofdisease(string disease)
        {
            return _context.Patients.Where(p=>p.Disease==disease).ToList();
        }

        
       
        
    }
}

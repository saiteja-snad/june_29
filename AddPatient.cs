using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data
{
    public class AddPatient
    {
        private string patientName;
        private string disease;
        private string doctor;
        private int Age;

     
        public string PatientName { get => patientName; set => patientName = value; }
        public string Disease { get => disease; set => disease = value; }
        public string Doctor { get => doctor; set => doctor = value; }
        public int Age1 { get => Age; set => Age = value; }

    }
}

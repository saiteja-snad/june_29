using System.ComponentModel.DataAnnotations;

namespace SNAD_Developers_Employee_Management.DTOS
{
    public class AddEmployeeDto
    {
        [Required]
        private string employeeName;
        [EmailAddress ]
        private string Email;
        [Phone ]
        private string phone;
        private string address;
        [Required ]
        private string department;
        [Required ]
        private string designation;
        [Range (15000,50000000)]
        private int salary;
        private int experience;
        [Required]
        private string manager;
        [Required]
        private string teamLead;
        [Required]
        private string reportingManager;
        [Required]
        private int systemNumber;
        private DateTime joiningDate;
        private string status;
        public string EmployeeName { get => employeeName; set => employeeName = value; }
        public string Email1 { get => Email; set => Email = value; }
        public string Phone { get => phone; set => phone = value; }
        public string Address { get => address; set => address = value; }
        public string Department { get => department; set => department = value; }
        public string Designation { get => designation; set => designation = value; }
        public int Salary { get => salary; set => salary = value; }
        public int Experience { get => experience; set => experience = value; }
        public string Manager { get => manager; set => manager = value; }
        public string TeamLead { get => teamLead; set => teamLead = value; }
        public string ReportingManager { get => reportingManager; set => reportingManager = value; }
        public int SystemNumber { get => systemNumber; set => systemNumber = value; }
        public DateTime JoiningDate { get => joiningDate; set => joiningDate = value; }
        public string Status { get => status; set => status = value; }
    }
}

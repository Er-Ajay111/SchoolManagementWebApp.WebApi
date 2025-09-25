using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementWebApp.Dtos.StudentDto
{
    public class StudentRegistrationDto
    {
        public int Id { get; set; }
        public string StdFName { get; set; }
        public string StdLName { get; set; }
        public string StdEmail { get; set; }
        public string StdGender { get; set; }
        public string StdPhoneNumber { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public int Standard { get; set; }
        public char Section { get; set; }
        public string StdAddress { get; set; }
        public string StdState { get; set; }
        public string StdCity { get; set; }
        public string ZipCode { get; set; }
        public string StdGuardianName { get; set; }
    }
}

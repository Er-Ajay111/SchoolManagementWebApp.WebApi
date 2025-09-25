using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolManagementWebApp.Dtos.StudentDto;

namespace SchoolManagementWebApp.BL.Student.IServices
{
    public interface IStudentService
    {
        Task<string> AddNewStudentRegistration(StudentRegistrationDto studentRegistrationDto);
        Task<List<StudentRegistrationDto>> GetAllStudentRegistrationDetails();
        Task<StudentRegistrationDto> GetStudentRegistrationById(int id);
        Task<StudentRegistrationDto> UpdateStudentRegistration(int id, StudentRegistrationDto studentRegistrationDto);
        Task<bool> DeleteStudentRegistration(int id);
    }
}

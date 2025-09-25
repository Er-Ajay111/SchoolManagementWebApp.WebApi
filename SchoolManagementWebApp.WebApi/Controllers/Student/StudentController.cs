using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementWebApp.BL.Student.IServices;
using SchoolManagementWebApp.Dtos.StudentDto;

namespace SchoolManagementWebApp.WebApi.Controllers.StudentController
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet("GetAllStudents")]

        public async Task<IActionResult> GetaAllStudents()
        {
            try
            {
                var students = await _studentService.GetAllStudentRegistrationDetails();
                if (students == null || !students.Any())
                {
                    return NotFound("No student records found.");
                }
                return Ok(students);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
              $"An error occurred while fetching student details: {ex.Message}");
            }
        }
        [HttpGet("GetStudentById/{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            try
            {
                var student = await _studentService.GetStudentRegistrationById(id);
                if (student == null)
                {
                    return NotFound($"No student found with ID {id}.");
                }
                return Ok(student);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
              $"An error occurred while fetching student details: {ex.Message}");
            }
        }
        [HttpPost("AddNewStudent")]
        public async Task<IActionResult> AddNewStudent(StudentRegistrationDto studentRegistrationDto)
        {
            try
            {
                if (studentRegistrationDto == null)
                {
                    return BadRequest("Student registration data cannot be null.");
                }
                var resultMessage = await _studentService.AddNewStudentRegistration(studentRegistrationDto);
                if (!resultMessage.Contains("Student registration successful.",StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(resultMessage);
                }
                return Ok(resultMessage);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
              $"An error occurred while adding new student: {ex.Message}");
            }
        }
        [HttpPut("UpdateStudent/{id}")]
        public async Task<IActionResult> UpdateStudent(int id,StudentRegistrationDto studentRegistrationDto)
        {
            try
            {
                if (studentRegistrationDto == null)
                {
                    return BadRequest("Student registration data cannot be null.");
                }
                var updatedStudent = await _studentService.UpdateStudentRegistration(id, studentRegistrationDto);
                if (updatedStudent == null)
                {
                    return NotFound($"No student found with ID {id} to update.");
                }
                return Ok(updatedStudent);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
              $"An error occurred while updating student: {ex.Message}");
            }
        }
        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var isDeleted = await _studentService.DeleteStudentRegistration(id);
                if (!isDeleted)
                {
                    return NotFound($"No student found with ID {id} to delete.");
                }
                return Ok($"Student with ID {id} deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
              $"An error occurred while deleting student: {ex.Message}");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SchoolManagementWebApp.BL.Student.IServices;
using SchoolManagementWebApp.DB.Data;
using SchoolManagementWebApp.DB.Models;
using SchoolManagementWebApp.Dtos.StudentDto;

namespace SchoolManagementWebApp.BL.Student.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;

        public StudentService(AppDbContext dbContext,IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<string> AddNewStudentRegistration(StudentRegistrationDto studentRegistrationDto)
        {
            try
            {
                if(studentRegistrationDto == null)
                {
                    throw new ArgumentNullException(nameof(studentRegistrationDto), "Student registration data cannot be null.");
                }
                var student = await _dbContext.StudentRegistration_Tbl.FirstOrDefaultAsync(s => s.Email == studentRegistrationDto.StdEmail);
                if(student != null)
                {
                    return $"Student with  email {studentRegistrationDto.StdEmail} already exists.";
                }
                var newStudent = _mapper.Map<StudentRegistration>(studentRegistrationDto);
                await _dbContext.StudentRegistration_Tbl.AddAsync(newStudent);
                await _dbContext.SaveChangesAsync();
                return "Student registration successful.";
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> DeleteStudentRegistration(int id)
        {
            try
            {
                var student = await _dbContext.StudentRegistration_Tbl.FirstOrDefaultAsync(s => s.Id == id);
                if(student == null)
                {
                    return false;
                }
                _dbContext.StudentRegistration_Tbl.Remove(student);
                await _dbContext.SaveChangesAsync();
               return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<StudentRegistrationDto>> GetAllStudentRegistrationDetails()
        {
            try
            {
                var allStuddents = await _dbContext.StudentRegistration_Tbl.ToListAsync();
                if(allStuddents.Count <= 0 || !allStuddents.Any())
                {
                   return new List<StudentRegistrationDto>();
                }
                var allStudentsDto = _mapper.Map<List<StudentRegistrationDto>>(allStuddents);
                return allStudentsDto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<StudentRegistrationDto> GetStudentRegistrationById(int id)
        {
            try
            {
                var student = await _dbContext.StudentRegistration_Tbl.FirstOrDefaultAsync(s => s.Id == id);
                if (student == null)
                {
                    return null;
                }
                var studentDto = _mapper.Map<StudentRegistrationDto>(student);
                return studentDto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<StudentRegistrationDto> UpdateStudentRegistration(int id, StudentRegistrationDto studentRegistrationDto)
        {
            try
            {
                var student = await _dbContext.StudentRegistration_Tbl.FirstOrDefaultAsync(s => s.Id == id);
                if (student == null)
                {
                    return null;
                }
                // Map updated fields from DTO to entity
                _mapper.Map(studentRegistrationDto, student);
                await _dbContext.SaveChangesAsync();
                return _mapper.Map<StudentRegistrationDto>(student);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }  
        }
    }
}

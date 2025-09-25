using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using SchoolManagementWebApp.DB.Models;
using SchoolManagementWebApp.Dtos.StudentDto;

namespace SchoolManagementWebApp.BL.Utility.Student
{
    public class StudentMappingProfile : Profile
    {
        public StudentMappingProfile()
        {
            CreateMap<StudentRegistrationDto, StudentRegistration>()
          // Name: StdFName + " " + StdLName
          .ForMember(dest => dest.Name,
                     opt => opt.MapFrom(src => src.StdFName + " " + src.StdLName))
          // Other forward mappings (DTO -> Entity)
          .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.StdEmail))
          .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.StdGender))
          .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.StdPhoneNumber))
          .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.StdAddress))
          .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.StdState))
          .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.StdCity))
          .ForMember(dest => dest.GuardianName, opt => opt.MapFrom(src => src.StdGuardianName))
          // now create reverse mapping automatically for all above mappings
          .ReverseMap()
          // Only handle Name -> StdFName/StdLName specially after mapping
          .AfterMap((src, dest) =>
          {
              // src is StudentRegistration (entity), dest is StudentRegistrationDto
              var parts = (src.Name ?? string.Empty)
                          .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

              dest.StdFName = parts.Length > 0 ? parts[0] : string.Empty;
              // If you want last-name to be everything after first (handles middle names)
              dest.StdLName = parts.Length > 1 ? string.Join(' ', parts.Skip(1)) : string.Empty;

              // Note: other properties (StdEmail, StdGender etc.) are already mapped by ReverseMap()
          });
        }
        //  public StudentMappingProfile()
        //  {
        //      CreateMap<StudentRegistrationDto, StudentRegistration>()
        //          .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.StdFName + " " + src.StdLName))
        //          .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.StdEmail))
        //          .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.StdGender))
        //          .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.StdPhoneNumber))
        //          .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.StdAddress))
        //          .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.StdState))
        //          .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.StdCity))
        //          .ForMember(dest => dest.GuardianName, opt => opt.MapFrom(src => src.StdGuardianName))
        //          .ReverseMap();

        //      CreateMap<StudentRegistration, StudentRegistrationDto>()
        //.AfterMap((src, dest) =>
        //{
        //    var parts = src.Name?.Split(' ');
        //    dest.StdFName = parts?[0] ?? string.Empty;
        //    dest.StdLName = (parts != null && parts.Length > 1) ? parts[1] : string.Empty;
        //})
        //     .ForMember(dest => dest.StdEmail, opt => opt.MapFrom(src => src.Email))
        //     .ForMember(dest => dest.StdGender, opt => opt.MapFrom(src => src.Gender))
        //     .ForMember(dest => dest.StdPhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
        //     .ForMember(dest => dest.StdAddress, opt => opt.MapFrom(src => src.Address))
        //     .ForMember(dest => dest.StdState, opt => opt.MapFrom(src => src.State))
        //     .ForMember(dest => dest.StdCity, opt => opt.MapFrom(src => src.City))
        //     .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(src => src.ZipCode))
        //     .ForMember(dest => dest.StdGuardianName, opt => opt.MapFrom(src => src.GuardianName));
        //  }


    }
}

using AutoMapper;
using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>().ReverseMap();
            
            CreateMap<Leave, LeaveDto>()
                .ForMember(
                    dest => dest.EmployeeName,
                    opt => opt.MapFrom(src => src.Employee!.Name)
                );

             CreateMap<LeaveDto, Leave>();
        }
    }
}
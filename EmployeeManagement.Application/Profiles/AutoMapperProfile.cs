using AutoMapper;
using EmployeeManagement.Application.Commands;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Employee, EmployeeDto>();
            CreateMap<CreateEmployeeDto, CreateEmployeeCommand>();
            CreateMap<UpdateEmployeeDto, UpdateEmployeeCommand>();
        }
    }
}

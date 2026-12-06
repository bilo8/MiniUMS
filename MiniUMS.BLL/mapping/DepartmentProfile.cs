using AutoMapper;
using MiniUMS.BLL.Dto;
using MiniUMS.DAL.Models;

namespace MiniUMS.BLL.Mapping;

public class DepartmentProfile : Profile
{
    public DepartmentProfile()
    {
        CreateMap<Department, DepartmentDto>();
        CreateMap<CreateDepartmentDto, Department>();
        CreateMap<UpdateDepartmentDto, Department>();
    }
}
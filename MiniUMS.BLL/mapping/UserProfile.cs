using AutoMapper;
using MiniUMS.BLL.Dto;
using MiniUMS.DAL.Models;

namespace MiniUMS.BLL.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(
                destination => destination.DepartmentName,
                options => options.MapFrom(source =>
                    source.Department == null ? null : source.Department.Name));

        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();
    }
}
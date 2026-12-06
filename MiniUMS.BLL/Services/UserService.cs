using AutoMapper;
using MiniUMS.BLL.Dto;
using MiniUMS.DAL.Models;
using MiniUMS.DAL.Repositories;

namespace MiniUMS.BLL.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return _mapper.Map<List<UserDto>>(users);
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        return user is null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var user = _mapper.Map<User>(dto);

        await _userRepository.AddAsync(user);

        // Reload to include the related Department for DepartmentName.
        var createdUser = await _userRepository.GetByIdAsync(user.UserId);

        return _mapper.Map<UserDto>(createdUser ?? user);
    }

    public async Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
        {
            return null;
        }

        // Map onto the existing entity so its UserId is preserved.
        _mapper.Map(dto, user);

        await _userRepository.UpdateAsync(user);

        var updatedUser = await _userRepository.GetByIdAsync(id);

        return _mapper.Map<UserDto>(updatedUser ?? user);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
        {
            return false;
        }

        await _userRepository.DeleteAsync(user);
        return true;
    }
}
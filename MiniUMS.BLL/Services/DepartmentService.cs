using AutoMapper;
using MiniUMS.BLL.Dto;
using MiniUMS.DAL.Models;
using MiniUMS.DAL.Repositories;

namespace MiniUMS.BLL.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IMapper _mapper;

    public DepartmentService(
        IDepartmentRepository departmentRepository,
        IMapper mapper)
    {
        _departmentRepository = departmentRepository;
        _mapper = mapper;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var departments = await _departmentRepository.GetAllAsync();
        return _mapper.Map<List<DepartmentDto>>(departments);
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);

        return department is null
            ? null
            : _mapper.Map<DepartmentDto>(department);
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
    {
        var department = _mapper.Map<Department>(dto);

        await _departmentRepository.AddAsync(department);

        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task<DepartmentDto?> UpdateAsync(
        int id,
        UpdateDepartmentDto dto)
    {
        var department = await _departmentRepository.GetByIdAsync(id);

        if (department is null)
        {
            return null;
        }

        _mapper.Map(dto, department);
        await _departmentRepository.UpdateAsync(department);

        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);

        if (department is null)
        {
            return false;
        }

        await _departmentRepository.DeleteAsync(department);
        return true;
    }
}
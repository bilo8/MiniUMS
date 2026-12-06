using System.ComponentModel.DataAnnotations;

namespace MiniUMS.BLL.Dto;

public class CreateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
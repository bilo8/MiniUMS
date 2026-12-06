using System.ComponentModel.DataAnnotations;

namespace MiniUMS.BLL.Dto;

public class UpdateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
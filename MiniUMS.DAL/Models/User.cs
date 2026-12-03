using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniUMS.DAL.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Fullname { get; set; }

        [Required]
        [MaxLength(150)]
        public string Email { get; set; }

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

    }
}

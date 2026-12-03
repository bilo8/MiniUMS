using Microsoft.EntityFrameworkCore;
using MiniUMS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniUMS.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<User> Users { get; set; }
    }
}

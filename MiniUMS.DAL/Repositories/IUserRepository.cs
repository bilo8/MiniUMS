using System;
using System.Collections.Generic;
using System.Text;
using MiniUMS.DAL.Models;

namespace MiniUMS.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
    }
}

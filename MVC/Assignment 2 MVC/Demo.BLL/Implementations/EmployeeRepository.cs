using Demo.BLL.Interfaces;
using Demo.DAL.Data;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo.BLL.Implementations
{
    // Renamed from EmployeeReposiory (typo fixed)
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Employee>> GetAllAsync(string name)
            => await _dbSet.Include(e => e.Department)
                            .Where(e => e.Name.ToLower().Contains(name.ToLower()))
                            .ToListAsync();

        public async Task<IEnumerable<Employee>> GetAllWithDepartmentAsync()
            => await _dbSet.Include(e => e.Department).ToListAsync();
    }
}

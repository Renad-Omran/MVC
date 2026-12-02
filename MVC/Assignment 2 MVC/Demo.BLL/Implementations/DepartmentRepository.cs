using Demo.BLL.Interfaces;
using Demo.DAL.Data;
using Demo.DAL.Models;

namespace Demo.BLL.Implementations
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}

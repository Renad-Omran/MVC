using Demo.BLL.Interfaces;

namespace Demo.BLL.Interfaces
{
    public interface IUnitOfWork
    {
        IDepartmentRepository Departments { get; }
        IEmployeeRepository Employees { get; }
        Task<int> SaveChangesAsync();
    }
}

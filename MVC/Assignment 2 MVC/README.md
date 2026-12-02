# 2 - Repository Pattern

Included: IDepartmentRepository, IEmployeeRepository, GenericRepository<T>, DepartmentRepository, EmployeeRepository.

Fixes applied:
- Added missing usings (Microsoft.EntityFrameworkCore, Demo.DAL.Models).
- Renamed EmployeeReposiory to EmployeeRepository. Update the reference in UnitOfWork (folder 3).

Still missing (not in the code provided):
- IGenericRepository<TEntity>
- BaseEntity (Demo.DAL.Models)

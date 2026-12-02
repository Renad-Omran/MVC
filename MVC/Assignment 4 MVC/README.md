# 4 - Services, Result<T>, PaginatedList<T>

Included: IEmployeeService (moved to Demo.BLL.Interfaces), PaginatedList<T>, Result<T>.

Fixes applied:
- IEmployeeService namespace changed from Demo.BLL.Implementations to Demo.BLL.Interfaces.
- Result<T> keeps the "Successeded" spelling on purpose, because DepartmentsController uses it.

Still missing (not in the code provided):
- IDepartmentService and DepartmentService (controller and DI depend on them)
- EmployeeService implementation
- Department model and BaseEntity

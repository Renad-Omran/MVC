# 6 - Configuration, DI, File Upload

Included: ApplicationServiceExtension (DI setup), DocumentSettings (upload/delete), site.css.

Fixes applied:
- DeleteFile now checks filePath instead of fileName.
- Paths use Path.Combine instead of backslashes, so they work on Linux and macOS.
- UploadFile creates the folder with Directory.CreateDirectory if it is missing.

Still missing (not in the code provided):
- DepartmentService (IDepartmentService is registered here, so the app will not run without it)
- EmployeeService (IEmployeeService is registered here)
- Program.cs

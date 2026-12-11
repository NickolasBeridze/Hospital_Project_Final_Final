# Hospital Project

Console hospital management system (C#, .NET 10, Spectre.Console).

```
Hospital_Project.slnx
Hospital_Domain/
  Enums/ Exceptions/ Models/        data types and Exception_Class
  Interfaces/                       IRepository<T>, IPatientRepository, IHistoryRepository, IStaffRepository
Hospital_Infrastructure/
  Repositories/                     JsonRepository<T>, PatientRepository, HistoryRepository, StaffRepository
  Services/                         FileService, DataService (front for the repositories)
  Helpers/                          JsonHelper
Hospital_Application/
  DTOs/                             PatientDto, DoctorDto, AppointmentDto, HistoryDto
  Mappers/                          Mapper (model -> DTO)
  Services/                         AuthService, AppointmentService
Hospital_UI/                        Program, Menus, console helpers
```

Dependencies: Domain <- Infrastructure <- Application <- UI (UI also references Domain and Infrastructure).

Data files are created in the `Data` folder next to the built program.

Default admin login: admin@hospital.com / Admin123

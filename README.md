# Hospital Management System

A full-stack N-tier architecture application built with ASP.NET Core for managing hospitals, departments, and doctors.

## Architecture

The solution follows a clean N-tier architecture pattern with 5 projects:

```
HospitalManagement.sln
├── Business Logic
│   └── HospitalManagement.BLL        # Services and business rules
├── Core
│   └── HospitalManagement.Core       # Entities, interfaces, shared models
├── Data Access
│   └── HospitalManagement.DAL        # DbContext, repositories, EF Core
└── Presentation
    ├── HospitalManagement.API         # RESTful Web API
    └── HospitalManagement.MVC         # ASP.NET Core MVC web application
```

### Layer Responsibilities

| Layer | Project | Responsibility |
|---|---|---|
| Core | `HospitalManagement.Core` | Entities, interfaces |
| Data Access | `HospitalManagement.DAL` | Database context, repositories |
| Business Logic | `HospitalManagement.BLL` | Services, business rules |
| Presentation | `HospitalManagement.API` | REST API endpoints |
| Presentation | `HospitalManagement.MVC` | Web UI with views |

## Features

- **Hospital Management** — Create, read, update, and delete hospitals
- **Department Management** — Manage departments with hospital selection
- **Doctor Management** — Manage doctors with hospital and department selection
- **REST API** — Full API with Swagger documentation
- **MVC Web App** — User-friendly web interface with Bootstrap styling

## Technology Stack

- **Framework**: ASP.NET Core (.NET 8)
- **ORM**: Entity Framework Core
- **Database**: SQL Server
- **Frontend**: Razor Views, Bootstrap 5
- **API Documentation**: Swagger / Swashbuckle
- **IDE**: Visual Studio 2022

## Database Schema

```
Hospital
  ├── Id (PK)
  ├── Name
  ├── Address
  └── Phone

Department
  ├── Id (PK)
  ├── Name
  └── HospitalId (FK → Hospital)

Doctor
  ├── Id (PK)
  ├── FullName
  ├── Specialization
  ├── HospitalId (FK → Hospital)
  └── DepartmentId (FK → Department)
```

## Getting Started

### Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- SQL Server (Express or Developer edition)
- SQL Server Management Studio (SSMS) — optional

### Setup

1. **Clone the repository**
   ```
   git clone <repository-url>
   ```

2. **Open the solution** in Visual Studio 2022
   ```
   HospitalManagement.sln
   ```

3. **Update the connection string** in both `appsettings.json` files (API and MVC):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=HospitalManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

4. **Apply database migrations** via Package Manager Console:
   ```
   Update-Database -Project HospitalManagement.DAL -StartupProject HospitalManagement.API
   ```

5. **Run the MVC project** — set `HospitalManagement.MVC` as the startup project and press `Ctrl+F5`

### Running the API

Set `HospitalManagement.API` as the startup project and run. Swagger UI will be available at:
```
http://localhost:<port>/swagger
```

## API Endpoints

### Hospitals
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/hospitals` | Get all hospitals |
| GET | `/api/hospitals/{id}` | Get hospital by ID |
| POST | `/api/hospitals` | Create a hospital |
| PUT | `/api/hospitals` | Update a hospital |
| DELETE | `/api/hospitals/{id}` | Delete a hospital |

### Departments
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/departments` | Get all departments |
| GET | `/api/departments/{id}` | Get department by ID |
| POST | `/api/departments` | Create a department |
| PUT | `/api/departments` | Update a department |
| DELETE | `/api/departments/{id}` | Delete a department |

### Doctors
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/doctors` | Get all doctors |
| GET | `/api/doctors/{id}` | Get doctor by ID |
| POST | `/api/doctors` | Create a doctor |
| PUT | `/api/doctors` | Update a doctor |
| DELETE | `/api/doctors/{id}` | Delete a doctor |

## Project Structure

```
HospitalManagement.Core
├── Entities
│   ├── Hospital.cs
│   ├── Department.cs
│   └── Doctor.cs
└── Interfaces
    ├── IHospitalService.cs
    ├── IDepartmentService.cs
    └── IDoctorService.cs

HospitalManagement.DAL
├── Context
│   └── AppDbContext.cs
└── Repositories
    ├── HospitalRepository.cs
    ├── DepartmentRepository.cs
    └── DoctorRepository.cs

HospitalManagement.BLL
└── Services
    ├── HospitalService.cs
    ├── DepartmentService.cs
    └── DoctorService.cs

HospitalManagement.API
└── Controllers
    ├── HospitalsController.cs
    ├── DepartmentsController.cs
    └── DoctorsController.cs

HospitalManagement.MVC
├── Controllers
│   ├── HospitalController.cs
│   ├── DepartmentController.cs
│   └── DoctorController.cs
└── Views
    ├── Hospital (Index, Create, Edit, Delete)
    ├── Department (Index, Create, Edit, Delete)
    └── Doctor (Index, Create, Edit, Delete)
```

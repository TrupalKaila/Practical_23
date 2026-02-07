# Practical-23

## Overview
This repository contains a simple employee management API built with ASP.NET Core. It includes:

- **EmployeeAPI**: Web API project with CRUD + overtime endpoints.
- **EmployeeBAL**: Business Access Layer implementing Factory and Abstract Factory patterns for overtime calculation.
- **EmployeeDAL**: Data Access Layer for SQL Server (LocalDb) and an in-memory department lookup.

## Solution Structure
- `EmployeeAPI/` - ASP.NET Core API project.
- `EmployeeBAL/` - Business logic (overtime calculation factories).
- `EmployeeDAL/` - Data access (SQL queries + DTOs + models).

## Database Setup
The API uses SQL Server LocalDb with this connection string:

```
Server=(LocalDb)\MSSQLLocalDb;Database=Practical22;Trusted_Connection=True;
```

### Employee Table
The `Employee` table is expected to exist with an identity primary key and the following fields:

```sql
CREATE TABLE Employee (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeName NVARCHAR(100) NOT NULL,
    EmployeeSalary DECIMAL(18,2) NOT NULL,
    DepartmentId INT NOT NULL,
    EmployeeEmail NVARCHAR(150) NOT NULL,
    EmployeeJoiningDate DATETIME NOT NULL,
    EmployeeStatus NVARCHAR(50) NOT NULL
);
```

> Note: `EmployeeStatus` is set to **Active** on create and updated to **InActive** on soft delete.

### Department Lookup
Departments are stored in-memory inside `DepartmentRepository`:

| DepartmentId | DepartmentName |
|--------------|----------------|
| 1 | IT |
| 2 | Sales |
| 3 | HR |
| 4 | OnSite |

## API Endpoints

### Employee CRUD
**Create Employee**  
`POST /api/employee`
```json
{
  "employeeName": "Alice",
  "employeeSalary": 75000,
  "departmentId": 1,
  "employeeEmail": "alice@example.com",
  "employeeJoiningDate": "2024-01-15T00:00:00"
}
```

**Update Employee**  
`PUT /api/employee`
```json
{
  "employeeId": 1,
  "employeeName": "Alice Updated",
  "employeeSalary": 80000,
  "departmentId": 2,
  "employeeEmail": "alice.updated@example.com",
  "employeeJoiningDate": "2024-01-15T00:00:00",
  "employeeStatus": "Active"
}
```

**Soft Delete (Deactivate)**  
`DELETE /api/employee/{id}`

**Get Employee by Id**  
`GET /api/employee/{id}`

**Get All Employees**  
`GET /api/employee`

### Overtime APIs
Both overtime endpoints require:
```json
{
  "employeeId": 1,
  "hours": 5
}
```

**Factory Pattern**  
`POST /api/employee/overtime/factory`

**Abstract Factory Pattern**  
`POST /api/employee/overtime/abstractfactory`

## Overtime Calculation
Each department has its own overtime pay rate:

- IT: `hours * 200`
- Sales: `hours * 100`
- HR: `hours * 150`
- OnSite: `hours * 120`

### Factory Pattern
Uses a central `DepartmentFactory` to return the correct department calculator based on the department name.

### Abstract Factory Pattern
Departments are grouped by factory:
- **IndoorFactory**: IT, HR
- **OutdoorFactory**: Sales, OnSite

Each factory returns the department-specific calculator.

## How to Run
1. Ensure SQL Server LocalDb is installed.
2. Create the `Employee` table.
3. From the repo root:
   ```bash
   dotnet restore
   dotnet run --project EmployeeAPI
   ```

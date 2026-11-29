# Employee Management API

A simple CRUD API built using C#, ASP.NET Web API and ADO.NET

The project allows users to manage employee records stored in a SQL Server database

## I used
- C#
- ASP.NET Web API (.NET 4.8)
- Microsoft SQL Server
- ADO.NET
- Postman

## Features
- Get all employees
- Get an employee by ID
- Add a new employee
- Update an existing employee
- Delete an employee
- Basic input validation

## Database Setup

1. Open SQL Server Management Studio
2. Run the script located in `SQL/DatabaseSetup.sql`
3. Make sure the connection string in `Web.config` matches your SQL Server name

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Employees` | Get all employees |
| GET | `/api/Employees/{id}` | Get employee by ID |
| POST | `/api/Employees` | Add an employee |
| PUT | `/api/Employees/{id}` | Update an employee |
| DELETE | `/api/Employees/{id}` | Delete an employee |

## Testing

API tested with postman

Postman collection in the `Postman` folder

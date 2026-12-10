# ResolveX – Multi-Company IT Support Management System

ResolveX is a multi-company IT Support Management System developed using ASP.NET Core Web API. It helps organizations manage employee IT complaints, assign technicians, track issues, and monitor support deadlines.

## Technologies Used

- C#
- ASP.NET Core Web API (.NET 10)
- Microsoft SQL Server
- Entity Framework Core (Database First)
- JWT Authentication
- Swagger / OpenAPI

## User Roles

The system supports five roles:

| Role | Description |
|---|---|
| PlatformAdmin | Approves company registrations. |
| CompanyAdmin | Manages company operations, users, tickets, and SLA policies. |
| HR | Creates employees and technicians. |
| Employee | Creates IT complaints and tracks their progress. |
| Technician | Handles assigned complaints and updates their status. |

## Main Features

### Authentication and Security
- JWT-based authentication.
- Role-based authorization.
- Change password functionality.
- Company-level data isolation.

### Company Management
- Company registration.
- Company approval by PlatformAdmin.
- Company profile management.

### User Management
- CompanyAdmin creates HR accounts.
- HR creates Employee and Technician accounts.
- User profile management.

### IT Complaint Management
- Employees can create IT complaints.
- View and update permitted complaint details.
- Automatic technician assignment based on workload.
- Track complaint status and history.
- Add and view comments.

### SLA Management
- Company-specific SLA policies.
- Priority-based response deadlines.
- Resolution deadlines.
- Track SLA-breached complaints.

### Notifications
- Ticket-related notifications.
- Mark notifications as read.

### File Attachments
- Upload and download attachments.
- Supported formats: JPG, JPEG, PNG, PDF.
- Maximum file size: 5 MB.
- Role-based attachment permissions.

### Dashboard
- CompanyAdmin dashboard APIs.
- Company-level dashboard access.

## Database

- Database: SQL Server
- Database Name: ResolveXDB
- ORM: Entity Framework Core
- Approach: Database First

## Project Architecture

- Controllers
- DTOs
- Models
- Services
- Data

## How to Run

### Prerequisites

- Visual Studio
- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio

### Setup Instructions

1. Clone the repository:

   ```bash
   git clone https://github.com/jigneshsuthar74/ResolveX.git
   ```

2. Open the project in Visual Studio.

3. Configure your SQL Server connection string locally.

4. Configure JWT settings locally.

5. Build and run the application.

6. Open Swagger:

   ```text
   http://localhost:5200/swagger
   ```

## Developer

**Jignesh Suthar**

B.Tech Computer Engineering Graduate (2026)

Interested in ASP.NET Core, C#, Web API, SQL Server, and Backend Development.

## Project Status

Backend Development Completed.

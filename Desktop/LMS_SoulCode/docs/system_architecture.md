# LMS System Architecture Documentation

**Project Name:** LMS Soul Code  
**Version:** 2.0  
**Database Schema:** PostgreSQL (8 Core Tables)  
**Framework:** ASP.NET Core 8.0  
**Architecture Pattern:** Layered (Repository, Service, Controller)  
**Authentication:** JWT Bearer Token  
**Last Updated:** March 11, 2026

---

## Table of Contents
1. [System Overview](#system-overview)
2. [New Database Schema](#new-database-schema)
3. [Architecture Diagram](#architecture-diagram)
4. [Technology Stack](#technology-stack)
5. [Project Structure](#project-structure)
6. [Data Flow](#data-flow)
7. [User Roles & Permissions](#user-roles--permissions)
8. [Database Entity Relationships](#database-entity-relationships)
9. [Security Architecture](#security-architecture)
10. [Deployment Architecture](#deployment-architecture)

---

## System Overview

The LMS Soul Code is a comprehensive Learning Management System built on a streamlined, efficient database architecture. Version 2.0 focuses on core LMS functionality with 8 essential database tables that enable user management, course organization, role-based access control, and course enrollment.

### Key Features
- ✅ User Authentication & Authorization with JWT
- ✅ Role-Based Access Control (RBAC)
- ✅ Course Management & Organization
- ✅ User-Course Enrollment/Subscription
- ✅ Category Management
- ✅ Granular Permission Management
- ✅ Multi-user Role Assignment
- ✅ Secure JWT-based API Access

### Architecture Highlights
- **Simplified Schema:** 8 core tables focused on essential functionality
- **RBAC System:** Flexible role-permission mapping
- **Scalable Design:** Junction tables enable N:N relationships
- **Type-Safe:** C# with Entity Framework Core
- **API-Centric:** RESTful API for all operations

---

## New Database Schema

### Overview: 8 Core Tables

The new schema includes 8 essential tables:

```
┌────────────────────────────────────────────────┐
│      SIMPLIFIED LMS DATABASE SCHEMA v2.0       │
├────────────────────────────────────────────────┤
│                                                │
│  Core Tables (8):                              │
│  ├─ USERS (User accounts & credentials)        │
│  ├─ ROLES (Role definitions)                  │
│  ├─ PERMISSIONS (Permission definitions)       │
│  ├─ USERROLES (User-Role assignments)         │
│  ├─ ROLEPERMISSIONS (Role-Permission links)   │
│  ├─ CATEGORIES (Course categories)            │
│  ├─ COURSES (Course information)              │
│  └─ USERCOURSES (User-Course enrollments)     │
│                                                │
└────────────────────────────────────────────────┘
```

### Table 1: USERS

Stores user account information and authentication data.

```sql
CREATE TABLE Users (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  UserName TEXT UNIQUE NOT NULL,
  FirstName TEXT NOT NULL,
  LastName TEXT NOT NULL,
  Mobile TEXT,
  Email TEXT UNIQUE NOT NULL,
  PasswordHash TEXT NOT NULL,
  ResetToken TEXT NULL,
  ResetTokenExpiry TIMESTAMP NULL,
  RefreshToken TEXT NULL,
  RefreshTokenExpiry TIMESTAMP NULL,
  CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

**Indexes:** PK: `Id` | UNIQUE: `UserName`, `Email`

**Purpose:** Central user repository for authentication and authorization

---

### Table 2: ROLES

Stores role definitions used in RBAC system.

```sql
CREATE TABLE Roles (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  Name TEXT UNIQUE NOT NULL
);
```

**Predefined Roles:** `Admin`, `Instructor`, `Student`

---

### Table 3: PERMISSIONS

Stores granular permission definitions for the RBAC system.

```sql
CREATE TABLE Permissions (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  Name TEXT UNIQUE NOT NULL
);
```

**Example Permissions:** `CreateCourse`, `EditCourse`, `DeleteCourse`, `ViewAllUsers`, etc.

---

### Table 4: USERROLES (Junction Table)

Maps users to their assigned roles (N:N relationship).

```sql
CREATE TABLE UserRoles (
  UserId INT NOT NULL,
  RoleId INT NOT NULL,
  PRIMARY KEY (UserId, RoleId),
  FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
  FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE
);
```

**Purpose:** Allows each user to have multiple roles

---

### Table 5: ROLEPERMISSIONS (Junction Table)

Maps roles to their assigned permissions (N:N relationship).

```sql
CREATE TABLE RolePermissions (
  RoleId INT NOT NULL,
  PermissionId INT NOT NULL,
  PRIMARY KEY (RoleId, PermissionId),
  FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE,
  FOREIGN KEY (PermissionId) REFERENCES Permissions(Id) ON DELETE CASCADE
);
```

**Purpose:** Granular permission assignment to roles

---

### Table 6: CATEGORIES

Stores course categories for organization.

```sql
CREATE TABLE Categories (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  CategoryName TEXT UNIQUE NOT NULL
);
```

**Purpose:** Organize courses into logical categories

---

### Table 7: COURSES

Stores comprehensive course information and metadata.

```sql
CREATE TABLE Courses (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  Title TEXT NOT NULL,
  Description TEXT NULL,
  CategoryId INT NOT NULL,
  Instructor TEXT NOT NULL,
  Difficulty TEXT,
  DurationHours INT,
  EnrolledCount INT DEFAULT 0,
  Rating FLOAT DEFAULT 0.0,
  Price DECIMAL(10,2),
  Lectures INT,
  Materials INT NULL,
  Tags TEXT NULL,
  CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  IsActive BOOLEAN DEFAULT TRUE,
  FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE RESTRICT
);
```

**Fields:** Title, Description, CategoryId, Instructor, Difficulty, DurationHours, EnrolledCount, Rating, Price, Lectures, Materials, Tags, CreatedAt, UpdatedAt, IsActive

---

### Table 8: USERCOURSES (Junction Table)

Tracks user course enrollments and subscriptions (N:N relationship).

```sql
CREATE TABLE UserCourses (
  UserId INT NOT NULL,
  CourseId INT NOT NULL,
  SubscribedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  IsActive BOOLEAN DEFAULT TRUE,
  PRIMARY KEY (UserId, CourseId),
  FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
  FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
);
```

**Purpose:** Track which users are enrolled in which courses

---

### Relationship Summary

| Relationship | Type | Cardinality |
|---|---|---|
| User → Roles | N:N via UserRoles | Multiple roles per user |
| Role → Permissions | N:N via RolePermissions | Multiple permissions per role |
| Course → Category | N:1 | One category per course |
| User → Courses | N:N via UserCourses | Multiple courses per user |

---

## Architecture Diagram

```
┌──────────────────────────────────────────────────────────┐
│                   CLIENT LAYER                           │
│       (Web Browser / Mobile App / API Consumer)          │
└────────────────────────┬─────────────────────────────────┘
                         │ HTTP/HTTPS + JWT
                         ▼
┌──────────────────────────────────────────────────────────┐
│              PRESENTATION LAYER (ASP.NET Core)           │
│  ┌────────────────────────────────────────────────────┐  │
│  │            API Controllers                         │  │
│  │  • AuthController                                  │  │
│  │  • CourseController & CategoryController           │  │
│  │  • UserCourseController                            │  │
│  │  • RoleController & PermissionController           │  │
│  │  • UserRoleController                              │  │
│  └────────────────────────────────────────────────────┘  │
│                        │                                  │
├────────────────────────▼────────────────────────────────┤
│              BUSINESS LOGIC LAYER                        │
│  ┌────────────────────────────────────────────────────┐  │
│  │              Services                              │  │
│  │  • AuthService, UserService                        │  │
│  │  • CourseService, CategoryService                  │  │
│  │  • UserCourseService                               │  │
│  │  • RoleService, PermissionService                  │  │
│  │  • UserRoleService                                 │  │
│  └────────────────────────────────────────────────────┘  │
│                        │                                  │
├────────────────────────▼────────────────────────────────┤
│              DATA ACCESS LAYER                           │
│  ┌────────────────────────────────────────────────────┐  │
│  │            Repositories (Data Abstraction)         │  │
│  │  • IUserRepository, IUserRoleRepository            │  │
│  │  • ICourseRepository, ICategoryRepository         │  │
│  │  • IUserCourseRepository                           │  │
│  │  • IRoleRepository, IPermissionRepository          │  │
│  └────────────────────────────────────────────────────┘  │
│                        │                                  │
├────────────────────────▼────────────────────────────────┤
│          ORM LAYER (Entity Framework Core)              │
│  ┌────────────────────────────────────────────────────┐  │
│  │           LmsDbContext                             │  │
│  │  • DbSet for 8 core entities                      │  │
│  │  • Relationship configuration                      │  │
│  │  • Migration management                            │  │
│  └────────────────────────────────────────────────────┘  │
└────────────────────────┬─────────────────────────────────┘
                         │
                         ▼
                ┌────────────────────┐
                │  PostgreSQL DB     │
                │  (8 Tables)        │
                └────────────────────┘
```

---

## Technology Stack

### Backend
| Component | Technology |
|-----------|------------|
| **Framework** | ASP.NET Core 8.0 |
| **Language** | C# 12 |
| **Database** | PostgreSQL 14+ |
| **ORM** | Entity Framework Core 8.0 |
| **Authentication** | JWT Bearer Tokens |
| **Validation** | FluentValidation |
| **Logging** | Serilog |
| **Password Hashing** | BCrypt.Net-Next |

### Database
- **Type:** PostgreSQL Relational Database
- **Port:** 5433
- **Tables:** 8 core entities
- **Driver:** Npgsql

---

## Project Structure

```
LMS_SoulCode/
├── Features/
│   ├── Auth/
│   │   ├── Controllers/
│   │   ├── Models/ (User.cs)
│   │   ├── DTOs/
│   │   ├── Services/
│   │   ├── Repositories/
│   │   └── Validators/
│   │
│   ├── Course/
│   │   ├── Controllers/
│   │   ├── Models/ (Course.cs, Category.cs)
│   │   ├── DTOs/
│   │   ├── Services/
│   │   ├── Repositories/
│   │   └── Validators/
│   │
│   ├── SubscribedCourse/
│   │   ├── Controllers/
│   │   ├── Models/ (UserCourse.cs)
│   │   ├── Services/
│   │   └── Repositories/
│   │
│   ├── UserPermissions/
│   │   ├── Controllers/
│   │   ├── Models/ (Role.cs, Permission.cs, UserRole.cs, RolePermission.cs)
│   │   ├── DTOs/
│   │   ├── Services/
│   │   ├── Repositories/
│   │   └── Validators/
│   │
│   └── Common/
│       ├── ApiResponse.cs
│       ├── Messages.cs
│       └── StatusCodes.cs
│
├── Data/
│   ├── LmsDbContext.cs
│   └── DataSeeder.cs
│
├── Migrations/
│   └── EF Core migrations
│
├── Program.cs
├── appsettings.json
└── LMS_SoulCode.csproj
```

---

## Data Flow

### 1. User Authentication Flow

```
User Login Request
    ↓
POST /api/auth/login {email, password}
    ↓
AuthController.Login()
    ↓
AuthService.LoginAsync()
    • Lookup user by email
    • Validate password hash
    ↓
UserRepository.GetByEmailAsync()
    ↓
PostgreSQL: SELECT * FROM Users WHERE Email = @email
    ↓
Validate BCrypt hash
    ↓
Load User Roles → UserRoles table
    ↓
Generate JWT Token
    • Claims: UserId, Email, Roles
    • Signature: HS256
    • Expiry: 60 minutes
    ↓
Return ApiResponse { Token, RefreshToken, User }
```

### 2. User Role Assignment Flow

```
POST /api/userrole/assign {userId, roleId}
    ↓
UserRoleController.AssignRole()
    ↓
UserRoleService.AssignRoleAsync()
    ✓ Validate user exists
    ✓ Validate role exists
    ↓
UserRoleRepository.AddAsync()
    ↓
PostgreSQL: INSERT INTO UserRoles VALUES (@userId, @roleId)
    ↓
Role now applies to user
→ User gains access to role's permissions
```

### 3. Course Enrollment Flow

```
POST /api/usercourse/subscribe {courseId}
Authorization: Bearer {JWT}
    ↓
UserCourseController.Subscribe()
    • Extract UserId from JWT claims
    ↓
UserCourseService.SubscribeAsync()
    • Verify course exists
    • Check not already enrolled
    ↓
UserCourseRepository.AddAsync()
    ↓
PostgreSQL: INSERT INTO UserCourses (UserId, CourseId, SubscribedAt, IsActive)
    ↓
Success Response
    ↓
User is now enrolled in course
```

### 4. Permission Check Flow

```
API Request with JWT Token
    ↓
Extract UserId & Roles from JWT
    ↓
Load UserRoles → Get all roles for user
    ↓
Load RolePermissions → Get all permissions for those roles
    ↓
Check if required permission exists
    ↓
✓ Permission found → Allow API call (200)
✗ Permission missing → Return 403 Forbidden
```

---

## User Roles & Permissions

### Predefined Roles

**ADMIN** (Full System Access)
- Course Management: Create, Edit, Delete
- Category Management: Full access
- User Management: Full access
- Role & Permission Management: Full access

**INSTRUCTOR** (Content Creator)
- Course Management: Create, Edit (own courses)
- Category Management: View only
- User Management: None
- Course Enrollment: View own course enrollments

**STUDENT** (Learner)
- Course Management: View only
- Category Management: View only
- Course Enrollment: Subscribe, View own enrollments

### Permission Granularity

Custom permissions can be created and mapped to roles:

```sql
-- Create custom permission
INSERT INTO Permissions (Name) VALUES ('ExportReports');

-- Grant to role
INSERT INTO RolePermissions (RoleId, PermissionId) VALUES (1, 25);
```

---

## Database Entity Relationships

### ER Diagram Overview

```
Users (1) ──→ (N) UserRoles (N) ──→ (1) Roles (1) ──→ (N) RolePermissions
                                                          │
                                                          └──→ (1) Permissions

Categories (1) ──→ (N) Courses (N) ──→ UserCourses ──→ (N) Users
```

---

## Security Architecture

### Authentication

**JWT Bearer Token Flow:**
```
Credentials → Validate → Create JWT → Return Token
Token Claims: UserId, Email, Roles
Expiry: 60 minutes
Signature: HS256
```

### Authorization

**Role-Based Access Control:**
```
Request → Extract Roles → Load Permissions → Allow/Deny
```

### Password Security

- **Hashing:** BCrypt.Net-Next (12 salt rounds)
- **Storage:** Only hashed passwords in database
- **Validation:** Never store plaintext passwords

---

## Deployment Architecture

### Development
```
Local Machine
├─ Visual Studio Code
├─ .NET 8.0 CLI
├─ PostgreSQL (localhost:5433)
└─ Hot Reload Mode
```

### Production
```
Cloud Environment
├─ Load Balancer
├─ Multiple ASP.NET Core Instances
├─ PostgreSQL Primary + Replicas
├─ CloudWatch Logging
└─ Auto-scaling
```

---

## API Examples

### User Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@lms.com",
  "password": "Password@123"
}
```

### Subscribe to Course
```http
POST /api/usercourse/subscribe
Authorization: Bearer {jwt_token}
Content-Type: application/json

{
  "courseId": 5
}
```

### Assign Role to User
```http
POST /api/userrole/assign
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "userId": 3,
  "roleId": 2
}
```

---

## Performance Optimization

### Database
- Indexes on foreign keys
- Indexes on frequently queried fields (Email, UserId)
- Composite indexes on junction tables

### Application
- EF Core eager loading (`.Include()`)
- Pagination (20 items/page default)
- Response compression (Gzip)

### Caching
- In-memory cache for static data
- 1-hour cache duration
- Invalidation on updates

---

## Monitoring & Logging

### Log Levels
- **Critical:** System failures
- **Error:** Operation failures
- **Warning:** Unexpected conditions
- **Information:** Application flow
- **Debug:** Diagnostic details

### Log Destinations
- **Development:** Console + File (`/Logs/`)
- **Production:** CloudWatch, Application Insights

---

## System Capacity

| Metric | Capacity |
|--------|----------|
| Users | 100,000+ |
| Courses | 10,000+ |
| Concurrent Users | 1,000+ |
| Enrollments | 1,000,000+ |

---

## Future Enhancements

1. CourseVideos Module
2. Certificate Generation
3. Progress Tracking
4. Discussion Forums
5. Advanced Analytics
6. Payment Integration
7. Notifications System
8. Two-Factor Authentication
9. API Rate Limiting
10. Full-Text Search

---

**Document Version:** 2.0  
**Last Updated:** March 11, 2026  
**Maintained By:** LMS Development Team  
**Schema Status:** Current (8 Core Tables)  
**Stability:** Production Ready ✅

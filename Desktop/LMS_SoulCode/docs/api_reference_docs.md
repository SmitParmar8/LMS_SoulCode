# LMS API Reference Documentation

**Base URL:** `http://localhost:5209/api`  
**API Version:** v2.0  
**Database:** PostgreSQL (8 Core Tables)  
**Authentication:** JWT Bearer Token  
**Content-Type:** application/json

---

## Table of Contents

1. [Authentication APIs](#authentication-apis)
2. [User Management APIs](#user-management-apis)
3. [Course APIs](#course-apis)
4. [Category APIs](#category-apis)
5. [Course Enrollment APIs](#course-enrollment-apis)
6. [Role Management APIs](#role-management-apis)
7. [Permission Management APIs](#permission-management-apis)
8. [User Role Assignment APIs](#user-role-assignment-apis)

---

## Authentication APIs

### Base Path: `/api/auth`

#### 1. Login
- **Endpoint:** `POST /login`
- **Auth Required:** ❌ No
- **Description:** Authenticate user with email and password

**Request:**
```json
{
  "email": "student@lms.com",
  "password": "Password@123"
}
```

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "eyJhbGciOiJIUzI1NiIs...",
    "expiryMinutes": 60,
    "user": {
      "id": 3,
      "userName": "student1",
      "email": "student@lms.com",
      "roles": ["Student"]
    }
  }
}
```

**Response (Error - 401):**
```json
{
  "code": 401,
  "message": "Invalid email or password"
}
```

---

#### 2. Register
- **Endpoint:** `POST /register`
- **Auth Required:** ❌ No
- **Description:** Create new user account

**Request:**
```json
{
  "userName": "newstudent",
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@email.com",
  "mobile": "9876543210",
  "password": "Password@123",
  "confirmPassword": "Password@123"
}
```

**Response (Success - 201):**
```json
{
  "code": 201,
  "message": "User registered successfully",
  "data": {
    "userId": 4,
    "userName": "newstudent",
    "email": "john@email.com"
  }
}
```

**Validation Requirements:**
- Email must be unique
- UserName must be unique
- Password: Min 8 chars, must contain uppercase, lowercase, number, special char
- Mobile: 10-15 digits

---

#### 3. Forgot Password
- **Endpoint:** `POST /forgot-password`
- **Auth Required:** ❌ No
- **Description:** Request password reset token

**Request:**
```json
{
  "email": "student@lms.com"
}
```

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Password reset link sent to email"
}
```

---

#### 4. Reset Password
- **Endpoint:** `POST /reset-password`
- **Auth Required:** ❌ No
- **Description:** Reset password using token from email

**Request:**
```json
{
  "token": "reset_token_value",
  "newPassword": "NewPassword@123",
  "confirmPassword": "NewPassword@123"
}
```

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Password reset successfully"
}
```

---

## User Management APIs

### Base Path: `/api/user`

#### 1. Get All Users
- **Endpoint:** `GET /userlist`
- **Auth Required:** ❌ No
- **Description:** Retrieve list of all users

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Users retrieved successfully",
  "data": [
    {
      "id": 1,
      "userName": "admin",
      "firstName": "Admin",
      "lastName": "User",
      "email": "admin@lms.com",
      "mobile": "9999999999",
      "createdAt": "2026-03-09T15:18:27.000Z"
    },
    {
      "id": 2,
      "userName": "instructor1",
      "firstName": "Jane",
      "lastName": "Smith",
      "email": "instructor@lms.com",
      "mobile": "8888888888",
      "createdAt": "2026-03-09T15:18:27.000Z"
    }
  ]
}
```

---

#### 2. Get User by ID
- **Endpoint:** `GET /{userId}`
- **Auth Required:** ✅ Yes (JWT)
- **Description:** Retrieve specific user details

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "User retrieved successfully",
  "data": {
    "id": 3,
    "userName": "student1",
    "firstName": "John",
    "lastName": "Doe",
    "email": "student@lms.com",
    "mobile": "9876543210",
    "createdAt": "2026-03-09T15:18:27.000Z"
  }
}
```

---

## Course APIs

### Base Path: `/api/course`

#### 1. Get All Courses
- **Endpoint:** `GET /list`
- **Auth Required:** ❌ No
- **Query Parameters:** 
  - `pageNumber` (optional, default: 1)
  - `pageSize` (optional, default: 20)
  - `categoryId` (optional, filter by category)
- **Description:** Retrieve all courses with pagination

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Courses retrieved successfully",
  "data": [
    {
      "id": 1,
      "title": "C# Basics",
      "description": "Learn C# programming from scratch",
      "categoryId": 1,
      "categoryName": "Programming",
      "instructor": "John Smith",
      "difficulty": "Beginner",
      "durationHours": 20,
      "enrolledCount": 150,
      "rating": 4.5,
      "price": 29.99,
      "lectures": 30,
      "materials": 5,
      "tags": "csharp,dotnet,programming",
      "isActive": true,
      "createdAt": "2026-03-01T10:00:00.000Z"
    }
  ]
}
```

---

#### 2. Get Course by ID
- **Endpoint:** `GET /{courseId}`
- **Auth Required:** ❌ No
- **Description:** Get detailed course information

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Course retrieved successfully",
  "data": {
    "id": 1,
    "title": "C# Basics",
    "description": "Comprehensive C# programming course",
    "categoryId": 1,
    "categoryName": "Programming",
    "instructor": "John Smith",
    "difficulty": "Beginner",
    "durationHours": 20,
    "enrolledCount": 150,
    "rating": 4.5,
    "price": 29.99,
    "lectures": 30,
    "materials": 5,
    "tags": "csharp,dotnet",
    "isActive": true,
    "createdAt": "2026-03-01T10:00:00.000Z",
    "updatedAt": "2026-03-10T15:30:00.000Z"
  }
}
```

---

#### 3. Create Course
- **Endpoint:** `POST /create`
- **Auth Required:** ✅ Yes (Instructor/Admin)
- **Required Permission:** `CreateCourse`
- **Description:** Create a new course

**Request:**
```json
{
  "title": "Python Advanced",
  "description": "Advanced Python programming techniques",
  "categoryId": 1,
  "instructor": "Jane Doe",
  "difficulty": "Advanced",
  "durationHours": 40,
  "price": 49.99,
  "lectures": 50,
  "materials": 10,
  "tags": "python,advanced,oop"
}
```

**Response (Success - 201):**
```json
{
  "code": 201,
  "message": "Course created successfully",
  "data": {
    "id": 5,
    "title": "Python Advanced",
    "message": "Course created with ID: 5"
  }
}
```

---

#### 4. Update Course
- **Endpoint:** `PUT /{courseId}`
- **Auth Required:** ✅ Yes (Instructor/Admin)
- **Required Permission:** `EditCourse`
- **Description:** Update course details

**Request:**
```json
{
  "title": "Python Advanced (Updated)",
  "description": "Updated description",
  "price": 59.99
}
```

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Course updated successfully"
}
```

---

#### 5. Delete Course
- **Endpoint:** `DELETE /{courseId}`
- **Auth Required:** ✅ Yes (Admin only)
- **Required Permission:** `DeleteCourse`
- **Description:** Delete a course

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Course deleted successfully"
}
```

---

## Category APIs

### Base Path: `/api/category`

#### 1. Get All Categories
- **Endpoint:** `GET /list`
- **Auth Required:** ❌ No
- **Description:** Retrieve all course categories

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Categories retrieved successfully",
  "data": [
    {
      "id": 1,
      "categoryName": "Programming"
    },
    {
      "id": 2,
      "categoryName": "Business"
    },
    {
      "id": 3,
      "categoryName": "Design"
    }
  ]
}
```

---

#### 2. Create Category
- **Endpoint:** `POST /create`
- **Auth Required:** ✅ Yes (Admin only)
- **Description:** Create new category

**Request:**
```json
{
  "categoryName": "Data Science"
}
```

**Response (Success - 201):**
```json
{
  "code": 201,
  "message": "Category created successfully",
  "data": {
    "id": 4,
    "categoryName": "Data Science"
  }
}
```

---

## Course Enrollment APIs

### Base Path: `/api/usercourse`

#### 1. Subscribe to Course
- **Endpoint:** `POST /subscribe`
- **Auth Required:** ✅ Yes (JWT)
- **Description:** Enroll user in a course

**Request:**
```json
{
  "courseId": 5
}
```

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Subscribed to course successfully",
  "data": {
    "userId": 3,
    "courseId": 5,
    "subscribedAt": "2026-03-11T10:30:00.000Z",
    "isActive": true
  }
}
```

**Error (409 - Already enrolled):**
```json
{
  "code": 409,
  "message": "User is already enrolled in this course"
}
```

---

#### 2. Unsubscribe from Course
- **Endpoint:** `DELETE /{courseId}`
- **Auth Required:** ✅ Yes (JWT)
- **Description:** Remove user from course

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Unsubscribed from course successfully"
}
```

---

#### 3. Get User's Enrolled Courses
- **Endpoint:** `GET /my-courses`
- **Auth Required:** ✅ Yes (JWT)
- **Description:** Get list of courses user is enrolled in

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Enrolled courses retrieved successfully",
  "data": [
    {
      "id": 1,
      "title": "C# Basics",
      "categoryName": "Programming",
      "instructor": "John Smith",
      "enrolledCount": 150,
      "rating": 4.5,
      "price": 29.99,
      "subscribedAt": "2026-02-15T08:00:00.000Z"
    }
  ]
}
```

---

#### 4. Check Enrollment Status
- **Endpoint:** `GET /is-enrolled/{courseId}`
- **Auth Required:** ✅ Yes (JWT)
- **Description:** Check if user is enrolled in specific course

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Enrollment status retrieved",
  "data": {
    "isEnrolled": true,
    "subscribedAt": "2026-02-15T08:00:00.000Z"
  }
}
```

---

## Role Management APIs

### Base Path: `/api/role`

#### 1. Get All Roles
- **Endpoint:** `GET /list`
- **Auth Required:** ✅ Yes (Admin)
- **Description:** Retrieve all roles

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Roles retrieved successfully",
  "data": [
    {
      "id": 1,
      "name": "Admin"
    },
    {
      "id": 2,
      "name": "Instructor"
    },
    {
      "id": 3,
      "name": "Student"
    }
  ]
}
```

---

#### 2. Create Role
- **Endpoint:** `POST /create`
- **Auth Required:** ✅ Yes (Admin only)
- **Description:** Create new role

**Request:**
```json
{
  "name": "Manager"
}
```

**Response (Success - 201):**
```json
{
  "code": 201,
  "message": "Role created successfully",
  "data": {
    "id": 4,
    "name": "Manager"
  }
}
```

---

## Permission Management APIs

### Base Path: `/api/permission`

#### 1. Get All Permissions
- **Endpoint:** `GET /list`
- **Auth Required:** ✅ Yes (Admin)
- **Description:** Retrieve all permissions

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Permissions retrieved successfully",
  "data": [
    {
      "id": 1,
      "name": "CreateCourse"
    },
    {
      "id": 2,
      "name": "EditCourse"
    },
    {
      "id": 3,
      "name": "DeleteCourse"
    },
    {
      "id": 4,
      "name": "ViewAllUsers"
    },
    {
      "id": 5,
      "name": "ManageRoles"
    },
    {
      "id": 6,
      "name": "SubscribeCourse"
    }
  ]
}
```

---

#### 2. Create Permission
- **Endpoint:** `POST /create`
- **Auth Required:** ✅ Yes (Admin only)
- **Description:** Create new permission

**Request:**
```json
{
  "name": "ExportReports"
}
```

**Response (Success - 201):**
```json
{
  "code": 201,
  "message": "Permission created successfully",
  "data": {
    "id": 7,
    "name": "ExportReports"
  }
}
```

---

## User Role Assignment APIs

### Base Path: `/api/userrole`

#### 1. Assign Role to User
- **Endpoint:** `POST /assign`
- **Auth Required:** ✅ Yes (Admin only)
- **Description:** Assign role to user

**Request:**
```json
{
  "userId": 3,
  "roleId": 2
}
```

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Role assigned successfully",
  "data": {
    "userId": 3,
    "roleId": 2,
    "message": "User is now an Instructor"
  }
}
```

**Error (409 - Already assigned):**
```json
{
  "code": 409,
  "message": "User already has this role"
}
```

---

#### 2. Remove Role from User
- **Endpoint:** `DELETE /{userId}/{roleId}`
- **Auth Required:** ✅ Yes (Admin only)
- **Description:** Remove role from user

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "Role removed successfully"
}
```

---

#### 3. Get User's Roles
- **Endpoint:** `GET /user/{userId}`
- **Auth Required:** ✅ Yes (Admin)
- **Description:** Get all roles assigned to user

**Response (Success - 200):**
```json
{
  "code": 200,
  "message": "User roles retrieved successfully",
  "data": [
    {
      "roleId": 2,
      "roleName": "Instructor"
    },
    {
      "roleId": 3,
      "roleName": "Student"
    }
  ]
}
```

---

## Error Handling

### Common HTTP Status Codes

| Code | Meaning |
|------|---------|
| 200 | OK - Request successful |
| 201 | Created - Resource created |
| 204 | No Content - Request successful, no response body |
| 400 | Bad Request - Invalid input data |
| 401 | Unauthorized - Missing/invalid JWT token |
| 403 | Forbidden - Insufficient permissions |
| 404 | Not Found - Resource not found |
| 409 | Conflict - Resource already exists |
| 500 | Internal Server Error - Server error |

### Error Response Format

```json
{
  "code": 400,
  "message": "Validation error",
  "errors": [
    {
      "field": "email",
      "message": "Email is required"
    },
    {
      "field": "password",
      "message": "Password must be at least 8 characters"
    }
  ]
}
```

---

## Authentication Header

All protected endpoints require JWT token in Authorization header:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## Pagination

List endpoints support pagination with query parameters:

```http
GET /api/course/list?pageNumber=1&pageSize=20
```

**Response:**
```json
{
  "code": 200,
  "message": "Data retrieved",
  "data": [...],
  "pagination": {
    "pageNumber": 1,
    "pageSize": 20,
    "totalPages": 5,
    "totalRecords": 100
  }
}
```

---

## Rate Limiting

Currently no rate limiting implemented. Consider adding for production:
- 100 requests per minute for anonymous users
- 1000 requests per minute for authenticated users

---

**API Version:** 2.0  
**Last Updated:** March 11, 2026  
**Schema Version:** 8 Core Tables  
**Status:** Production Ready ✅

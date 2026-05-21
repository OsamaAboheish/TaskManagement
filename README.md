# Project & Task Management API

## 📌 Overview

This is a simple **Project & Task Management REST API** built using ASP.NET Core Web API.  
The system allows authenticated users to manage projects and tasks within those projects.

The project is designed following **Clean Architecture principles** to ensure scalability, maintainability, and separation of concerns.

---

## 🎯 Features

### 🔐 Authentication
- User Registration
- User Login
- JWT Token Authentication

### 📁 Projects Module
- Create Project
- Get All Projects
- Get Project By Id
- Update Project
- Delete Project

### 📌 Tasks Module
- Create Task
- Update Task Status
- Get Tasks By Project
- Delete Task

---

## 🧱 Architecture

The solution follows **Clean Architecture** and is divided into the following layers:

### 1. API Layer
- ASP.NET Core Web API Controllers
- Handles HTTP requests & responses
- JWT Authentication setup
- Dependency Injection configuration

### 2. Application Layer
- Business logic (Use Cases)
- DTOs (Data Transfer Objects)
- Interfaces
- Validation rules
- Service contracts

### 3. Domain Layer
- Core Entities:
  - Project
  - Task
- Business rules
- No external dependencies

### 4. Infrastructure Layer
- Entity Framework Core implementation
- Database context
- Repository implementations
- External services (JWT, etc.)

### 5. Tests Layer (Optional if implemented)
- Unit Tests
- Integration Tests
- Testing Application & Domain logic

---

## 🛠 Tech Stack

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Clean Architecture

---

## 📦 Database Models

### Project
- Id
- Name
- Description
- CreatedAt

### Task
- Id
- Title
- Description
- Status
- DueDate
- Priority
- ProjectId

---

## 🚀 How to Run the Project

### 1. Clone Repository
```bash
git clone <repo-url>
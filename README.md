# Personal Task Manager (ASP.NET Core MVC)

A simple personal task management web application built as a practice project to practice ASP.NET Core MVC and Entity Framework Core with SQL Server and learn Identity authentication and role-based authorization..

This project allows users to manage their own tasks and categories, while providing an admin view for moderation.

---

## 🚀 Features

### 👤 User Features
- Register and log in using ASP.NET Core Identity
- Create, edit, and delete personal to-do tasks
- Assign tasks to custom categories
- Create personal categories for organization
- Soft delete tasks (Recycle Bin system)
- Restore deleted tasks
- Permanently delete tasks from Recycle Bin
- Sidebar navigation for quick access to categories and task views

### 🛠 Admin Features
- Admin role-based access control
- View all users’ tasks across the system
- Moderation capability for managing content

---

## 🗑 Recycle Bin System
- Tasks are not immediately deleted from the database
- Soft-deleted tasks are moved to a Recycle Bin view
- Users can:
  - Restore tasks
  - Permanently delete tasks

---

## 🧱 Built With

- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server
- C#
- Razor Views

---

## 📚 What I Learned

This project was built as a learning exercise and helped me understand:

- ASP.NET Core Identity authentication system
- Role-based authorization (User vs Admin)
- MVC architecture and separation of concerns
- Entity Framework Core relationships and queries
- Working with ViewModels
- Partial Views for reusable UI components (sidebar navigation)
- ViewComponents (for dynamic UI sections)
- Soft delete patterns (Recycle Bin implementation)
- Passing data between controllers and views effectively

---

## 🧭 UI Structure

- Sidebar navigation for:
  - Categories
  - Task lists
  - Add new category button
- Main task views (Index, Details, Create, Edit)
- Recycle Bin section for deleted tasks

---

## ⚙️ Setup Instructions

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/PersonalTaskManager.git

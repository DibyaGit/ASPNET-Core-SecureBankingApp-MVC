# 🏦 Secure Online Banking Application

> Enterprise-grade ASP.NET Core MVC banking prototype focused on **Security, Logging, and Exception Handling** using Custom MVC Filters.

---

## ✨ Features

* 🔐 **Authentication Filter (`AuthFilter`)**

  * Validates user session before accessing protected routes.

* 🛡️ **Role-Based Authorization (`RoleAuthFilter`)**

  * Restricts sensitive pages to authorized roles like `Admin`.

* 📋 **Activity Logging (`LogActionFilter`)**

  * Tracks user actions, timestamps, and accessed routes.

* ⚠️ **Global Exception Handling (`GlobalExceptionFilter`)**

  * Handles unexpected crashes gracefully with a custom error page.

---

## 🛠️ Tech Stack

| Technology            | Usage              |
| --------------------- | ------------------ |
| ASP.NET Core 8 MVC    | Backend Framework  |
| C#                    | Application Logic  |
| Razor Views (.cshtml) | Frontend Rendering |
| HTML5 / CSS3          | UI Design          |
| HTTP Session          | State Management   |

---

## 📂 Project Structure

```text
📦 OnlineBankingApp
 ┣ 📂 Controllers
 ┃ ┗ 📜 AccountController.cs
 ┣ 📂 Filters
 ┃ ┣ 📜 AuthFilter.cs
 ┃ ┣ 📜 RoleAuthFilter.cs
 ┃ ┣ 📜 LogActionFilter.cs
 ┃ ┗ 📜 GlobalExceptionFilter.cs
 ┣ 📂 Models
 ┃ ┗ 📜 Account.cs
 ┣ 📂 Views
 ┃ ┣ 📂 Account
 ┃ ┃ ┣ 📜 Index.cshtml
 ┃ ┃ ┣ 📜 Login.cshtml
 ┃ ┃ ┗ 📜 AccessDenied.cshtml
 ┃ ┗ 📂 Shared
 ┃   ┗ 📜 CustomError.cshtml
 ┗ 📜 Program.cs
```

---

## 🚀 Getting Started

### Prerequisites

* .NET 8 SDK
* Visual Studio 2022 / VS Code

### Run Locally

```bash
git clone https://github.com/yourusername/SecureBankingApp-MVC.git
cd SecureBankingApp-MVC
dotnet run
```

---

## 🧪 Test Credentials

| Role     | Username |
| -------- | -------- |
| Admin    | Alice    |
| Customer | Bob      |

---

## 🔍 Security Highlights

✔ Session-Based Authentication
✔ Role-Based Access Control
✔ Centralized Logging
✔ Global Exception Management
✔ Clean Separation of Concerns

---

## 📸 Application Flow

```text
User Request
     ↓
 AuthFilter
     ↓
RoleAuthFilter
     ↓
Controller Action
     ↓
LogActionFilter
     ↓
 Response Sent
```

---

## 📌 Purpose

This project demonstrates:

* Advanced ASP.NET Core MVC Architecture
* Custom Filter Implementation
* Secure Web Application Design
* Clean Separation of Cross-Cutting Concerns

---


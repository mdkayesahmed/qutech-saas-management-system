# 🚀 QuTech — SaaS Subscription Management System

A full-stack web application designed to streamline the administration of Software-as-a-Service (SaaS) subscriptions, customer accounts, pricing plans, billing and software modules.

Built using ASP.NET Core MVC, the application demonstrates practical implementation of object-oriented programming, relational database design, secure authentication and modern web application development.

## 📌 Project Overview

Managing multiple customers, subscription plans, software modules and invoices can become increasingly complex as a SaaS business grows.

QuTech addresses this challenge by providing a centralised administration platform where authorised administrators can manage customers, monitor subscriptions, configure pricing plans and maintain billing records through a unified web interface.

## ✨ Key Features

### 👥 Customer Management

- Create, view, update and delete customer records.
- Manage customer contact and business information.
- Maintain customer billing profiles.
- View associated subscriptions.

### 📦 Subscription Management

- Create and manage customer subscriptions.
- Assign subscription plans to customers.
- Manage subscription status and user limits.
- Configure subscription discounts.
- Associate multiple software modules with subscriptions.

### 💳 Subscription Plans and Billing

- Manage subscription pricing plans.
- Configure per-user pricing.
- Manage invoices and billing information.
- Maintain unique invoice identifiers.

### 🔐 Authentication and Security

- Secure administrator authentication using ASP.NET Core Identity.
- Role-based access control.
- Password validation policies.
- Account lockout protection.
- Anti-forgery token validation.
- Server-side model validation.
- Protected administrative routes.

### 📊 Administration and Reporting

- Centralised administration dashboard.
- Customer and subscription monitoring.
- Billing and invoice management.
- Audit logging of administrative operations.

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core | Object-relational mapping |
| SQLite | Relational database |
| ASP.NET Core Identity | Authentication and authorisation |
| Razor | Dynamic server-side views |
| HTML5 | Web page structure |
| CSS3 | User interface styling |
| Bootstrap | Responsive interface components |
| JavaScript | Client-side functionality |
| LINQ | Database queries and data manipulation |
| Git & GitHub | Version control |

## 🏗️ System Architecture

The application follows the Model-View-Controller (MVC) architectural pattern.

```text
User / Web Browser
        |
        v
ASP.NET Core Routing
        |
        v
Controller
        |
        v
Model / Business Logic
        |
        v
Entity Framework Core
        |
        v
SQLite Database
```

### Model

Responsible for application entities, data validation, database relationships and business data.

### View

Responsible for presenting application data through Razor views, HTML forms, Bootstrap components and Tag Helpers.

### Controller

Responsible for handling HTTP requests, validating submitted data, executing database operations and returning appropriate responses.

## 🗄️ Database Design

The application demonstrates several relational database concepts:

| Relationship | Implementation |
|---|---|
| One-to-One | Customer and BillingProfile |
| One-to-Many | Customer and Subscription |
| One-to-Many | SubscriptionPlan and Subscription |
| One-to-Many | Subscription and Invoice |
| Many-to-Many | Subscription and Module |
| Inheritance | Person, Customer and Administrator |

Database relationships are configured using Entity Framework Core, Data Annotations and Fluent API.

The database design also incorporates:

- Primary and foreign keys.
- Navigation properties.
- Unique indexes.
- Referential integrity.
- Restricted and cascading deletion behaviours.
- Database seeding.

## 📁 Project Structure

```text
QuTech/
├── Controllers/
│   ├── AccountController.cs
│   ├── CustomersController.cs
│   ├── SubscriptionsController.cs
│   ├── PlansController.cs
│   ├── ModulesController.cs
│   ├── BillingController.cs
│   ├── DashboardController.cs
│   └── AuditLogsController.cs
│
├── Models/
│   ├── Person.cs
│   ├── Customer.cs
│   ├── Administrator.cs
│   ├── ApplicationUser.cs
│   ├── BillingProfile.cs
│   ├── Subscription.cs
│   ├── SubscriptionPlan.cs
│   ├── SubscriptionModule.cs
│   ├── Module.cs
│   ├── Invoice.cs
│   └── AuditLog.cs
│
├── Data/
│   └── QuTechDbContext.cs
│
├── ViewModels/
│   └── LoginViewModel.cs
│
├── Views/
├── wwwroot/
├── appsettings.json
├── Program.cs
└── README.md
```

## ⚙️ Getting Started

### Prerequisites

Before running the application, ensure the following are installed:

- A compatible .NET SDK
- Visual Studio, Visual Studio Code or another compatible IDE
- Git

### Installation

Clone the repository:

```bash
git clone https://github.com/mdkayesahmed/qutech-saas-management-system.git
```

Navigate to the repository:

```bash
cd qutech-saas-management-system
```

Navigate to the directory containing the project's `.csproj` file, if necessary.

Restore the project dependencies:

```bash
dotnet restore
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

Open the local application URL displayed in the terminal.

Configure any required database connection settings and administrator credentials before accessing the administrative features.

## 📸 Application Screenshots

Screenshots can be added to demonstrate the following application features:

- Administrator login
- Administration dashboard
- Customer management
- Subscription management
- Subscription plans
- Software module management
- Invoice management
- Audit logs

## 🧠 Skills Demonstrated

This project demonstrates practical knowledge of:

- Full-stack web application development
- Model-View-Controller architecture
- Object-oriented programming
- Relational database modelling
- CRUD operations
- Dependency injection
- Asynchronous programming using async and await
- LINQ and lambda expressions
- Entity Framework Core
- Razor syntax and Tag Helpers
- Model binding and data validation
- Authentication and role-based authorisation
- Exception handling
- Secure application development
- Version control

## 🔮 Future Improvements

Potential future enhancements include:

- Online payment gateway integration
- Automated recurring billing
- Email notifications
- Customer self-service portal
- Advanced analytics and reporting
- RESTful API integration
- Automated unit and integration testing
- Docker containerisation
- Cloud deployment using Microsoft Azure or AWS

## 🎓 Academic Context

This project was developed as part of the NIT3112 Advanced Web Application Development unit within the Bachelor of Information Technology program at Victoria University, Sydney.

The project applies theoretical software development concepts to a practical SaaS administration system.

## 👨‍💻 Developer

**Md. Kayes Ahmed**

Bachelor of Information Technology  
Major in Web and Mobile Application Development  
Victoria University, Sydney, Australia



---

⭐ Developed to demonstrate practical full-stack development, secure application architecture and database-driven web solutions.

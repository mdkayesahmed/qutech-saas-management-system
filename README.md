# QuTech – SaaS Subscription Management System


## Project Overview

QuTech is a web-based SaaS (Software as a Service) subscription management system developed using ASP.NET Core MVC and C#.

The project demonstrates how a business can organise customer information, subscription plans, invoices, and administrative activities through a centralised web application.

This application was developed as part of Lab Assessment 2.

## Technologies Used

* C#
* ASP.NET Core MVC
* .NET 10
* HTML and CSS
* Bootstrap
* Razor Views
* Visual Studio

## Features

### 1. Home Page

A welcome page introducing QuTech and providing navigation to the dashboard and subscription plans.

### 2. Admin Dashboard

Displays an overview of the platform, including:

* Total customers
* Active subscriptions
* Monthly revenue
* Pending invoices
* Recent subscription activities

### 3. Subscription Plans

Displays four available subscription plans:

| Plan       | Monthly Price per User |
| ---------- | ---------------------- |
| Startup    | $10                    |
| Standard   | $20                    |
| Premium    | $30                    |
| Enterprise | $40                    |

### 4. Customer Management

Displays customer information, including names, business details, email addresses, phone numbers, and registration dates.

### 5. Subscription Management

Displays customer subscriptions, including selected plans, number of users, monthly costs, start dates, and subscription status.

### 6. Billing and Invoices

Displays invoice records with payment amounts, issue dates, due dates, and payment statuses.

### 7. Administrative Audit Logs

Displays sample administrative activities, including customer registration, subscription updates, and invoice generation.

## Project Architecture

The application follows the Model-View-Controller (MVC) architecture.

**Model:** Defines the application's data structures and relationships.

**View:** Displays information to users through Razor pages.

**Controller:** Handles incoming requests, prepares data, and returns the appropriate views.

### Main Models

* Person
* Customer
* Administrator
* SubscriptionPlan
* Subscription
* Invoice
* BillingProfile
* Module
* SubscriptionModule
* AuditLog

## Entity Relationship Diagram

The project includes an ER diagram illustrating the proposed data structure.

The design demonstrates:

* Inheritance
* One-to-one relationships
* One-to-many relationships
* Many-to-many relationships

## How to Run the Project

1. Clone or download this repository.
2. Open the solution in Visual Studio.
3. Ensure the .NET 10 SDK is installed.
4. Restore the project dependencies.
5. Build the solution.
6. Press **Ctrl + F5** to run the application.
7. Use the navigation bar to explore the available pages.

## Current Implementation

This project is an MVC prototype developed for academic purposes.

The application uses sample data to demonstrate its functionality. Database integration, authentication, and full CRUD operations are not implemented in the current version.

## Future Improvements

Potential future enhancements include:

* SQL Server database integration
* Customer registration and editing
* Subscription creation and cancellation
* User authentication and authorisation
* Automated invoice generation
* Payment gateway integration
* Advanced dashboard analytics

## Author

**Md. Kayes Ahmed**

Bachelor of Information Technology
Major: Web and Mobile Application Development
Victoria University, Sydney



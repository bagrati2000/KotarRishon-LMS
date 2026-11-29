
# Kotar Rishon – Employee Onboarding & Learning Management System

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/Language-C%23-239120)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor)
![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?logo=sqlite)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?logo=bootstrap&logoColor=white)
![Status](https://img.shields.io/badge/Status-Completed-brightgreen)

## 🌐 Live Demo

[Launch the Application](https://projects.telem-hit.net/2026/KotarRishonLearn_BagratiNoa)

The full-stack application was deployed on the HIT academic server using IIS, including the frontend, backend, REST API, authentication system, and SQLite database.

> **Note:** The hosted application is separate from this GitHub repository and is not a static GitHub Pages website. Access to certain features requires authentication and appropriate user permissions.
>
> This repository contains the portfolio version of the source code, database schema, and application screenshots.

## 📖 About the Project

Kotar Rishon LMS is a full-stack web application designed to streamline employee onboarding, training, and organizational knowledge management for the Kotar Rishon public library network in Rishon LeZion, Israel.

The system was developed as a final-year project for the B.A. in Learning Technologies at HIT – Holon Institute of Technology (2026), in collaboration with a real client organization.

The platform provides a structured and consistent learning experience for new employees while enabling administrators and content editors to independently create, manage, update, and publish interactive learning materials without programming knowledge.

## 👨‍💻 My Role – Full-Stack Developer

I was responsible for the entire software development and technical implementation of the application, including:

- Full-stack application development using .NET 10
- Frontend development with Blazor WebAssembly
- Backend development with C# and ASP.NET Core Web API
- REST API design and implementation
- Relational database design using SQLite and Valentina Studio
- SQL queries and CRUD operations using Dapper
- Client-server architecture and shared DTOs
- JWT authentication and Google OAuth 2.0 integration
- Role-based authorization and access control
- Employee learning portal development
- Admin dashboard and interactive learning content generator
- Dynamic slide and quiz management
- Learning progress tracking
- Rich text editor integration using Quill.js
- Image, document, and multimedia integration
- Application debugging and troubleshooting
- IIS deployment and server configuration


## 📸 Application Screenshots

### Login & Registration

![Login](screenshots/login.png)

### Employee Learning Dashboard

Structured learning paths, unit statuses, and progress tracking.

![Employee Dashboard](screenshots/employee-dashboard.png)

### Interactive Learning Unit

Slide-based learning content and navigation.

![Learning Unit](screenshots/learning-unit.png)

### Knowledge Assessment

Interactive quizzes and knowledge evaluation.

![Quiz](screenshots/quiz.png)

### Admin Dashboard

Learning unit management, filtering, editing, and publishing.

![Admin Dashboard](screenshots/admin-dashboard.png)

### Learning Unit Generator

Dynamic creation and management of interactive learning content.

![Unit Generator](screenshots/unit-generator.png)

### Quiz Builder

Custom question creation, answer configuration, and assessment settings.

![Quiz Builder](screenshots/quiz-builder.png)

## 🎯 Project Objectives

- Standardize employee onboarding across library branches.
- Reduce dependency on experienced employees during training.
- Provide accessible and up-to-date organizational knowledge.
- Support independent and self-paced learning.
- Enable content editors to create and manage learning materials independently.
- Track employee learning progress.

## 🚀 Key Features

### Employee Learning Portal

- Structured onboarding and learning paths
- Interactive learning units and presentations
- Mandatory and optional learning units
- Estimated learning duration
- Embedded YouTube and Vimeo videos
- PDF and Word document integration
- Interactive quizzes and knowledge assessments
- Configurable passing scores and feedback
- Learning progress tracking
- Resume learning from the last saved position
- Learning notifications

### Admin & Content Editor Dashboard

- Create, edit, and delete learning units
- Interactive learning content generator
- Learning stage creation and management
- Rich text editing using Quill.js
- Image and document uploads
- Dynamic slide creation and management
- Drag-and-drop content organization
- Interactive quiz and question builder
- Multiple-choice and true/false questions
- Configurable passing scores
- Customized success and failure feedback
- Draft, preview, and publishing workflows
- User and role management

### Authentication & Authorization

- JWT-based authentication
- Google OAuth 2.0 sign-in
- Email and password authentication
- User registration
- Email verification
- Password recovery and reset
- Role-based access control (Admin and User)
- Password hashing
- Token blacklisting

## 🛠️ Technology Stack

| Layer | Technologies |
|---|---|
| Framework | .NET 10 |
| Programming Languages | C#, JavaScript, SQL |
| Frontend | Blazor WebAssembly, HTML5, CSS3 |
| UI Framework | Bootstrap |
| Backend | ASP.NET Core Web API |
| API Architecture | REST API |
| Database | SQLite |
| Data Access | Dapper, Microsoft.Data.Sqlite |
| Authentication | JWT, Google OAuth 2.0 |
| Authorization | Role-Based Access Control |
| Rich Text Editor | Quill.js |
| Image Processing | SixLabors.ImageSharp |
| Database Management | Valentina Studio |
| Deployment | IIS |

## 🏗️ System Architecture

The application follows a client-server architecture with shared data models and a relational database.

```text
┌──────────────────────────────┐
│     Blazor WebAssembly       │
│     Employee / Admin UI      │
└──────────────┬───────────────┘
               │
            REST API
               │
┌──────────────▼───────────────┐
│     ASP.NET Core Web API     │
│     Controllers & Logic      │
│     JWT & Authorization      │
└──────────────┬───────────────┘
               │
         Dapper / SQL
               │
┌──────────────▼───────────────┐
│       SQLite Database        │
│       Relational Data        │
└──────────────────────────────┘
```

### Client

Responsible for the employee and administrator interfaces, interactive learning experiences, content editing, UI components, and API communication.

### Server

Responsible for REST API endpoints, authentication, authorization, business logic, database operations, email services, and file management.

### Shared

Contains shared Data Transfer Objects (DTOs), authentication models, role definitions, and data contracts used by both the client and server.

## 📁 Project Structure

```text
KotarRishon-LMS/
│
├── Client/
│   ├── AuthPages/
│   ├── ClientHelpers/
│   ├── Pages/
│   ├── Shared/
│   └── wwwroot/
│
├── Server/
│   ├── AuthHelpers/
│   ├── Controllers/
│   ├── Data/
│   ├── Pages/
│   ├── Properties/
│   ├── wwwroot/
│   ├── KotarRishonDB.db
│   ├── appsettings.json
│   └── Program.cs
│
├── Shared/
│   └── AuthSharedModels/
│
├── Database/
│   └── database-schema.sql
│
├── screenshots/
│   ├── login.png
│   ├── employee-dashboard.png
│   ├── learning-unit.png
│   ├── quiz.png
│   ├── admin-dashboard.png
│   ├── unit-generator.png
│   └── quiz-builder.png
│
├── AuthWithAdmin.sln
├── global.json
├── .gitignore
└── README.md
```

## 🗄️ Database Design

The system uses a relational SQLite database containing 11 application tables.

| Table | Purpose |
|---|---|
| Users | User accounts and authentication |
| UserRoles | User roles and permissions |
| Stages | Onboarding and learning stages |
| LearningUnits | Learning unit information |
| UnitSteps | Slides and learning content |
| Quizzes | Quiz configuration |
| QuizQuestions | Assessment questions |
| QuizAnswers | Question answers |
| UserUnitProgress | Employee learning progress |
| Notifications | System notifications |
| BlackList | Revoked authentication tokens |

The database uses relational data structures, primary keys, and foreign keys. Database access and CRUD operations are implemented using Dapper.

The repository includes:

- [SQLite Database](Server/KotarRishonDB.db)
- [SQL Database Schema](Database/database-schema.sql)

The database files are intended to demonstrate the system's database structure without exposing personal user records.

## 🔌 REST API

The backend is organized into dedicated API controllers responsible for different application modules.

| Controller | Responsibility |
|---|---|
| UsersController | Authentication and user accounts |
| AdminController | User and role administration |
| EditorController | Learning units, stages, slides, and quizzes |
| LearningController | Learning content, progress, and notifications |
| MediaController | Image and document management |

## 🧪 User Evaluation

The platform was evaluated with six representatives of the client organization:

- Three employees
- Three content editors

The evaluation focused on usability, navigation, learning clarity, content creation, and the overall user experience.

Participant feedback was used to refine and improve the final product.

## 🔒 Configuration & Privacy

This repository contains a portfolio version of the application, intended to exclude production credentials, personal user records, and private organizational learning materials.

To run the application locally, developers must configure their own:

- .NET 10 SDK
- JWT authentication settings
- Google OAuth credentials
- Email service credentials
- SQLite database and initial application data

The included database schema and empty SQLite database provide the foundation for local configuration.

Production credentials and personal user information should never be committed to GitHub.

## 💻 Development Skills Demonstrated

- Full-Stack Web Development
- C# and .NET Application Development
- Object-Oriented Programming (OOP)
- Frontend Development
- Backend Development
- REST API Development
- Relational Database Design
- SQL and CRUD Operations
- Authentication and Authorization
- Client-Server Architecture
- UI Implementation
- Content Management System Development
- Debugging and Troubleshooting
- IIS Deployment
- Requirements Analysis
- User Testing and Evaluation
- Working with a Real Client

## 👥 Project Team

- **Bagrati Iobidze – Full-Stack Developer**
  - Responsible for the entire software development and technical implementation of the application.

- **Noa Mazor – Project Manager, UI/UX Designer & Instructional Designer**
  - Responsible for project management, user interface design, user experience design, and instructional design.


## 🎓 Academic Supervisors

- Omri Kehana
- Timor Yigal

## 🏢 Client Organization

Kotar Rishon Public Library Network – Rishon LeZion Municipal Company, Israel.

## 🎓 Academic Information

- **Institution:** HIT – Holon Institute of Technology
- **Faculty:** Learning Technologies
- **Degree:** B.A. in Learning Technologies
- **Project Type:** Final-Year Project
- **Year:** 2026

# Hotel Booking Platform

A full-stack hotel booking application developed as part of a DevOps course project.
The project aimed to develop a functional hotel booking platform while applying DevOps practices throughout the software development lifecycle.

The project uses a React frontend, an ASP.NET Core REST API, and a PostgreSQL database. The application is containerized using Docker and managed with Docker Compose.

## Table of Contents

- [Development stages](#development-stages)
  - [Team Responsibilities](#team-responsibilities)
  - [DevOps Practices](#devops-practices)
- [Project Specification](#project-specification)
  - [General Idea](#general-idea)
  - [Purpose](#purpose)
  - [Functional Requirements](#functional-requirements)
  - [Non-functional Requirements](#non-functional-requirements)
  - [Application Functionalities](#application-functionalities)
  - [Authentication and Access Control](#authentication-and-access-control)
- [Use Cases](#use-cases)
  - [1. Guest](#guest)
  - [2. Manager](#manager)
  - [3. Admin](#admin)
- [Technology Stack](#technology-stack)
  - [Frontend](#frontend)
  - [Backend](#backend)
  - [Database](#database)
  - [DevOps & Development Tools](#devops--development-tools)
- [Application Architecture](#application-architecture)
- [Project Structure](#project-structure)
- [Implementation](#implementation)
  - [Persistence](#persistence)
  - [Transaction Management](#transaction-management)
  - [Authentication and Authorization](#authentication-and-authorization)
- [Repository and Version Control](#repository-and-version-control)
  - [Repository Setup](#repository-setup)
  - [Branch Protection](#branch-protection)
- [Local Development Setup](#local-development-setup)
  - [Prerequisites](#prerequisites)
  - [1. Clone the repository](#1-clone-the-repository)
  - [2. Configure environment variables](#2-configure-environment-variables)
  - [3. Start the application](#3-start-the-application)
  - [4. Access the application](#4-access-the-application)
  - [5. Verify the containers](#5-verify-the-containers)
  - [6. Stop the application](#6-stop-the-application)
  - [Database persistence](#database-persistence)
- [Docker Hub: Development Workflow Demonstration](#docker-hub-development-workflow-demonstration)
- [Docker Compose: Workflow Demonstration](#docker-compose-workflow-demonstration)

## Development stages

The development process was divided into the following stages:

1. Project planning and definition of requirements.
2. Repository setup and CI/CD pipeline configuration.
3. Application containerization using Docker.
4. Multi-container environment configuration using Docker Compose.
5. Backend, database and frontend development.
6. Implementation of Admin and Manager dashboards.
7. Jenkins integration for build automation.
8. Application testing, refinement and documentation.

### Team Responsibilities

The project was developed collaboratively by two team members, with responsibilities divided according to the main application layers.

- **Backend and database:** API development, database configuration, business logic, authentication, authorization and automated testing.
- **Frontend:** User interface development, responsive design, styling and API integration.

Both team members contributed to DevOps activities, application testing and integration. GitHub issues, feature branches and pull requests were used to organize tasks and manage collaboration.

### DevOps Practices

The following DevOps tools and practices were implemented during the project:

- **CI/CD:** GitHub Actions for automated builds and testing, branch protection, pull request validation and GitLab repository synchronization.
- **Docker:** Application containerization, image versioning and image distribution through Docker Hub.
- **Docker Compose:** Configuration and management of the backend, guest frontend, staff frontend and PostgreSQL database within a multi-container environment.
- **Jenkins:** Automated build and testing processes, monitoring repository changes and publishing Docker images to Docker Hub.

These practices ensured a consistent development environment, automated quality checks and reproducible application builds.

## Project Specification

### General Idea

The Hotel Booking Platform is a web-based application designed to simplify hotel room reservations and hotel management.

The application consists of two separate web interfaces: a public booking website for guests and a staff dashboard for administrators and managers. Both interfaces communicate with a shared backend API and PostgreSQL database.

Guests can browse rooms, make reservations and manage their bookings, while hotel staff can manage rooms, reservations and room availability according to their assigned roles.

### Purpose

The purpose of the application is to provide a convenient room reservation system for guests and an efficient management tool for hotel staff.

The project also aims to demonstrate practical software engineering and DevOps skills by integrating automated testing, CI/CD pipelines, containerization and build automation into the application development process.

### Functional Requirements

#### Guest

- Browse available hotel rooms and their details.
- Create room reservations.
- Receive booking confirmation and a private management link.
- View and cancel reservations without creating an account.

#### Administrator

- Log in and log out securely.
- View, add, edit and delete rooms, subject to database constraints.

#### Manager

- Log in and log out securely.
- View and manage reservations.
- Update booking statuses.
- Manage guest check-in and check-out.
- Block and unblock rooms for maintenance.

#### System

- Validate reservation data.
- Prevent overlapping reservations.
- Prevent reservations for blocked rooms.
- Store room and booking data persistently.
- Restrict staff functionality according to assigned roles.

### Non-functional Requirements

- **Usability:** Provide clear and intuitive interfaces for guests and hotel staff.
- **Responsiveness:** Support different screen sizes and devices.
- **Security:** Protect staff functionality through authentication and role-based authorization.
- **Data integrity:** Maintain consistent room and reservation data.
- **Maintainability:** Separate application layers and organize code into reusable components and services.
- **Portability:** Support consistent application execution through Docker and Docker Compose.
- **Testability:** Support automated testing of backend business logic.
- **Reliability:** Use automated build and test pipelines to detect errors during development.

### Application Functionalities

#### Guest Website

- Display hotel rooms with images, prices and capacity.
- Provide a reservation form with guest details and selected dates.
- Display booking confirmation and validation messages.
- Provide a private booking management link for viewing and cancelling reservations.

#### Admin Dashboard

- Authenticate administrators.
- Display existing rooms in a management table.
- Add, edit and delete rooms.

#### Manager Dashboard

- Authenticate managers.
- Display and manage guest reservations.
- Update reservation statuses and manage check-in and check-out.
- Block and unblock rooms for maintenance.

#### Backend and Database

- Process API requests from both web interfaces.
- Validate reservation data and check room availability.
- Generate and validate private booking management tokens.
- Enforce role-based access to staff functionality.
- Store and manage application data in PostgreSQL.

### Authentication and Access Control

The application uses two different access mechanisms depending on the user role.

Guests can make and manage reservations without creating an account. Instead of traditional user registration, the application generates a private management link that allows guests to access and cancel their individual reservations.

Administrators and managers authenticate using predefined credentials. Role-based authorization ensures that each staff member can access only the functionality appropriate to their role.

This design was chosen to simplify the guest booking experience while maintaining controlled access to administrative functionality.

## Use Cases

### 1. Guest

![Guest Use Case Diagram](docs/uml/guest-use-cases.png)

**Actor description:** A guest is a hotel customer who can browse rooms, make reservations and manage individual bookings without creating an account.

| ID    | Use case           | Description                                                       |
| ----- | ------------------ | ----------------------------------------------------------------- |
| UC-01 | Browse rooms       | View hotel rooms, images, prices and capacity.                    |
| UC-02 | Create reservation | Select a room, enter guest details and reservation dates.         |
| UC-03 | View reservation   | Access reservation details using a private management link.       |
| UC-04 | Cancel reservation | Cancel an existing reservation using the private management link. |

### 2. Manager

![Manager Use Case Diagram](docs/uml/manager-use-cases.png)

**Actor description:** A manager is an authenticated hotel staff member responsible for managing guest reservations and room availability.

| ID    | Use case                      | Description                                                  |
| ----- | ----------------------------- | ------------------------------------------------------------ |
| UC-05 | Sign in                       | Authenticate using manager credentials.                      |
| UC-06 | View reservations             | View existing reservations and guest details.                |
| UC-07 | Update reservation status     | Change the status of an existing reservation.                |
| UC-08 | Manage check-in and check-out | Manage guest arrivals and departures.                        |
| UC-09 | Block room                    | Make a room unavailable for reservations due to maintenance. |
| UC-10 | Unblock room                  | Make a previously blocked room available again.              |
| UC-11 | Sign out                      | Terminate the authenticated session.                         |

> Precondition: The manager must be authenticated to access management functionality.

### 3. Admin

![Admin Use Case Diagram](docs/uml/admin-use-cases.png)

**Actor description:** An administrator is an authenticated hotel staff member responsible for managing hotel rooms and their details.

| ID    | Use case    | Description                                        |
| ----- | ----------- | -------------------------------------------------- |
| UC-12 | Sign in     | Authenticate using administrator credentials.      |
| UC-13 | View rooms  | View existing rooms and their details.             |
| UC-14 | Add room    | Create a new room with a name, price and capacity. |
| UC-15 | Edit room   | Update existing room details.                      |
| UC-16 | Delete room | Remove a room, subject to database constraints.    |
| UC-17 | Sign out    | Terminate the authenticated session.               |

> Precondition: The administrator must be authenticated to access room management functionality.

## Technology Stack

### Frontend

| Technology | Purpose                                       |
| ---------- | --------------------------------------------- |
| TypeScript | Programming language for frontend development |
| React      | Building reusable UI components               |
| Vite       | Frontend development and build tool           |
| HTML & CSS | Page structure and styling                    |
| NGINX      | Serving the production frontend               |

### Backend

| Technology            | Purpose                                                 |
| --------------------- | ------------------------------------------------------- |
| C#                    | Backend programming language                            |
| ASP.NET Core 10       | Building the REST API                                   |
| Entity Framework Core | Object-relational mapping (ORM) and database operations |
| Npgsql                | PostgreSQL provider for Entity Framework Core           |

### Database

| Technology         | Purpose                                  |
| ------------------ | ---------------------------------------- |
| PostgreSQL 18      | Relational database for application data |
| EF Core Migrations | Managing database schema changes         |

### DevOps & Development Tools

| Technology         | Purpose                                               |
| ------------------ | ----------------------------------------------------- |
| Git                | Version control                                       |
| GitHub             | Source code hosting and collaboration                 |
| GitLab             | Course repository synchronization                     |
| GitHub Actions     | Automated build validation (CI)                       |
| Docker             | Building images and running containers                |
| Docker Compose     | Managing frontend, backend, and database services     |
| Docker Hub         | Storing and sharing Docker images                     |
| Visual Studio Code | Development environment                               |
| Jenkins            | Automated builds, testing and Docker image publishing |

## Application Architecture

The Hotel Booking Platform follows a multi-layer architecture that separates the presentation, application and data layers. This separation improves maintainability, testability and scalability.

#### Presentation Layer

Consists of two React and TypeScript applications:

- **Guest Frontend:** Provides room browsing, reservation creation and booking management.
- **Admin Frontend:** Provides role-based dashboards for administrators and managers.

Both applications communicate with the backend through a REST API using HTTP requests.

#### Application Layer

Implemented using ASP.NET Core Web API and C#. This layer contains:

- Controllers that expose REST API endpoints.
- Services that implement business logic.
- Models and DTOs that represent application data.
- Authentication, authorization and input validation.

#### Data Layer

Uses Entity Framework Core and PostgreSQL 18 for persistent data storage. The application accesses the database through `AppDbContext`, which manages database operations and entity relationships.

Each frontend, the backend and the database run in separate Docker containers managed by Docker Compose.

Docker Compose manages the services and provides an internal network for communication between the backend and database.

## Project Structure

```text
booking-room-platform/
├── .github/             # GitHub Actions CI/CD workflows
├── admin-frontend/      # Admin and Manager dashboards (React + TypeScript)
├── backend/             # ASP.NET Core REST API
├── docs/                # Project documentation
├── frontend/            # Guest website (React + TypeScript)
├── jenkins/             # Jenkins configuration
├── tests/               # Automated backend tests
├── compose.yaml         # Docker Compose configuration
├── Jenkinsfile          # Jenkins pipeline definition
└── README.md            # Project overview and user manual
```

## Implementation

### Persistence

#### Technology

The application uses PostgreSQL 18 as a relational database management system and Entity Framework Core (EF Core) as an Object-Relational Mapping (ORM) framework.

#### Configuration

PostgreSQL runs in a dedicated Docker container managed by Docker Compose. A named Docker volume provides persistent storage, ensuring that database data is preserved when containers are restarted or recreated.

The backend connects to PostgreSQL through a connection string configured using environment variables. Database credentials are stored in a local `.env` file and excluded from version control.

#### Object-Relational Mapping (O/R Mapping)

Entity Framework Core maps C# entity classes to relational database tables using the Code First approach.

The main entities are:

- `Room` — represents hotel rooms and their properties.
- `Booking` — represents guest reservations and their associated information.

A one-to-many relationship exists between Room and Booking: one room can have multiple bookings, while each booking belongs to one room.

The `AppDbContext` class manages entity mappings, database access and change tracking. EF Core migrations are used to create and update the database schema.

### Transaction Management

#### Transaction Boundaries

Transaction management is handled by Entity Framework Core. Database modifications are committed through the `SaveChangesAsync()` method, which automatically uses a transaction when required.

If a database operation within this transaction fails, the changes are rolled back to maintain data consistency.

#### Concurrency and Locking

PostgreSQL provides built-in concurrency control through Multi-Version Concurrency Control (MVCC) and automatic database locking.

At the application level, the booking service checks room availability, overlapping reservations and maintenance status before creating a reservation.

#### Limitations

Explicit transaction boundaries and application-level locking are not implemented. Concurrent reservation requests may therefore require additional concurrency protection in a production environment.

### Authentication and Authorization

#### Authentication

The application uses cookie-based authentication for administrators and managers. Staff credentials are configured through environment variables in the local `.env` file.

After successful authentication, the backend creates an authentication cookie containing the user's identity and assigned role.

Guests are not required to register or authenticate through a traditional account.

#### Authorization

Role-based authorization is implemented using ASP.NET Core authorization attributes.

- **Admin:** Authorized to create, view, update and delete rooms.
- **Manager:** Authorized to manage reservations and room availability.
- **Guest:** Can access public functionality and manage individual reservations using private management links.

Access restrictions are enforced on the backend, independently of the frontend interface.

#### Guest Booking Security

Each reservation receives a randomly generated management token. The token is hashed using SHA-256 before being stored in the database.

The original token is provided to the guest through a private management link. When the guest accesses or cancels a reservation, the backend validates the provided token.

#### CSRF Protection

Cross-Site Request Forgery (CSRF) protection is implemented for protected staff operations using ASP.NET Core antiforgery tokens.

#### Limitations

Staff accounts use predefined credentials rather than a database-backed user management system. A production implementation would require more comprehensive account management, secure password hashing and credential management.

## Repository and Version Control

The project uses **Git** for version control and **GitHub** as the primary development platform.

A separate GitLab repository is maintained for course requirements.

### Repository Setup

- **GitHub:** Primary repository for source code, documentation, and collaboration.
- **GitLab:** Course repository synchronized with GitHub.
- **GitHub Actions:** Automated CI workflows for backend and frontend builds.

### Branch Protection

The `main` branch is protected by repository rules.

Changes must be introduced through Pull Requests, and the required CI checks must pass before merging.

This helps prevent untested changes from entering the main branch.

## Local Development Setup

The Hotel Booking Platform uses Docker Compose to run the frontend, backend, and PostgreSQL database.

### Prerequisites

- Docker Engine
- Docker Compose

No separate PostgreSQL installation is required.

### 1. Clone the repository

Clone the repository and navigate to the project root.

### 2. Configure environment variables

Create a `.env` file in the project root, next to `compose.yaml`.

Add:

```env
POSTGRES_PASSWORD=your_local_password
ADMIN_USERNAME=admin_name
ADMIN_PASSWORD=your_admin_password
MANAGER_USERNAME=manager_name
MANAGER_PASSWORD=your_manager_password
```

Replace `your_local_password` with your own password.

**Important:** Do not commit `.env` to Git. It contains database credentials.

### 3. Start the application

From the project root, run:

```bash
docker compose up -d --build
```

Docker Compose starts four services:

| Service        | Description                                  | Port            |
| -------------- | -------------------------------------------- | --------------- |
| frontend       | Guest website served by NGINX                | 8080            |
| admin-frontend | Admin and Manager dashboards served by NGINX | 8081            |
| backend        | ASP.NET Core Web API                         | 5000            |
| db             | PostgreSQL 18 database                       | 5432 (internal) |

The backend waits until PostgreSQL passes its health check before starting.

### 4. Access the application

After the containers start:

- **Frontend:** `http://localhost:8080`
- **Admin Frontend:** `http://localhost:8081`
- **Backend API:** `http://localhost:5000/api/rooms`

The backend connects to PostgreSQL using the Docker Compose service name `db`.

Database migrations and initial data seeding are handled automatically when the backend starts.

### 5. Verify the containers

```bash
docker compose ps
```

All three services should be running.

To view logs:

```bash
docker compose logs backend
```

### 6. Stop the application

```bash
docker compose down
```

This stops and removes the containers while preserving database data in the named Docker volume.

To restart the application:

```bash
docker compose up -d
```

### Database persistence

PostgreSQL data is stored in the `postgres_data` Docker volume.

The data persists when containers are stopped or recreated.

**Warning:** Running `docker compose down -v` also removes the database volume and deletes the stored database data.

## Docker Hub: Development Workflow Demonstration

- [Docker Hub Demonstration Guide](Docker-demo.md)

## Docker Compose: Workflow Demonstration

- [Docker Compose Demonstration Guide](DockerCompose.md)

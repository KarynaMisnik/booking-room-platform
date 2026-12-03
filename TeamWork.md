# 1. Identify the Stakeholders and User Needs

The main stakeholders of the hotel room reservation application are hotel management, hotel staff, guests, guests, the system administrator, and the development/DevOps team. Each stakeholder has different expectations and responsibilities.

### Stakeholders and Their Needs

| Stakeholder                   | Interest / Need                                                           |
| ----------------------------- | ------------------------------------------------------------------------- |
| **Hotel management / owner**  | Efficient hotel operations, room occupancy, revenue and a reliable system |
| **Manager / hotel staff**     | Manage reservations, guest arrivals, departures and room availability     |
| **Guests**                    | Browse rooms, make reservations and manage existing bookings              |
| **Administrator**             | Manage hotel rooms and maintain accurate room information                 |
| **Development / DevOps team** | Develop, test, deploy and maintain the application                        |

The application supports three main user roles. A **Guest** can browse rooms, view room details and prices, make reservations, and manage existing bookings using a private management link without creating an account. A **Manager** can manage reservations, update booking statuses, manage guest check-in and check-out, and block or unblock rooms for maintenance. An **Admin** can manage hotel rooms by adding, editing and deleting room records. Managers and administrators must authenticate to access their respective dashboards, with permissions enforced through role-based authorization.

### Users / roles in the application

| Application Role | Main Permissions                                                                                   |
| ---------------- | -------------------------------------------------------------------------------------------------- | --- |
| **Guest**        | Browse rooms, view room details and prices, create, view and cancel reservations                   |
| **Manager**      | View reservations, update booking statuses, manage check-in and check-out, block and unblock rooms |
| **Admin**        | View, add, edit and delete hotel rooms                                                             |     |

# 2. Define the Overall Application Requirements

**Functional requirements**<br>

| ID   | Requirement                                                                                                  |
| ---- | ------------------------------------------------------------------------------------------------------------ |
| FR1  | The application shall allow guests to browse hotel rooms without creating an account.                        |
| FR2  | The application shall display room information, including name, price, capacity and images.                  |
| FR3  | The application shall validate room availability for the selected check-in and check-out dates.              |
| FR4  | The application shall allow guests to create reservations.                                                   |
| FR5  | The application shall allow guests to view and cancel reservations using valid management tokens.            |
| FR6  | The application shall generate a private reservation management link after a successful booking.             |
| FR7  | The application shall allow administrators and managers to sign in and sign out.                             |
| FR8  | The application shall allow managers to view reservations and update their statuses.                         |
| FR9  | The application shall allow managers to manage guest check-in and check-out.                                 |
| FR10 | The application shall allow managers to block and unblock rooms for maintenance.                             |
| FR11 | The application shall allow administrators to add, modify and delete rooms, subject to database constraints. |
| FR12 | The application shall allow administrators to modify room prices and capacity.                               |
| FR13 | The application shall prevent overlapping reservations for the same room.                                    |
| FR14 | The application shall prevent new reservations for blocked rooms.                                            |
| FR15 | The application shall display a reservation confirmation after a successful booking.                         |
| FR16 | The application shall validate guest information and reservation dates.                                      |
| FR17 | The application shall preserve cancelled reservations in the database.                                       |
| FR18 | The application shall enforce role-based access permissions for staff functionality.                         |

**Performance requirements**<br>

| ID  | Requirement                                                                                                         |
| --- | ------------------------------------------------------------------------------------------------------------------- |
| PR1 | The application should process standard API requests without unnecessary delays.                                    |
| PR2 | Room availability validation should be performed efficiently during reservation creation.                           |
| PR3 | Database queries should retrieve only the data necessary for the requested operation.                               |
| PR4 | Frontend interfaces should load efficiently and remain responsive during API requests.                              |
| PR5 | The application should support simultaneous guest and staff operations without significant performance degradation. |

**Usability requirements**<br>

| ID  | Requirement                                                                                                             |
| --- | ----------------------------------------------------------------------------------------------------------------------- |
| UR1 | Guests shall be able to browse rooms and create reservations without creating an account.                               |
| UR2 | The reservation process shall be simple and understandable.                                                             |
| UR3 | The interfaces shall provide clear validation, confirmation and error messages.                                         |
| UR4 | The application should provide responsive interfaces for desktop and mobile devices.                                    |
| UR5 | Guests shall be able to view and cancel reservations through a private management link.                                 |
| UR6 | Administrators and managers shall have dedicated dashboards appropriate to their roles.                                 |
| UR7 | Management interfaces shall provide clear navigation and intuitive controls.                                            |
| UR8 | The application shall request confirmation before potentially destructive operations, such as reservation cancellation. |

**Reliability and availability**<br>

| ID  | Requirement                                                                                                                   |
| --- | ----------------------------------------------------------------------------------------------------------------------------- | --- |
| RR1 | Room and reservation data shall persist across application and container restarts.                                            |
| RR2 | Failed database transactions shall not leave inconsistent room or reservation data.                                           |
| RR3 | The system shall use database health checks to verify database readiness before starting dependent services.                  |
| RR4 | The application shall validate reservation data and room availability before creating reservations.                           |
| RR5 | The application shall preserve cancelled reservations to maintain booking history.                                            |
| RR6 | Automated tests and build pipelines shall verify application functionality and build integrity before changes are integrated. |
| RR7 | The application shall support reproducible service startup and recovery using Docker Compose.                                 |     |

**Security**<br>

| ID  | Requirement                                                                                                         |
| --- | ------------------------------------------------------------------------------------------------------------------- |
| SR1 | Staff shall only access functionality permitted by their assigned role.                                             |
| SR2 | Guests shall only access and cancel individual reservations using valid reservation management tokens.              |
| SR3 | Sensitive guest information and staff credentials shall be protected against unauthorized access.                   |
| SR4 | Staff credentials shall be configured through environment variables and excluded from version control.              |
| SR5 | Guest reservation management tokens shall be securely generated and stored as SHA-256 hashes.                       |
| SR6 | Administrative and management functionality shall require cookie-based authentication and role-based authorization. |
| SR7 | State-changing staff operations shall be protected against CSRF attacks.                                            |
| SR8 | Authentication and authorization shall be enforced on the backend.                                                  |
| SR9 | Communication between the client and server shall use HTTPS in production environments.                             |

**Maintainability**<br>

| ID  | Requirement                                                                                                         |
| --- | ------------------------------------------------------------------------------------------------------------------- | --- |
| MR1 | The application shall use a modular, layered architecture so individual components can be maintained independently. |
| MR2 | The backend shall include automated unit tests for important business logic.                                        |
| MR3 | The project shall use Git, feature branches and pull requests for version control and collaboration.                |
| MR4 | The project shall use GitHub Actions and Jenkins for automated building and testing.                                |
| MR5 | Environment-specific configuration and sensitive credentials shall be separated from source code.                   |
| MR6 | The system shall provide application and container logs to support troubleshooting.                                 |
| MR7 | Database schema changes shall be managed through EF Core migrations.                                                |
| MR8 | The project shall provide documentation for application setup, configuration and maintenance.                       |
| MR9 | The application shall use Docker and Docker Compose to ensure reproducible development and deployment environments. |     |

**Compatibility and integration**<br>

| ID  | Requirement                                                                                                        |
| --- | ------------------------------------------------------------------------------------------------------------------ | --- |
| CR1 | The application shall provide a REST API for communication between the guest frontend, staff frontend and backend. |
| CR2 | The application shall use PostgreSQL as a relational database for storing room and reservation data.               |
| CR3 | The application shall be accessible through modern web browsers.                                                   |
| CR4 | The application shall support containerization using Docker.                                                       |
| CR5 | The application shall support multi-container deployment using Docker Compose.                                     |
| CR6 | The application shall integrate with GitHub Actions and Jenkins for automated build and testing processes.         |
| CR7 | The application shall support Docker image distribution through Docker Hub.                                        |     |

**Constraints**<br>

| ID  | Constraint                                                                                                                |
| --- | ------------------------------------------------------------------------------------------------------------------------- | --- |
| C1  | The application shall consider applicable data protection requirements, including GDPR, when handling guest information.  |
| C2  | The application shall use the selected technology stack: React, TypeScript, ASP.NET Core, EF Core, PostgreSQL and Docker. |
| C3  | The project shall use Git for version control, with GitHub as the primary repository and GitLab as a mirror.              |
| C4  | The project shall use GitHub Actions and Jenkins for automated build and testing processes.                               |
| C5  | The application shall support local deployment using Docker Compose.                                                      |
| C6  | Sensitive configuration values and credentials shall not be committed to version control.                                 |
| C7  | The project shall be developed within the available course time and resources.                                            |     |

# 3. Partition the application into logical subsystems

### 1. Authentication & Authorization Subsystem

**Purpose:**  
Manage staff authentication, role-based access and guest reservation access.

**Responsibilities:**

- Admin and Manager sign-in and sign-out.
- Cookie-based authentication.
- Role assignment and role-based authorization.
- CSRF protection for staff operations.
- Token-based access to guest reservations.

**Inputs**

- Staff login credentials.
- Authentication cookies.
- CSRF tokens.
- Guest reservation management tokens.

**Outputs**

- Authentication result.
- Authenticated staff identity and assigned role.
- Authentication cookie.
- Access granted or denied.

**Functional Requirements**

- The system shall allow administrators and managers to sign in and sign out.
- The system shall assign roles based on staff credentials.
- The system shall enforce access permissions according to the assigned role.
- The system shall protect staff operations against CSRF attacks.
- The system shall allow guests to access and cancel individual reservations only through valid management tokens.

**Non-functional Requirements**

- Staff credentials must be stored outside the source code and excluded from version control.
- Authentication and authorization must be enforced on the backend.
- Guest reservation management tokens must be securely generated and stored as hashes.
- Protected functionality must be inaccessible to unauthorized users.
- Authentication and reservation management must use encrypted communication (HTTPS) in production.

### 2. Room & Availability Subsystem

**Purpose:**  
Manage hotel room information, prices and availability.

**Responsibilities:**

- Store and display room information.
- Manage room details, prices and capacity.
- Manage room availability and maintenance restrictions.
- Check room availability for selected reservation dates.

**Inputs:**

- Room information (name, price and capacity).
- Selected check-in and check-out dates.
- Room modifications from administrators.
- Room availability changes from managers.

**Outputs:**

- List of hotel rooms.
- Room details, prices and capacity.
- Room availability status.
- Operation results and validation messages.

**Functional Requirements:**

- Guests shall be able to browse rooms and view room details.
- The system shall validate room availability for selected reservation dates.
- Administrators shall be able to add, modify and delete rooms, subject to database constraints.
- Managers shall be able to block and unblock rooms for maintenance.
- The system shall prevent new reservations for blocked rooms.

**Non-functional Requirements:**

- Room data must remain consistent.
- Room information must be stored persistently.
- Room management operations must be restricted to authorized roles.
- Room information and availability checks should be processed without unnecessary delays.

### 3. Reservation Subsystem

**Purpose:**  
Create and manage hotel reservations.

**Responsibilities:**

- Create and display reservations.
- Generate private reservation management links.
- Manage reservation statuses.
- Manage guest check-in and check-out.
- Process reservation cancellations.
- Validate reservation data and room availability.
- Prevent overlapping reservations.

**Inputs:**

- Guest information (name and email).
- Selected room.
- Check-in and check-out dates.
- Reservation management tokens.
- Reservation status changes from managers.

**Outputs:**

- Reservation confirmation.
- Private reservation management link.
- Reservation details and status.
- Operation results and validation messages.

**Functional Requirements:**

- Guests shall be able to create reservations.
- Guests shall be able to view and cancel reservations using valid management tokens.
- Managers shall be able to view reservations and update their statuses.
- Managers shall be able to manage guest check-in and check-out.
- The system shall validate guest information and reservation dates.
- The system shall reject overlapping reservations for the same room.
- Cancelled reservations shall remain stored in the database to preserve booking history.

**Non-functional Requirements:**

- Reservation operations must be reliable.
- Failed database transactions must not leave inconsistent booking data.
- Reservation data must be stored persistently.
- Access to reservation details must be restricted to authorized managers or holders of valid management tokens.

### Payment Integration

A future version of the application could include a payment subsystem that allows guests to pay for their reservations online.

Planned functionality includes:

- Integration with a secure external payment provider.
- Association of payments with reservations.
- Payment status tracking.
- Payment confirmation and failed-payment notifications.

Sensitive payment card information would be handled by the external payment provider rather than stored in the application's database.

Payment processing is outside the scope of the current implementation.

### 4. Administration & Management Subsystem

**Purpose:**  
Provide administrators and managers with dedicated functionality for hotel operations.

**Responsibilities:**

- Manage room information, prices and capacity.
- Manage room availability and maintenance restrictions.
- View and manage reservations.
- Manage reservation statuses.
- Manage guest check-in and check-out.

**Inputs:**

- Room information changes.
- Price and capacity changes.
- Room availability changes.
- Reservation status changes.

**Outputs:**

- Updated room information.
- Updated room availability.
- Updated reservation information and statuses.
- Operation results and validation messages.

**Functional Requirements:**

- Administrators shall be able to view, add, edit and delete rooms, subject to database constraints.
- Administrators shall be able to modify room prices and capacity.
- Managers shall be able to view reservations and update their statuses.
- Managers shall be able to manage guest check-in and check-out.
- Managers shall be able to block and unblock rooms for maintenance.
- The system shall restrict management operations according to the authenticated staff role.

**Non-functional Requirements:**

- Only authenticated and authorized staff shall access protected management functionality.
- Management interfaces must be intuitive and responsive.
- Changes to room and reservation data must be stored persistently.
- Management operations must maintain data consistency.

# 4. Quality Function Deployment (QFD)

### Step 1 — Stakeholder needs (WHATs)

| ID  | Stakeholder Need                                                  | Importance |
| --- | ----------------------------------------------------------------- | ---------: |
| N1  | Easily find available rooms                                       |          5 |
| N2  | Easily understand room information and prices                     |          4 |
| N3  | Make a reservation easily                                         |          5 |
| N4  | View and cancel reservations easily                               |          4 |
| N5  | Access reservations securely without creating an account          |          5 |
| N6  | Avoid double bookings                                             |          5 |
| N7  | Managers can efficiently manage reservations                      |          5 |
| N8  | Administrators can efficiently manage room information and prices |          4 |
| N9  | Managers can control room availability                            |          4 |
| N10 | System is reliable and available                                  |          5 |
| N11 | Guest data is protected                                           |          5 |
| N12 | Staff functionality is protected against unauthorized access      |          5 |

### Step 2 — Technical requirements (HOWs)

| ID  | Technical Requirement                                    |
| --- | -------------------------------------------------------- |
| T1  | Room availability validation                             |
| T2  | Persistent room information and pricing database         |
| T3  | Reservation management REST API                          |
| T4  | Guest reservation management interface                   |
| T5  | Secure reservation management tokens                     |
| T6  | Booking validation and database integrity constraints    |
| T7  | Manager dashboard for reservation management             |
| T8  | Admin dashboard for room management                      |
| T9  | Room blocking and unblocking mechanism                   |
| T10 | Cookie-based authentication and role-based authorization |
| T11 | Automated testing and CI/CD pipelines                    |
| T12 | Application containerization and service health checks   |
| T13 | CSRF protection for staff operations                     |
| T14 | Persistent database storage using Docker volumes         |

### Relationship between WHAT and HOW

| Stakeholder need ↓ / Technical requirement →     | T1  | T2  | T3  | T4  | T5  | T6  | T7  | T8  | T9  | T10 | T11 | T12 | T13 | T14 |
| ------------------------------------------------ | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| **N1 Find available rooms**                      |  ●  |  ●  |     |     |     |  ●  |     |     |  ●  |     |     |     |     |     |
| **N2 Room information/prices**                   |     |  ●  |     |     |     |     |     |  ●  |     |     |     |     |     |     |
| **N3 Make reservation**                          |  ●  |     |  ●  |     |     |  ●  |     |     |  ●  |     |     |     |     |     |
| **N4 View and cancel reservations**              |     |     |  ●  |  ●  |  ●  |  ●  |     |     |     |     |     |     |     |     |
| **N5 Secure reservation access without account** |     |     |  ●  |  ●  |  ●  |     |     |     |     |     |     |     |     |     |
| **N6 Avoid double bookings**                     |  ●  |     |  ●  |     |     |  ●  |     |     |     |     |  ●  |     |     |     |
| **N7 Managers manage reservations**              |     |     |  ●  |     |     |  ●  |  ●  |     |     |  ●  |     |     |  ●  |     |
| **N8 Admins manage rooms and prices**            |     |  ●  |     |     |     |  ●  |     |  ●  |     |  ●  |     |     |  ●  |     |
| **N9 Managers control room availability**        |  ●  |  ●  |     |     |     |     |  ●  |     |  ●  |  ●  |     |     |  ●  |     |
| **N10 System reliability and availability**      |     |     |     |     |     |  ●  |     |     |     |     |  ●  |  ●  |     |  ●  |
| **N11 Guest data protection**                    |     |     |     |     |  ●  |     |     |     |     |  ●  |     |     |  ●  |     |
| **N12 Protected staff functionality**            |     |     |     |     |     |     |  ●  |  ●  |     |  ●  |     |     |  ●  |     |

# 5. Draw use-case and sequence diagrams for the application.

### Use Case Diagram

![Guest Case Diagram](docs/uml/guest-use-cases.png)<br>
_Figure 1. Guest use case diagram._

![<Manager> Case Diagram](docs/uml/manager-use-cases.png)<br>
_Figure 2. Manager use case diagram._

![Admin Case Diagram](docs/uml/admin-use-cases.png)<br>
_Figure 3. Admin use case diagram._

### Sequence Diagram

### UC-01 — Browse Rooms

![Browse Rooms Case Diagram](docs/uml/browse-rooms.png)<br>
_Figure 1. Browse rooms case Diagram._

### UC-02 — Create Reservation

This sequence diagram describes reservation validation, room availability checks, database persistence and private management token generation.

![Create Reservation  Case Diagram](docs/uml/create-reservation.png)<br>
_Figure 2. Create reservation case diagram._

### UC-03 — View Reservation

This sequence diagram describes how a guest accesses reservation details using a private management link without authentication through a user account.

![View Reservation Case Diagram](docs/uml/view-reservation.png)<br>
_Figure 3. View reservation case diagram._

### UC-04 — Cancel Reservation

This sequence diagram describes how a guest cancels an existing reservation using a private management token.

![Cancel Reservation  Case Diagram](docs/uml/cancel-reservation.png)<br>
_Figure 4. Cancel reservation case diagram._

### UC-05 / UC-12 — Sign In

![Sign in Case Diagram](docs/uml/sign-in.png)<br>
_Figure 5. Sign in case diagram._

Implementation details:

- No database interaction is required because staff credentials are configured through environment variables.
- Both roles use the same authentication endpoint.
- The assigned role determines which dashboard and protected API endpoints are accessible.

For simplicity, the diagram assumes successful CSRF validation before the login action executes.

### UC-06 — View Reservations

![View Reservations Case Diagram](docs/uml/view-reservations.png)<br>
_Figure 6. View reservations case diagram._

Implementation detail: Authorization is enforced before the controller action executes. Only authenticated users with the Manager role can access this functionality.

### UC-07 — Update Reservation Status

This sequence diagram describes how a manager updates the status of an existing reservation.

![Update Reservations Case Diagram](docs/uml/update-reservation-status.png)<br>
_Figure 7. Update reservations case diagram._

### UC-08 — Manage Check-in and Check-out

This sequence diagram describes how a manager records guest arrivals and departures by updating the reservation status.
![Manage Check-In And Check-Out Case Diagram](docs/uml/manage-check-in-out.png)<br>
_Figure 8. Manage check-in and check-out case diagram._

### UC-09 — Block Room

This sequence diagram describes how a manager makes a room unavailable for new reservations, for example, due to maintenance.

![Block Room  Case Diagram](docs/uml/block-room.png)<br>
_Figure 9. Block room case diagram._

### UC-10 — Unblock Room

This sequence diagram describes how a manager restores a previously blocked room to availability.

![Unblock Room Case Diagram](docs/uml/unblock-room.png)<br>
_Figure 10. Unblock room case diagram._

### UC-11 / UC-17 — Sign Out

This sequence diagram describes how an administrator or manager terminates their authenticated session.
![Sign Out Case Diagram](docs/uml/sign-out.png)<br>
_Figure 11. Sing out case diagram._

### UC-13 — View Rooms (Admin)

This sequence diagram describes how an authenticated administrator retrieves hotel rooms for management.
![View Rooms Case Diagram](docs/uml/view-rooms.png)<br>
_Figure 12. View rooms case diagram._

### UC-14 — Add Room

This sequence diagram describes how an administrator creates a new hotel room.
![Add Room Case Diagram](docs/uml/add-room.png)<br>
_Figure 13. View room case diagram._

### UC-15 — Edit Room

![Edit Room Case Diagram](docs/uml/edit-room.png)<br>
_Figure 14. Edit room case diagram._

### UC-16 — Delete Room

This sequence diagram describes how an administrator removes a hotel room while respecting database integrity constraints.

![Delete Room Case Diagram](docs/uml/delete-room.png)<br>
_Figure 15. Delete room case diagram._

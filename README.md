# Football Roster Management System

A collaborative, object-oriented C# application designed to centralize football roster administration, training session coordination, player performance evaluation, and academic eligibility tracking. The system applies SOLID design principles, established software design patterns, and interface-driven architecture to support maintainability and future extensibility.

## Course Information

| | |
| --- | --- |
| Course | ITCS 3112 – Design and Implementation of Object-Oriented Systems |
| University | University of North Carolina at Charlotte |
| Semester | Fall 2026 |
| Project Type | Collaborative Software Engineering Project |
| Programming Language | C# |
| Framework | .NET 8.0 |

## Project Overview

Football coaching and administrative staff are responsible for managing player information, coaching assignments, training schedules, performance evaluations, and academic eligibility. Maintaining these responsibilities across independent spreadsheets, schedules, and reporting systems can introduce administrative inefficiencies and inconsistencies.

The Football Roster Management System was developed to address these challenges through a centralized application that organizes football team operations within a unified, extensible software architecture.

The application provides functionality for roster administration, player development tracking, training coordination, academic reporting, and role-based staff interactions. Its architecture separates domain entities, business logic, repository implementations, authentication, and presentation responsibilities to reduce coupling between system components.

Throughout development, the project progressed from requirements analysis and domain modeling to the implementation of interconnected end-to-end use cases.

## Team Members and Collaboration

This project was developed collaboratively by a team of four computer science students at the University of North Carolina at Charlotte throughout the Fall 2026 semester.

| Team Member | GitHub |
| --- | --- |
| Andrew Garcia | [andrew-garcia-UNCchar](https://github.com/andrew-garcia-UNCchar) |
| Chandler Pritt | [CPritt](https://github.com/CPritt) |
| Louis Fragapane | [lfragapa](https://github.com/lfragapa) |
| Keith Patterson | [kpatte45-commits](https://github.com/kpatte45-commits) |

Each team member contributed to requirements analysis, software design, implementation, documentation, and the integration of individual features into the shared application.

This repository serves as a portfolio copy of the collaborative project, with additional emphasis on my individual contributions. The overall application represents the collective work of all four team members and should not be interpreted as an independently developed project.

The original development history is maintained in the [original collaborative repository](https://github.com/CPritt/ITCS-3112-Project), which is private.

## Intended Users

| User | Responsibilities |
| --- | --- |
| Head Coach | Roster administration, training coordination, player comparisons, performance analysis, and roster reporting |
| Position Coach | Position-specific player management, training coordination, and player performance evaluations |
| Academic Advisor | Academic standing, player eligibility, and academic progress monitoring |
| Player | Accessing personal performance information, eligibility status, and upcoming training sessions |

## System Features

### Roster Management

- Create, retrieve, update, and remove player records.
- Maintain player and coach contact information.
- Assign players and coaches to football positions.
- Track player health and availability status.
- Manage jersey number assignments using positional rules and centralized validation.

### Training Session Coordination

- Establish coach availability through defined time intervals.
- Identify mutually available training times across multiple coaches.
- Schedule training sessions involving selected coaches and players.
- Reschedule existing sessions while validating authorization and availability.
- Maintain training session records through a repository abstraction.

### Player Performance Analysis

- Assign numerical and letter-based performance grades.
- Maintain historical player performance evaluations.
- Calculate current, minimum, maximum, and average performance grades.
- Generate position-group performance summaries.
- Compare players based on performance, recent grade trends, and health status.

### Academic and Eligibility Management

- Track player academic standing.
- Maintain academic eligibility information.
- Generate eligibility and academic progress reports.
- Identify academic risk indicators and remaining years of eligibility.

### Authentication and Reporting

- Authenticate staff members using demonstration accounts.
- Present role-specific console menus.
- Generate individual player dashboards.
- Allow players to access their own personal summaries.
- Aggregate roster, performance, eligibility, and training information.
- Export structured roster reports in CSV format.

## Individual Contributions – Andrew Garcia

My primary responsibility was the design and implementation of the training session coordination subsystem.

I developed four interconnected end-to-end use cases that collectively support the establishment of coach availability, identification of mutually available training times, creation of training sessions, and modification of existing training sessions.

In addition to implementation, I contributed to requirements analysis, class responsibility identification, class invariants, service contracts, UML class diagrams, CRC cards, and design pattern integration.

### 1. Schedule a Training Session

Developed functionality allowing training sessions to be created for selected coaches and players at a specified future date and time.

The implementation validates participant identifiers, prevents duplicate participant selections, verifies that the required coaches and players exist, and confirms coach availability before creating a training session.

Each training session is assigned a unique identifier and stored through the training session repository.

Key implementation components:

- `TrainingSchedulingService`
- `ITrainingScheduling`
- `TrainingSession`
- `ITrainingSessionRepository`
- `TrainingSessionRepository`

Validation includes:

- At least one valid coach must be selected.
- At least one valid player must be selected.
- Participant identifiers must be positive and distinct.
- The scheduled date and time must be in the future.
- All selected coaches must be available at the requested time.

This use case established the foundation for the subsequent training coordination features.

### 2. Reschedule an Existing Training Session

Extended the training subsystem to allow an assigned coach to modify the scheduled date and time of an existing training session.

The rescheduling service retrieves the existing session using its unique identifier, verifies that the requesting coach is assigned to the session, and validates the proposed date and time before updating the repository.

Key implementation components:

- `TrainingReschedulingService`
- `ITrainingRescheduling`
- `TrainingSessionFacade`
- `TrainingSession`
- `ITrainingSessionRepository`

Validation includes:

- The training session identifier must be valid.
- The requested training session must exist.
- The requesting coach must be assigned to the session.
- The proposed time must be in the future.
- All assigned coaches must be available at the proposed time.

The original session time remains unchanged when domain validation fails.

Rescheduling was implemented as a dedicated service rather than incorporated directly into the scheduling service, maintaining separation of responsibilities between session creation and session modification.

### 3. Establish Coach Availability

Developed functionality that allows coaches to establish time blocks indicating when they are available to participate in training sessions.

Availability is represented through a dedicated domain class containing a start and end date and time. Each coach maintains a collection of availability blocks that can be referenced by other training-related services.

Key implementation components:

- `CoachAvailability`
- `Coach`
- `CoachAvailibilityService`
- `ICoachAvailability`

Validation includes:

- The selected coach must exist.
- Availability must begin in the future.
- The end time must occur after the start time.
- Availability blocks cannot overlap an existing block belonging to the same coach.

The introduction of coach availability allowed the existing scheduling and rescheduling workflows to validate proposed training times against actual availability constraints.

### 4. Find Mutually Available Training Times

Developed an interval-intersection algorithm that identifies overlapping availability between multiple selected coaches for a requested date.

Rather than requiring staff to manually compare individual schedules, the system evaluates the availability of each selected coach and returns time intervals during which all selected coaches are available.

Key implementation components:

- `TrainingAvailabilityService`
- `ITrainingAvailability`
- `CoachAvailability`
- `Coach`
- `TrainingSessionFacade`

The algorithm performs the following operations:

1. Validates the selected coach identifiers and requested date.
2. Retrieves the corresponding coach records.
3. Establishes the requested day's search boundaries.
4. Intersects existing candidate intervals with each coach's availability blocks.
5. Retains only intervals shared by every selected coach.
6. Sorts the resulting intervals and merges adjacent time blocks.
7. Returns the mutually available time intervals.

For example:

| Coach | Availability |
| --- | --- |
| Coach A | 10:00 AM – 2:00 PM |
| Coach B | 12:00 PM – 4:00 PM |
| Mutual Availability | 12:00 PM – 2:00 PM |

The implementation supports multiple coaches and multiple availability blocks while restricting the results to the requested date. When searching for availability on the current date, elapsed time is excluded.

This functionality reduces the manual coordination required to identify suitable training times and complements the existing scheduling and rescheduling use cases.

## Software Architecture

The application follows an interface-driven, object-oriented architecture that separates business logic, domain modeling, authentication, and application execution.

| Component | Responsibility |
| --- | --- |
| Domain | Represents core entities, data structures, relationships, and domain validation rules |
| Contracts | Defines interfaces governing interactions between application components |
| Service | Implements business logic, repository operations, reporting, and design patterns |
| Auth | Manages staff and player authentication and authenticated user information |
| Menus | Provides role-specific console menus and menu creation |
| Program.cs | Initializes dependencies and demonstrates integrated system functionality |

Constructor-based dependency injection is used throughout the training coordination subsystem to provide services with the dependencies they require.

The use of interface-based contracts allows higher-level components to depend on abstractions rather than directly constructing or depending on concrete implementations.

## Design Patterns

The team incorporated multiple software design patterns to address different architectural challenges within the application.

| Design Pattern | Application | Contributor |
| --- | --- | --- |
| Facade | Simplifies interactions with training coordination services | Andrew Garcia |
| Strategy | Provides interchangeable player performance statistic calculations | Chandler Pritt |
| Factory Method | Supports the creation of role-specific staff menus | Louis Fragapane |
| Singleton | Centralizes jersey number assignment management | Keith Patterson |

### Facade Design Pattern – Andrew Garcia

The Facade pattern is a structural software design pattern that provides a simplified interface for interacting with a collection of related subsystem components.

I selected the Facade pattern initially to support the **Reschedule an Existing Training Session** end-to-end use case.

The anticipated architectural challenge was the increasing complexity of interactions between the client and lower-level classes as the system matured. Without a simplified interface, the client would need to interact directly with multiple service implementations, increasing coupling and making future extensions more difficult to manage.

The Facade pattern addresses this problem by providing a centralized entry point through which the client can access related functionality. Instead of requiring the client to communicate directly with each individual service, the client communicates with the Facade, which delegates requests to the corresponding services.

As the project evolved, the Facade was extended to support all four training coordination use cases.

#### Facade Implementation

The `TrainingSessionFacade` class implements `ITrainingSessionFacade` and receives four service abstractions through constructor-based dependency injection.

| Service Interface | Responsibility |
| --- | --- |
| `ITrainingScheduling` | Creates new training sessions |
| `ITrainingRescheduling` | Modifies existing training sessions |
| `ICoachAvailability` | Establishes coach availability |
| `ITrainingAvailability` | Identifies mutually available training times |

The Facade exposes the following operations:

- `ScheduleSession()`
- `RescheduleSession()`
- `EstablishAvailability()`
- `FindAvailableTimes()`

Each operation delegates its request to the appropriate underlying service. Business logic and validation remain within the responsible service or domain class rather than being transferred into the Facade.

#### Architectural Benefits

- Reduces direct dependencies between the client and subsystem implementations.
- Provides a consistent entry point for training-related operations.
- Preserves separation of responsibilities between individual services.
- Improves readability and maintainability of client-side code.
- Supports the integration of additional training-related functionality.
- Allows individual service implementations to evolve behind established interfaces.

The Facade does not eliminate the underlying business logic. Instead, it simplifies access to that logic while preserving the independent responsibilities of the subsystem components.

## SOLID Design Principles

The project emphasized the application of SOLID principles to improve software maintainability, flexibility, and extensibility.

| Principle | Application |
| --- | --- |
| Single Responsibility Principle | Scheduling, rescheduling, availability management, and availability calculations are implemented through dedicated services. |
| Open/Closed Principle | Interface-based service implementations and interchangeable performance strategies provide extension points for additional functionality. |
| Liskov Substitution Principle | Service contracts establish expected behavior for compatible implementations of shared interfaces. |
| Interface Segregation Principle | Focused interfaces define operations relevant to specific application responsibilities. |
| Dependency Inversion Principle | Higher-level components, including the training Facade, depend on service abstractions rather than concrete implementations. |

The architecture also incorporates encapsulation, domain invariants, constructor-based dependency injection, repository abstractions, and separation of concerns.

## Project Development Methodology

The system was developed incrementally throughout the semester, with each development phase building upon the requirements and architectural decisions established during previous phases.

### 1. Requirements Analysis

- Defined the problem domain and intended users.
- Identified functional requirements.
- Performed noun analysis to identify potential domain entities.
- Established relationships between players, coaches, and positions.

### 2. Object-Oriented Design

- Developed Class-Responsibility-Collaborator (CRC) cards.
- Defined class responsibilities and collaborations.
- Established class invariants and domain validation rules.
- Created UML class diagrams to represent system architecture.

### 3. End-to-End Use Case Implementation

- Defined use case actors, preconditions, primary flows, and failure scenarios.
- Established service contracts and repository interfaces.
- Implemented business logic and domain behavior.
- Integrated use cases into the shared console application.

### 4. Design Pattern Integration

- Identified architectural challenges associated with system growth.
- Selected appropriate structural, behavioral, and creational design patterns.
- Refined existing classes and service interactions.
- Updated UML diagrams to reflect architectural changes.

### 5. Final System Integration

- Extended existing functionality through additional end-to-end use cases.
- Integrated independently developed features into the shared application.
- Updated CRC cards and UML documentation.
- Demonstrated system behavior through console-based execution.
- Presented the completed project and its architectural design.

## System Design Documentation

The repository includes design artifacts created throughout the development lifecycle, including CRC cards, UML class diagrams, sequence diagrams, and written design reflections.

### Final System Architecture

![Final System UML Class Diagram](UML%20Diagrams/OOP%20Final%20Project%20UML.png)

### Training Coordination Subsystem – Andrew Garcia

The following artifacts document the progression of my individual contributions and the final design of the training coordination subsystem:

| Artifact | Description |
| --- | --- |
| [Initial Training Subsystem UML](UML%20Diagrams/Test-2-Memo-UML-Andrew.drawio.png) | Initial architecture supporting training session scheduling |
| [Facade Integration UML](UML%20Diagrams/Test-3-Memo-UML-Andrew.drawio.png) | Updated architecture incorporating the Facade design pattern |
| [Final Training Subsystem UML](UML%20Diagrams/Final-Project-UML-Andrew.drawio.png) | Extended architecture supporting all four training coordination use cases |
| [Initial CRC Cards](CRC%20Cards/Test-2-CRC-Andrew.drawio.png) | Class responsibilities and collaborations for the initial training subsystem |
| [Final CRC Cards](CRC%20Cards/Final-Project-CRC-Andrew.drawio.png) | Updated responsibilities and collaborations for the final use cases |

### Final Project Presentation

The [final project presentation](Final%20Project%20Presentation.pdf) summarizes the overall system, intended users, primary use cases, UML class architecture, and selected feature sequence diagrams.

## Application Demonstration

![Football Roster Management System Demonstration](FinalShowing.gif)

The console application demonstrates integrated roster management, training coordination, authentication, performance evaluation, academic reporting, and other system workflows using demonstration data.

## Technologies and Technical Skills

| Technology | Application |
| --- | --- |
| C# | Object-oriented application development |
| .NET 8.0 | Application framework and execution environment |
| LINQ | Collection filtering, querying, and transformation |
| Git | Version control and collaborative development |
| GitHub | Source code management and project documentation |
| UML | Class architecture and object interaction modeling |
| Draw.io | Creation of UML diagrams and CRC documentation |
| CSV | Structured roster data export |

### Technical Concepts Demonstrated

- Object-Oriented Programming
- SOLID Design Principles
- Dependency Inversion
- Constructor-Based Dependency Injection
- Interface-Driven Development
- Encapsulation and Abstraction
- Software Design Patterns
- Repository Abstractions
- Domain Modeling
- Class Invariants
- Input Validation and Exception Handling
- Interval-Intersection Algorithms
- Collection Processing and LINQ
- Requirements Analysis
- End-to-End Use Case Development
- Collaborative Software Engineering

## Repository Structure

| Directory or File | Description |
| --- | --- |
| `Auth/` | Staff and player authentication components |
| `Contracts/` | Service and repository interfaces |
| `Domain/` | Domain entities, data structures, and validation rules |
| `Menus/` | Role-specific console menus and menu factories |
| `Service/` | Business logic, repositories, and design pattern implementations |
| `CRC Cards/` | Class responsibilities and collaboration documentation |
| `UML Diagrams/` | System and subsystem class architecture diagrams |
| `Sequence Diagrams/` | Documentation of system interactions |
| `Program.cs` | Application entry point, dependency initialization, and demonstrations |
| `ITCS 3112 Project.csproj` | .NET project configuration |
| `Test1Memo.md` | Initial requirements analysis and object-oriented design documentation |
| `Test2Memo.md` | Use case development and implementation documentation |
| `FinalMemo.md` | Additional project use case documentation |
| `FinalShowing.gif` | Application demonstration |
| `Final Project Presentation.pdf` | Final collaborative project presentation |
| `README.md` | Project overview, architecture, and individual contributions |

## Running the Project

### 1. Prerequisites

Install the following software:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Git
- A compatible development environment, such as JetBrains Rider, Visual Studio, or Visual Studio Code

### 2. Clone the Repository

`git clone https://github.com/andrew-garcia-UNCchar/3112-Football-Roster-Management-System.git`

`cd 3112-Football-Roster-Management-System`

### 3. Restore Dependencies

`dotnet restore`

### 4. Build the Application

`dotnet build`

### 5. Run the Application

`dotnet run`

The application begins with a staff authentication demonstration using accounts initialized in `Program.cs`. Subsequent console output demonstrates integrated project use cases.

The application uses demonstration data and does not require an external database.

## Practical Applications

The Football Roster Management System demonstrates how object-oriented software can support organizational decision-making and reduce manual administrative work.

Potential applications include:

- Improving coordination between coaching staff.
- Reducing the manual effort required to identify mutually available training times.
- Centralizing player performance and eligibility information.
- Supporting position-specific performance evaluations.
- Improving consistency in roster and jersey number administration.
- Generating structured reports for administrative decision-making.
- Exporting roster information for subsequent data analysis.

Although the application was developed around football team administration, its architectural concepts could be adapted to other athletic programs or organizations requiring personnel management, scheduling, availability coordination, and performance tracking.

## Limitations and Future Improvements

### Current Limitations

- The application primarily operates through a console-based demonstration.
- Repositories use in-memory storage rather than persistent database storage.
- Authentication relies on demonstration accounts rather than a production-grade identity management system.
- The console authentication demonstration does not constitute application-wide enforcement of access permissions.
- Training session availability checks validate a scheduled point in time rather than a complete session duration.
- Mutual availability calculations consider declared coach availability but do not subtract existing training bookings.
- The project relies primarily on demonstration scenarios rather than a dedicated automated testing suite.

### Potential Improvements

- Introduce persistent database storage using SQL and Entity Framework Core.
- Develop a graphical or web-based user interface.
- Implement production-grade authentication and authorization.
- Add training session durations and comprehensive scheduling conflict detection.
- Incorporate player availability and facility availability into scheduling decisions.
- Extend the availability algorithm to recommend suitable training session durations.
- Introduce automated unit and integration testing.
- Develop analytical dashboards for player performance and training participation.
- Expand reporting capabilities through additional structured data exports.

These improvements represent potential extensions rather than functionality currently implemented within the application.

## Lessons Learned

This project demonstrated the importance of designing software around clearly defined responsibilities, established contracts, and meaningful domain abstractions.

My work on the training coordination subsystem provided practical experience in translating functional requirements into interconnected services, implementing domain validation, developing interval-based algorithms, and applying structural design patterns to manage increasing architectural complexity.

The implementation of the Facade pattern reinforced the importance of reducing client coupling without sacrificing the independent responsibilities of lower-level services. Extending the original scheduling and rescheduling functionality to incorporate coach availability also demonstrated how modular design can support new requirements without requiring a complete architectural redesign.

Working within a shared codebase provided additional experience in collaborative software development, version control, architectural consistency, feature integration, and technical documentation.

The completed application represents the progression from initial requirements analysis to the implementation of a modular, extensible, object-oriented software system.

## Project Attribution

Originally developed collaboratively by Andrew Garcia, Chandler Pritt, Louis Fragapane, and Keith Patterson.

University of North Carolina at Charlotte

ITCS 3112 – Design and Implementation of Object-Oriented Systems

Fall 2026

This portfolio repository documents the collaborative application while highlighting the individual training coordination, software architecture, and design pattern contributions of Andrew Garcia.

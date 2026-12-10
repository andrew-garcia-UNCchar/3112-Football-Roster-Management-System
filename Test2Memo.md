# Test 2 Memo
## System Actors and Selected Use Cases
Actor, Actor Type, Use Case

Player Status, System-internal actor/client, Tracks the players staus such as injured, recovering, healthy

Head Coach, External actor, Giving students a performance grade and being able to change it

Player Dashboard, System-internal actor/client, Allows the viewing of player information, player status, and current performance grade

Training Scheduler, External actor, Grouping coaches, students, and times for training sessions

## Use Case Specifications
### Use Case 1 - Schedule a Training Session
Actor: Training Scheduler

Goal: To schedule a training session by selecting one or more coaches, one or more players, and a data and time.

Trigger: Training Scheduler is called from Program to create a new training session.

Preconditions:

- The selected group of coaches and players must exist in the system.
- At least one coach and one player must be selected.
- A valid future date and time must be given.

Primary Flow:
1. Training Scheduler requests to schedule a new training session through Program.
2. The client identifies one or more coaches and one or more players to participate in the session.
3. The client specifies the data and time of the session.
4. The system verifies that there is a valid minimum input for both coaches and players. The system verifies that
   the selections exist. The system verifies that the inputted data and time is valid.
5. The system creates and stores the training session with associated participants and scheduled time.
6. The system displays a confirmation of the training session along with the date, time, coaches, and players

Failure Flow:

- If either no coaches or players are selected, the system must reject the request and display a corresponding error message.
- If a selected coach or players does not exist in the system, the system must reject the request and display a corresponding error message.
- If the selected date and time are invalid or scheduled for a past date and time, the system must reject the request and display a corresponding error message.
- The system must not save a training session when the request is rejected.

Postconditions:

- After a successful request, a new training session is created and stored.
- A session contains the selected coaches, players, and scheduled data and time.
- The system displays a confirmation of the scheduled training session.
- Existing player and coach objects must remain unchanged.


### Use Case 2 - Assign a Player Performance Grade

Actor: Head Coach (external actor)

Goal: Record the head coach's overall assessment of a player as a 0-100 score with a letter grade, so that the player's current grade is stored and can be retrieved later.

Trigger: The Head Coach requests, through Program.cs, that a performance grade be assigned to a specific player.

Preconditions:

- The player exists in the system (registered with IPlayerService).
- The student ID is a positive number.
- The grade is provided (not null).
- The grade's score is between 0 and 100, inclusive.

Primary Flow:
1. The Head Coach asks Program.cs to assign a grade to a player, supplying the player's student ID and a score.
2. Program.cs creates a PerformanceGrade from the score. PerformanceGrade validates that the score is between 0 and 100 and derives the letter grade.
3. Program.cs calls AssignGrade on IPerformanceGradeAssigner with the student ID and the grade.
4. PerformanceGradeService verifies the student ID is positive and asks IPlayerService for the player to confirm the player exists.
5. PerformanceGradeService passes the grade to IPerformanceGradeRepository, which stores it as the player's current grade, replacing any earlier grade.
6. Program.cs calls GetGrade on IPerformanceGradeReader with the student ID to read the stored grade back.
7. Program.cs displays the player's name, numeric score, and letter grade as confirmation.

Failure Flow:

- If the score is outside 0-100, PerformanceGrade rejects it by throwing ArgumentOutOfRangeException. No grade is stored.
- If the grade is null, the service rejects the request by throwing ArgumentNullException. No grade is stored.
- If the student ID is not positive, or no player with that ID exists, the service rejects the request by throwing ArgumentException. No grade is stored and any existing grade is unchanged.
- In every failure case, Program.cs catches the exception and displays an error message. The service itself does not write to the console.

Postconditions:

- The player's current grade is the grade that was assigned.
- Any grade the player previously had is replaced. No history of earlier grades is kept.
- Reading the player's grade through IPerformanceGradeReader returns the newly assigned grade.
- The Player object and all other players' grades are unchanged.
- If the player had no grade before, they now have one; if the request was rejected, nothing has changed.

### Use Case 3 - View the Player Dashboard

Actor: PlayerDashboardService (system-internal actor/client of IPerformanceGradeReader)

Goal: Build a dashboard for every player showing the player's information, current status, and current performance grade, so the head coach can review the roster in one place. The dashboard needs the grade, which is owned by the performance grade service, so it must collaborate with that service rather than read its own data.

Trigger: A caller (Program.cs in the demonstration) requests GetAllDashboards on IPlayerDashboardService, which starts PlayerDashboardService's need for player information and grades.

Preconditions:

- PlayerDashboardService was constructed with non-null IPlayerReader and IPerformanceGradeReader collaborators.
- Every managed player has a positive student ID.
- Zero or more players may exist.

Primary Flow:
1. A caller requests the dashboards by calling GetAllDashboards on IPlayerDashboardService.
2. PlayerDashboardService asks IPlayerReader for all managed players.
3. For each player, PlayerDashboardService asks IPerformanceGradeReader for the player's current grade by student ID. The grade service confirms the player exists and retrieves the stored grade.
4. If no grade has been assigned, the grade is null, and the dashboard shows "Not graded".
5. PlayerDashboardService creates a PlayerDashboard for each player from the player's student ID, name, email, phone number, eligibility, position title, coach name, status, and grade. PlayerDashboard validates its own required values.
6. PlayerDashboardService returns the dashboards as a read-only list in the same order as the players.
7. Program.cs displays each player's name, ID, status, grade (or "Not graded"), position, coach, eligibility, email, and phone number.

Failure Flow:

- If no players exist, this is not a failure. An empty list is returned and nothing is shown.
- If a managed player has a non-positive student ID, or a player is removed while the dashboards are being built, a collaborator throws ArgumentException. The exception propagates and no partial list is returned.
- If either collaborator is null when PlayerDashboardService is constructed, an ArgumentNullException is thrown and the service is not created.
- In every failure case, no player or grade is modified. The service does not write to the console; Program.cs is responsible for catching the exception and displaying an error message.

Postconditions:

- The returned list has one dashboard per managed player, reflecting each player's name, status, and grade as of the call.
- A player with no grade has a null grade, and the dashboard shows "Not graded".
- Each dashboard is an immutable snapshot; later changes to a player or grade do not alter dashboards already returned.
- Player objects, player statuses, and all grades are unchanged.

### Use Case 4 - Track Player Status
Actor: Head Coach
Goal: Update and filter player availability statuses to maintain real-time health and availability tracking across the roster
Trigger: A head coach or athletic trainer requests through program.cs to update a player's status or retrieve a list of players matching the given status

Preconditions:
- The player exists in the system (registered with IPlayerService/PlayerRepository)
- The student ID provided is a valid integer representing an existing player
- The status provided is a valid PlayerStatus enum value (Healthy, Injured, Recovering, Inactive)

Primary Flow (Update Status)
- The client requests to update a players availability status through Program.cs, supplying the student ID and new PlayerStatus
- Program.cs calls UpdatePlayerStatus(studentID, status) on IPlayerService
- PlayerRepository invokes SetStatus(status) on the domain Player instance, mutating its encapsulated Status property
- Program.cs displays a confirmation message showing the player's updated status

Primary Flow (Filter Player by Status)
- The client requests a list of all players matching a specific status
- Program.cs calls GetPlayersByStatus(status) on IPlayerService
- PlayerRepository filters its internal player collection and returns all matching player instances
- Program.cs iterates through the returned collection and displays each matching player's name, student ID, and status

Failure Flow
- If no player exists with the specified student ID, PlayerRepository throws and ArgumentException
- The system rejects the status update request, ensuring no player status is modified, and program.cs catches the exception to display an error message

Postconditions
- The targeted player's status property is updated to the newly assigned PlayerStatus
- All other player properties and other players records remain unchanged
- Querying GetPlayersByStatus for that status accurately includes the updated player

## Responsibility and Collaboration Traces
### Use Case 1 - Schedule a Training Session
Training Scheduler → Program.cs → ITrainingScheduling → TrainingSchedulingService → IPlayerService → PlayerRepository
→ Player → TrainingSchedulingService → Coach Objects → TrainingSchedulingService → TrainingSession →
TrainingSchedulingService → ITrainingSessionRepository → TrainingSessionRepository → TrainingSchedulingService →
Program.cs → Confirmation

### Use Case 2 - Assign and Retrieve a Performance Grade
Coach → Program.cs → IPerformanceGradeAssigner → PerformanceGradeService → IPlayerService → PlayerRepository → Player
→ PerformanceGradeService → PerformanceGrade → IPerformanceGradeRepository → PerformanceGradeRepository →
PerformanceGradeService → Program.cs → Grade Confirmation

Coach → Program.cs → IPerformanceGradeReader → PerformanceGradeService → IPlayerService → PlayerRepository
→ Player → PerformanceGradeService → IPerformanceGradeRepository → PerformanceGradeRepository →
PerformanceGradeService → Program.cs → Grade Display

### Use Case 3 - View the Player Dashboard
Program.cs → IPlayerDashboardService → PlayerDashboardService → IPlayerReader → PlayerRepository → Player objects
→ PlayerDashboardService → IPerformanceGradeReader → PerformanceGradeService → IPlayerService → PlayerRepository
→ Player → PerformanceGradeService → IPerformanceGradeRepository → PerformanceGradeRepository →
PerformanceGradeService → PlayerDashboardService → PlayerDashboard → PlayerDashboardService → Program.cs → Dashboard Display

### Use Case 4 - Track Player Status
Update Player Status:
Coach → Program.cs → IPlayerService → PlayerRepository → FindPlayerOrThrow → Player → SetStatus() → Program.cs → Status Update Confirmation

Filter Players by Status:
Coach → Program.cs → IPlayerService → PlayerRepository → GetPlayerByStatus → Player → Program.cs → Status Roster Display

## SOLID Design Reflection

### S - Single Responsibility
The scheduling use case is split across `TrainingSchedulingService`, which a training scheduler could ask to change how sessions are requested and accepted, and `TrainingSession`, which owns what makes a session valid. The grade use case follows the same pattern: `PerformanceGradeService` coordinates assigning and reading grades for the head coach, while `PerformanceGrade` owns the 0-100 range and letter rules. `PlayerDashboardService` only combines player information, status, and grade into a dashboard, and `PlayerDashboard` owns its own validity and the "Not graded" text. Storage belongs to the repositories alone, and `Program.cs` handles wiring and console output, so no service writes to the console.

Because of this split, domain rules stay in domain objects: `PerformanceGradeService` never checks the score range, since `PerformanceGrade` rejects invalid scores itself. Two spots are less clean and were accepted: `TrainingSchedulingService` holds the list of available coaches, and `PlayerRepository` combines storage with the unique-ID rule. Both are reasonable for a small in-memory system.

### O - Open/Closed
Every service receives its collaborators as interfaces through its constructor, so low-level details can be swapped without modifying high-level logic. The in-memory `TrainingSessionRepository` and `PerformanceGradeRepository` could be replaced with persistent versions, and `PlayerDashboardService` could take a different `IPerformanceGradeReader`, by changing only the wiring in `Program.cs`. We used composition and interfaces, not inheritance, because no use case has variants of one behavior. The limit is that new dashboard fields, statuses, or session rules still require changing `PlayerDashboard`, `PlayerStatus`, or `TrainingSession`.

### L - Liskov Substitution
The project has no meaningful class hierarchy, so we analyzed the interfaces with documented contracts. The current implementations honor them: `TrainingSessionRepository` stores each session once, rejects duplicate IDs, and returns a snapshot, while `PerformanceGradeRepository` replaces the old grade and returns null when none exists. Implementations that would compile but break substitutability:
- An `IPerformanceGradeRepository` that returns `new PerformanceGrade(0)` instead of null weakens the postcondition, so the dashboard would show "0 (F)" instead of "Not graded".
- An `IPerformanceGradeReader` that returns null for a nonexistent player changes the documented failure behavior, so the dashboard would silently hide an invalid player.
- An `ITrainingSessionRepository` that returns its internal list from `GetAll()` violates the snapshot guarantee.

### I - Interface Segregation
Each interface serves one client role: `ITrainingScheduling` and `IPlayerDashboardService` each have a single operation, and the grade use case is split into `IPerformanceGradeAssigner` (write) and `IPerformanceGradeReader` (read). `PerformanceGradeService` implements both, but the dashboard depends only on the reader. `IPlayerService` originally mixed lookup, CRUD, and status operations, so we extracted `IPlayerReader` (`GetPlayer`, `GetAllPlayers`) and made `IPlayerService` extend it, which left existing clients unchanged. Remaining gap: `TrainingSchedulingService` and `PerformanceGradeService` still depend on `IPlayerService` though they only call `GetPlayer`, and could be narrowed to `IPlayerReader`.

### D - Dependency Inversion
`TrainingSchedulingService`, `PerformanceGradeService`, and `PlayerDashboardService` all receive their collaborators through constructors as interfaces (`IPlayerService`, `IPlayerReader`, `ITrainingSessionRepository`, `IPerformanceGradeRepository`, `IPerformanceGradeReader`) and never construct a concrete class. Services reach each other only through interfaces; for example, the dashboard gets grades through `IPerformanceGradeReader`, never through `PerformanceGradeRepository`. `Program.cs` is the composition root and the only place that creates the concrete repositories and services. Caveats: `Program.cs` gets the grade reader by casting the assigner, and services depend directly on domain classes such as `Player` and `TrainingSession`, which we accepted as the stable core rather than replaceable details.
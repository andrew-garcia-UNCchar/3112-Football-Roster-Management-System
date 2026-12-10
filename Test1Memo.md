# Test 1 Memo
## Complete Noun and Noun-Phrase Inventory
Tim Albin, Head Coach of The UNC Charlotte Football Team
, UNC Charlotte Football Team
, Team Roster
, Coaches
, Players
, Position(s)
, University Email
, Name
, Phone Number
, Eligibility to Play
, Transcription
, GPA
, Courses
, Graduation Date
## Keep as a Class
Coaches
, Players
, Positions
## Reclassify as an Attribute
University Email
, Name
, Phone Number
Eligibility to Play
## Remove with Reasoning
Transcription, GPA, Courses, Graduation Date,
the problem statement defines these attributes as examples of features not to include in the system.
<br></br>
Tim Albin,
Tim Albin is an actor in this scenario.
<br></br>
UNC Charlotte Football Team,
the football team is composed of players and coaches. The addition of a football team class would be one, redundant and
two, out of the scope of this problem.
<br></br>
Team Roster,
like “UNC Charlotte Football Team”, the team roster is composed of already chosen noun/ noun-phrases. The implementation
of a “Team Roster” class would be redundant. 
## Selected Domain Objects and CRC Cards
Coach, Player, and Position are the selected domain objects.

Completed CRC Cards can be found in 'Test1Memo_CRC_Card_Handout.drawio.png'.
## Class Invariants and Enforcement

### Coach
A coach must always have a non-empty name, a valid university email format, a valid phone number, and exactly one assigned position.

The Coach constructor establishes the required contact information. `setContactInfo()` and `setPosition()` validate before modification.

### Position
A position must always have a non-empty position title, must have exactly one coach responsible for it, and must keep an
accurate list of all players currently assigned to it.

The Position constructor establishes the position title. `setCoach()` validates the coach assignment, and `addPlayer()` /
`removePlayer()` keep the roster of assigned players in sync as players change position.

### Player
A player must always have a studentId, valid name, university email, phone number, eligibility status, one assigned coach, and one assigned position.

The Player constructor establishes the required information. `setPosition()` and `setCoach()` validate before modification.

## CRUD Service and Service Invariants
Player will have an in-memory CRUD service. PlayerService will be the supporting class.
Create: will take in a player as input and add a new player to the collection.
Read: retrieve one player by their studentID, and retrieve all players currently in the collection.
Update: locates the player by their ID, then changes the object by calling the supported methods.
Delete: deletes by using studentID, only if the player satisfies deletion preconditions.

Player has to know the ID of coaches.

### Service Invariants
- No two players can have the same StudentID. Throw an error if the ID already exists or is null.
- A player can only enter or leave the collection by AddPlayer or RemovePlayer — no other code path may add or remove a player.
- All methods handle not-found behavior or null input for studentID consistently across Create, Read, Update, and Delete.
- PlayerService does not duplicate Player's own validation (name, email, phone, eligibility format, etc.); it only enforces
rules that require awareness of the whole collection, such as ID uniqueness and coordinating a coach ID reference when
a player's coach is updated.

### Class Invariant vs. Service Invariant
Player's invariant (studentId, name, email, phone, eligibility, one coach, one position must always be present and valid)
is enforced by the Player class itself, inside its constructor and its state-change methods. PlayerService's invariants 
(unique studentIDs, controlled add/remove access, consistent not-found handling) are enforced by PlayerService, and only
make sense when looking at the collection as a whole — no single Player object could check for a duplicate ID or know 
whether another player already exists. Player validates itself; PlayerService locates and coordinates across all players.

## UML Class Diagram
Name of the UML file is Project UML Diagram.drawio.png

## Program.cs Demonstration Results
Output can be found in "Project CRUD output.png"
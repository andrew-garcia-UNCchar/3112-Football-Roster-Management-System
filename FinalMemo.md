## Chandler Pritt – Use Cases

### Use Case 1: Assign a Player Performance Grade
- **Purpose:** Let a coach record how well a player performed.
- **Initiating actor:** Head Coach
- **Description:** The coach enters a student ID and a score from 0 to 100. The system confirms the player exists, creates the grade with its letter grade, and stores it as the player's current grade. Each saved grade is also recorded in the player's grade history.
- **Expected outcome:** The coach sees the player's name, score and letter grade. An invalid score, a non-positive ID or an unknown player shows an error and nothing is stored.

### Use Case 2: View a Player's Grade History and Performance Stats
- **Purpose:** Let a coach review a player's past grades and see how they are performing overall.
- **Initiating actor:** Head Coach or Position Coach
- **Description:** The coach enters a student ID. The system confirms the requester is a coach, retrieves the player's grade history, and calculates the low, high, average and current grades. Each calculation is its own strategy (Strategy pattern), so new statistics can be added without changing the report service.
- **Expected outcome:** The coach sees the dated grade history and the calculated statistics, or "No grade" if the player has never been graded. A non-coach requester, an invalid ID or an unknown player shows an error.

### Use Case 3: View a Position-Group Performance Summary
- **Purpose:** Let a coach see how an entire position group is performing and how many players are available.
- **Initiating actor:** Head Coach or Position Coach
- **Description:** The coach selects a position. The system finds the players assigned to that position, reads each player's current grade (their latest grade) and health status, and calculates the group's numbers.
- **Expected outcome:** The coach sees the average, highest and lowest grade, the number of ungraded players, and a count of players by status. A position with no players shows a count of zero, and a non-coach requester shows an error.

### Use Case 4: Compare Two Players for a Starting Spot
- **Purpose:** Help a coach decide between two players at the same position.
- **Initiating actor:** Head Coach
- **Description:** The coach selects two players. The system confirms the requester is a coach, that both players exist, and that they share a position. It then reads each player's current grade, grade trend (latest grade compared with the previous one) and health status.
- **Expected outcome:** The coach sees the two players side by side, with who leads in grade, trend and availability, or "No clear leader" on a tie. A non-coach requester, the same player twice, an unknown player, or players at different positions shows an error and nothing is compared.

## Keith Patterson - Use Cases
### Track player health status (Injured, Recovering, Healthy)
- **Initiating actor/trigger:** Coach
- **Description:** Allows coaching staff to select a specific player and update their physical status.
- **Result:** Records the updated health status and immediately updates team availability rosters, preventing injured players from being slotted into active game line-ups
### Track player eligibility (years left)
- **Initiating actor/trigger:** Academic Advisor
- **Description:** The system logs each player’s college years, redshirt status, and remaining years of eligibility.When credit hour benchmarks or season participation caps are reached, the system updates the player’s remaining eligible seasons
- **Result:** The system outputs an up to date eligibility report highlighting players with remaining years, approaching exhaustion of eligibility, or pending flags
### Track player academic standing
- **Initiating actor/trigger:** Academic Advisor
- **Description:** The system logs GPA as it tracks academic risk indicators like failing below minimum credit thresholds
- **Result:** Early-warning flags and weekly academic progress reports are generated as a read only for coaches and staff, ensuring academic intervention before a player loses eligibility due to unsatisfactory gpa.
### Track player uniform number assignments
- **Initiating actor/trigger:** Academic Advisor
- **Description:** The system validates that the requested number is currently available within the teams roster constraints. Once validated, the system links the number to the players profile for that season or time period.
- **Result:** The number is successfully assigned and linked to the players profile, the number’s status is changed to assign.

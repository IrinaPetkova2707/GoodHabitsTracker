# GoodHabitsTracker

**GoodHabitsTracker** is an ASP.NET Core MVC web application for building and tracking daily habits, maintaining streaks, and participating in community challenges.

## Project Concept

The goal of **GoodHabitsTracker** is to provide a clean, structured, and distraction-free way for users to build positive routines. Users create personal habits organized by category, log their daily completions, track consecutive streaks automatically, and stay motivated through time-limited community challenges. Administrators manage available challenges through a dedicated `Admin` area.

## Features

- **User Authentication & Roles:** Powered by ASP.NET Core Identity with `User` and `Administrator` roles. Identity pages (`Login`, `Register`, etc.) share the main application layout via `Areas/Identity/Pages/_ViewStart.cshtml`.
- **Habits Management (CRUD):** Create, view, edit, and soft-delete personal habits organized by category, with a direct `Delete` action on the habits listing page.
- **Daily Tracking & Streaks:** Toggle daily completion logs (with optional notes) and automatically calculate the current streak. Future dates are prevented.
- **Search, Filtering, Sorting & Pagination:** Browse habits by search term, category, sorting (`Newest`, `Title`, `LongestStreak`), and paginated results (6 items per page).
- **Community Challenges:** Browse challenges, join or leave them, track day-by-day progress with a progress bar, start date, target end date, and remaining days. Marking a challenge as completed is enforced on the server and unlocked only after the full duration has elapsed.
- **Dashboard & Statistics:** Overview of habit activity and progress powered by `IStatisticsService` / `DashboardService`.
- **Admin Area:** Dedicated `Admin` MVC Area for administrators to create and delete challenges.
- **Custom Error Handling & Legal Pages:** Friendly custom error pages for `404 Not Found` (`Views/Error/NotFound.cshtml`) and `500 Server Error` (`Views/Error/ServerError.cshtml`), plus a `Privacy Policy` page (`Views/Home/Privacy.cshtml`).
- **Modern UI/UX:** Custom CSS theme (`wwwroot/css/site.css`) layered on top of responsive Bootstrap styling.

## Design Decisions

- **Layered Architecture (Separation of Concerns):** Data access, business logic, view models, presentation, and tests are separated into distinct projects to keep controllers thin, improve maintainability, and simplify unit testing.
- **Dedicated ViewModels:** Entity models are never bound directly to Razor views or controller actions, preventing over-posting attacks and decoupling UI requirements from database schemas.
- **Soft Delete for Habits:** Deleting a habit marks it as deleted instead of removing historical records from the database, preserving data integrity.
- **Server-Side Challenge Completion Enforcement:** The UI disables premature completion, and `ChallengeService.CompleteAsync` re-validates the elapsed duration on the server to prevent parameter tampering.
- **Shared Layout for Identity Pages:** Overriding `Layout` in `Areas/Identity/Pages/_ViewStart.cshtml` keeps authentication pages visually consistent with the rest of the application without unnecessarily scaffolding all default Identity views.
- **InMemory EF Core for Unit Tests:** Fast, isolated unit tests verify service-layer logic without requiring a live SQL Server instance.

## Architecture & Layers

The solution follows a layered architecture with Dependency Injection:

- **DataLayer:** EF Core `ApplicationDbContext`, entity models (`Habit`, `Category`, `HabitLog`, `Challenge`, `UserChallenge`, `ApplicationUser`), and database seeding (`DbInitializer`).
- **ViewModelsLayer:** Separate ViewModels and query models (including `AllHabitsQueryModel`, `ChallengeAllViewModel`, and the `HabitSorting` enum).
- **ServicesLayer:** Business logic interfaces and implementations injected into controllers.
- **GoodHabitsTracker.Web:** ASP.NET Core MVC presentation layer containing 5 controllers (`HomeController`, `HabitsController`, `ChallengesController`, `ErrorController`, and `Areas/Admin/Controllers/HomeController`), 15+ Razor views (including partial views, Admin area views, and custom error pages), and static assets.
- **GoodHabitsTracker.Tests:** NUnit unit test project using EF Core InMemory database.

## Services

- **IHabitService / HabitService:** Handles habit CRUD operations, soft deletion, ownership verification, daily log toggling, streak calculation, search, filtering, sorting, and pagination.
- **IChallengeService / ChallengeService:** Manages listing community challenges, participant counts, joining/leaving, progress calculation (`JoinedOn`, `EndDate`, `CompletedDays`), and duration-enforced completion.
- **IStatisticsService / DashboardService:** Provides aggregated dashboard statistics and habit activity summaries.

## Validation & Security

- **Input Validation:** Client-side and server-side validation using Data Annotations and `ModelState` checks.
- **CSRF Protection:** `[ValidateAntiForgeryToken]` applied on state-changing POST actions.
- **Authorization:** Role-based access control using `[Authorize]` and `[Authorize(Roles = "Administrator")]`.
- **XSS & SQL Injection Protection:** Automatic Razor HTML encoding and parameterized queries via Entity Framework Core.
- **Ownership & Business Rule Enforcement:** Users can only view, edit, or delete their own habits, and challenge completion cannot be bypassed before the required duration has passed.

## Database Seeding & Test Accounts

On application startup, `DbInitializer.SeedAsync` automatically seeds:
- Default habit categories.
- Initial sample challenges.
- Default administrator account assigned to the `Administrator` role:
  - **Email:** `admin@goodhabits.com`
  - **Password:** `Admin123!`

Standard users can register a new account directly via `/Identity/Account/Register`.

## Setup & How to Run

1. Clone the repository and open the solution folder:
   ```bash
   git clone <repository-url>
   cd GoodHabitsTracker
   ```
2. Check the connection string in `GoodHabitsTracker.Web/appsettings.json` and ensure it points to your local SQL Server instance (e.g., `Server=.;Database=GoodHabitsTracker;Trusted_Connection=True;MultipleActiveResultSets=true`).
3. Apply EF Core migrations in Visual Studio Package Manager Console:
   ```powershell
   Update-Database
   ```
4. Start the application:
   - In Visual Studio: press `F5` (or `Ctrl + F5`).
   - Or via CLI:
     ```bash
     dotnet run --project GoodHabitsTracker.Web
     ```

## Unit Tests & Test Coverage

Unit tests are written with **NUnit** and **Microsoft.EntityFrameworkCore.InMemory**, covering core business logic with over 65% service-layer coverage:

- **HabitServiceTests:** Habit CRUD, ownership checks, soft delete, daily log toggling, streak calculation, search, filtering, sorting, and pagination.
- **ChallengeServiceTests:** Listing challenges, joining/leaving, preventing duplicate joins, and enforcing challenge duration before completion.

Run all tests in Visual Studio (**Test → Run All Tests** / `Ctrl + R, A`) or via CLI:
```bash
dotnet test
```
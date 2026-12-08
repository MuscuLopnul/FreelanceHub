# FreelanceHub

FreelanceHub is an ASP.NET Core MVC web application for finding freelance projects and connecting clients with freelancers.
A client publishes a project, a manager approves it, freelancers send proposals, and the client chooses one freelancer.
When the work is done, the client completes the project and leaves a review.

This project was built as the ASP.NET Advanced course project.


## Demo video

A short silent demo with Bulgarian captions showing the main features: https://youtu.be/MLif-pwasQU

## Main features

- Register, log in and log out (ASP.NET Core Identity). On registration the user chooses to be a **Client** or a **Freelancer**.
- Roles: `User`, `Client`, `Freelancer`, `Manager`, `Administrator`.
- **Client**: create, edit and delete own projects, see the proposals for a project, open the profile of a freelancer, accept or reject proposals, complete a project and leave a review.
- **Freelancer**: search open projects, send a proposal, follow the status of own proposals and projects (**My Proposals**), create and edit own profile (**My Profile**).
- **Manager** (Project Management area): approve or reject new projects.
- **Administrator** (User Management area): give or remove the Manager role. The administrator has no client or freelancer pages.
- **Search** of open projects by title and by category, with pagination (6 projects per page).
- **Chat** between a client and a freelancer in real time (SignalR).
- Project statuses: `Pending`, `Open`, `InProgress`, `Completed`, `Rejected`.
- Proposal statuses: `Pending`, `Accepted`, `Rejected`.
- Soft delete of projects.
- Server-side and client-side validation.
- Custom 404 and 500 error pages.
- Seed data: categories, roles, demo users and demo projects.

### Project lifecycle

1. The client creates a project. Status: `Pending`.
2. The manager approves it (`Open`) or rejects it (`Rejected`). A pending or rejected project can be edited by the client and goes back to `Pending`.
3. A freelancer sends one proposal for an open project.
4. The client reads the proposals, can open the profile of each freelancer and accepts one proposal. The proposal becomes `Accepted`, the other pending proposals become `Rejected`, the freelancer is assigned to the project and the project becomes `InProgress`.
5. The client completes the project (`Completed`) and can leave one review for the freelancer.

## Technologies

- C# and ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10
- Microsoft SQL Server (MSSQLLocalDB)
- ASP.NET Core Identity
- SignalR
- Razor views with a shared layout, partial views and sections
- Bootstrap 5 and jQuery Validation
- Repository pattern and Dependency Injection
- NUnit, Moq and EF Core InMemory for the unit tests

## Project structure

| Project | What it contains |
| --- | --- |
| `FreelanceHub.Web` | controllers, Areas (Admin, Manager), Razor views, `wwwroot`, `Program.cs` |
| `FreelanceHub.Web.ViewModels` | view models with validation attributes |
| `FreelanceHub.Services.Core` | business logic behind interfaces (`IProjectService`, `IProposalService`, `IReviewService`, `IProfileService`, `IUserService`) |
| `FreelanceHub.Data` | `ApplicationDbContext`, entity configurations, migrations, generic repository, seeding |
| `FreelanceHub.Data.Models` | entity models |
| `FreelanceHub.Common` | enums and validation constants |
| `FreelanceHub.Chat` | SignalR hubs for the chat |
| `FreelanceHub.Services.Tests` | unit tests |

Controllers are thin: they call the services and return views. The business rules are in the services, and the services use a generic repository (`IRepository<T>`).

### Entities

- `ApplicationUser` - the Identity user with first name, last name and registration date.
- `Category` - the category of a project (9 categories are seeded).
- `Project` - title, description, budget, deadline, status, client, assigned freelancer and soft delete flag.
- `Proposal` - message, price and status of a freelancer for a project.
- `Review` - rating (1 to 5) and comment of the client for the freelancer. One review per project.
- `FreelancerProfile` - profession, description, skills, portfolio link and hourly rate. One profile per freelancer.
- `ChatSession` - the chat between a client and a freelancer.

The models `SavedProject` and `Report` exist in the database but do not have pages yet.

## Security

- Every action is protected with `[Authorize]` and the needed role.
- All POST actions use `[ValidateAntiForgeryToken]` (protection against CSRF).
- Ownership is checked in the services: a client works only with own projects and a freelancer sees only own proposals. For other users the page returns 404, so changing an id in the address does not help (parameter tampering). A freelancer edits only the own profile, because it is found by the id of the logged in user.
- The business rules are checked again on the server, even if the form is valid on the client.
- The portfolio link in a profile must start with `http://` or `https://`, so links like `javascript:` are rejected.
- Entity Framework Core uses parameterized queries (no SQL injection).
- Razor encodes the output by default and the chat uses `textContent` (protection against XSS).
- Detailed SignalR errors are enabled only in the Development environment.

## Validation

- Data annotations in the view models (`Required`, `StringLength`, `Range`, `Url`).
- Client-side validation with jQuery Validation.
- The same rules are checked in the services (budget, deadline, message length, rating, profile fields).

## Getting started

### Prerequisites

- .NET SDK 10
- SQL Server or SQL Server LocalDB (installed with Visual Studio)
- Visual Studio 2022 or newer, or the `dotnet` CLI

### Setup

1. Clone the repository:
   ```
   git clone https://github.com/MuscuLopnul/FreelanceHub.git
   cd FreelanceHub
   ```
2. Check the connection string in `FreelanceHub.Web/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FreelanceHubDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```
   Change the server name if you use a different SQL Server instance.
3. Run the application:
   ```
   dotnet run --project FreelanceHub.Web
   ```
   or press `F5` in Visual Studio. The migrations are applied and the seed data is created automatically when the application starts.

### Demo accounts

The password for all demo accounts is `Demo2026!`.

| Email | Role |
| --- | --- |
| `admin@freelancehub.demo` | Administrator |
| `client@freelancehub.demo` | Client |
| `freelancer@freelancehub.demo` | Freelancer |

A Manager can be added by the administrator in **User Management**.

The seed data also contains 9 categories, the 5 roles, 8 open demo projects and 1 demo proposal.

### Environment variables and credentials

No environment variables are needed. Optionally, to make your own account an administrator in the Development environment, add its email to the user secrets:

```
dotnet user-secrets set "AdminEmail" "your-email@example.com" --project FreelanceHub.Web
```

## How to use

1. Register as a **Client** or as a **Freelancer**, or log in with a demo account.
2. As a freelancer open **My Profile** and fill in the profession, description, skills, portfolio link and hourly rate.
3. As a client open **My Projects**, press **Create**, fill the form and send the project for approval.
4. Log in as a manager (give the Manager role in **User Management**) and approve the project in **Project Management**.
5. As a freelancer open **Search Projects**, open a project and send a proposal. The status of the proposals is in **My Proposals**.
6. As a client open the project, press **View Proposals**, open the profile of a freelancer by clicking the name and accept one of the proposals.
7. When the work is done, press **Complete** and then **Leave Review**.

## Tests

The unit tests are in `FreelanceHub.Services.Tests`. They use NUnit. The services that use the database are tested with the EF Core InMemory provider, and `UserService` is tested with a Moq mock of `UserManager`.

Run the tests from Visual Studio (**Test -> Test Explorer -> Run All Tests**) or with:

```
dotnet test
```

There are 46 tests for `ProjectService`, `ProposalService`, `ReviewService` and `UserService`. The line coverage of the service layer (`FreelanceHub.Services.Core`) is **82.4%**:

| Service | Line coverage |
| --- | --- |
| `ProjectService` | 79.6% |
| `ProposalService` | 89.4% |
| `ReviewService` | 100% |
| `UserService` | 57.1% |

To measure the coverage:

```
dotnet test FreelanceHub.Services.Tests --collect:"XPlat Code Coverage"
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"FreelanceHub.Services.Tests\TestResults\*\coverage.cobertura.xml" -targetdir:coveragereport -reporttypes:TextSummary -assemblyfilters:+FreelanceHub.Services.Core
```

## Not implemented yet

- Pages for saved projects and reports.
- Saving of the chat messages in the database.

## Author

[Kyryl Subchynskyi] - [https://github.com/MuscuLopnul]
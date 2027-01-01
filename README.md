# Grade Manager

A Windows desktop application for managing students, subjects, assessments and grades.
Built with .NET MAUI Blazor Hybrid and SQLite.

## Structure

| Folder | Contents |
|---|---|
| `GradeManager` | The Windows application. It only opens a window and shows the screens. |
| `GradeManager.Core` | Everything else: models, data access, rules and screens. |
| `GradeManager.Tests` | Automated tests for sign-in, students and subjects. |

Inside `GradeManager.Core`, each layer only uses the one below it:

    Components (screens)  ->  Services (rules)  ->  Data (SQL)  ->  SQLite file

## First-time setup

You need Visual Studio or Rider, with the **.NET Multi-platform App UI development** workload and
the .NET 10 SDK.

**1. Create the empty project (Milestone 1, Task 1).** In PowerShell, in a new folder:

    git init
    dotnet new gitignore
    dotnet new maui-blazor -n GradeManager -f net10.0
    git add .
    git commit -m "Create empty MAUI Blazor Hybrid project"

Create a **private** repository on GitHub and push to it now.

**2. Target Windows only.** Open `GradeManager/GradeManager.csproj`. Delete every
`<TargetFrameworks ...>` line and add this one in their place:

    <TargetFrameworks>net10.0-windows10.0.19041.0</TargetFrameworks>

**3. Add the code.**

- Copy `GradeManager.Core`, `GradeManager.Tests` and this README next to the `GradeManager` folder.
- Delete the `GradeManager/Components` and `GradeManager/wwwroot` folders.
- Copy the contents of `MauiFiles` into `GradeManager`, replacing the files already there.
  Do not commit the `MauiFiles` folder itself.

**4. Connect the projects.**

    dotnet new sln -n GradeManager
    dotnet sln add GradeManager GradeManager.Core GradeManager.Tests
    dotnet add GradeManager reference GradeManager.Core

**5. Run it.** Open the solution, set `GradeManager` as the startup
project, choose **Windows Machine** and press F5. Run the tests with:

    dotnet test GradeManager.Tests

To try it quickly, create an account, then choose **Settings > Add sample records**.

## Where data is kept

The database (`grades.db`) and the `logs` folder are in the application's own data folder
under `%LOCALAPPDATA%`. Delete `grades.db` to start again from nothing.

## Libraries

| Library | Used for |
|---|---|
| Microsoft.AspNetCore.Components.Web | Blazor components for the screens |
| Microsoft.Data.Sqlite | Reading and writing the SQLite database |
| Microsoft.Extensions.Logging | Writing the log file |
| SQLitePCLRaw.bundle_e_sqlite3 | A newer SQLite engine, which replaces one with a known security problem |
| xUnit | Automated tests |

## Fonts

Atkinson Hyperlegible Next and Zilla Slab are bundled in `GradeManager.Core/wwwroot/fonts`
with their SIL Open Font Licences.

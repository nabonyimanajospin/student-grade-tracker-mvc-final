# Student Grade Tracker: Viva Preparation Guide

This guide explains the whole project: what each file does, where things are, and how they connect.
Read it from top to bottom once, then use the "Viva questions" section to practise.

---

## 1. The project in one paragraph

Student Grade Tracker is an **ASP.NET Core MVC** web application written in **C#**. It stores data in a
**PostgreSQL** database (`grade_tracker_mvc_db`) using **Entity Framework Core**. A teacher registers and logs in
(FR1), registers students (FR2), enters marks from 0 to 100 for each subject (FR3), and the system calculates
each student's average and shows **Passed** or **Failed** with a pass mark of 50 (FR4). The teacher can list,
search, edit and delete students (FR5).

---

## 2. What MVC means (say this in the viva)

MVC splits the application into three parts, each with one job:

| Part | Job | In this project |
|------|-----|-----------------|
| **Model** | The data and its rules | `Models/Student.cs`, `Grade.cs`, `User.cs` |
| **View** | What the user sees (HTML) | `Views/...` `.cshtml` files (Razor) |
| **Controller** | Receives the request, uses models and the database, chooses a view | `Controllers/...Controller.cs` |

**Why MVC?** Each part can be changed without breaking the others. For example, you can redesign a page
(View) without touching the database code (Controller and Model).

---

## 3. Folder map: where everything is

```
StudentGradeTrackerMVCFinalExam/
│
├── StudentGradeTrackerMVCFinalExam.sln     ← Open THIS in Visual Studio
├── StudentGradeTrackerMVCFinalExam.csproj  ← Project settings + NuGet packages
├── Program.cs                              ← App startup: services, middleware, routing
├── appsettings.json                        ← Database connection string
├── database.sql                            ← SQL script: creates the tables + sample data
│
├── Controllers/        (the "C" in MVC)
│   ├── AccountController.cs   ← FR1: Register, Login, Logout
│   ├── HomeController.cs      ← Dashboard + Error page
│   ├── StudentController.cs   ← FR2 + FR5: Create, List/Search, Edit, Delete
│   └── GradeController.cs     ← FR3 + FR4: Enter/replace marks, remove a mark
│
├── Models/             (the "M" in MVC)
│   ├── User.cs                ← users table
│   ├── Student.cs             ← students table + GetAverage() + GetStatus()
│   ├── Grade.cs               ← grades table
│   ├── LoginViewModel.cs      ← data from the Login form (not a table)
│   ├── RegisterViewModel.cs   ← data from the Register form (not a table)
│   ├── GradeEntryViewModel.cs ← data from the grade form (not a table)
│   └── ErrorViewModel.cs      ← data for the error page
│
├── Data/
│   └── AppDbContext.cs        ← EF Core bridge between C# and PostgreSQL
│
├── Filters/
│   └── AuthFilter.cs          ← Blocks pages until the user logs in (FR1)
│
├── Helpers/
│   └── AppConstants.cs        ← PassMark = 50, list of subjects
│
├── Views/              (the "V" in MVC)
│   ├── _ViewStart.cshtml      ← Says every page uses _Layout
│   ├── _ViewImports.cshtml    ← Shared "using" lines + Tag Helpers for all views
│   ├── Shared/
│   │   ├── _Layout.cshtml     ← Navbar, success/error messages, footer (on every page)
│   │   ├── _ValidationScriptsPartial.cshtml ← jQuery validation scripts
│   │   └── Error.cshtml       ← "Something went wrong" page
│   ├── Account/   Login.cshtml, Register.cshtml
│   ├── Home/      Index.cshtml (Dashboard)
│   ├── Student/   Index.cshtml (list), Create.cshtml, Edit.cshtml, Delete.cshtml
│   └── Grade/     Enter.cshtml (marks + average + Passed/Failed)
│
└── wwwroot/            ← Static files sent directly to the browser
    ├── css/site.css           ← All the styling (colours, cards, badges)
    └── lib/                   ← Bootstrap, jQuery, jQuery Validation (local copies)
```

---

## 4. How everything is connected

### 4.1 Startup: `Program.cs`

`Program.cs` runs first when the app starts. It does two things.

**A. Registers services (dependency injection):**

```csharp
builder.Services.AddControllersWithViews();          // turns on MVC
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSession(...);                     // remembers who is logged in
```

- `AddDbContext` tells ASP.NET: "whenever a controller needs `AppDbContext`, create one connected to
  PostgreSQL using the connection string called `DefaultConnection` in `appsettings.json`."
- `AddSession` turns on sessions. After login we store the username in the session.

**B. Builds the request pipeline (middleware, runs in order for every request):**

```csharp
app.UseHttpsRedirection();  // http -> https
app.UseStaticFiles();       // serves wwwroot (css, js)
app.UseRouting();           // works out which controller/action
app.UseSession();           // loads the session (who is logged in)
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
```

### 4.2 Routing: how a URL finds its code

The route pattern is `{controller=Home}/{action=Index}/{id?}`.

| URL | Controller | Action (method) | id |
|-----|-----------|-----------------|----|
| `/` | Home | Index | none |
| `/Student` | Student | Index | none |
| `/Student/Edit/5` | Student | Edit | 5 |
| `/Grade/Enter/3` | Grade | Enter | 3 |
| `/Account/Login` | Account | Login | none |

So `/Student/Edit/5` calls `StudentController.Edit(int id)` with `id = 5`.

### 4.3 Connection string: how the app finds the database

`appsettings.json`:

```json
"DefaultConnection": "Host=localhost;Port=5432;Username=postgres;Password=...;Database=grade_tracker_mvc_db"
```

Program.cs reads it → gives it to `AppDbContext` → EF Core uses it to open a connection to PostgreSQL.

### 4.4 Dependency injection in controllers

Every controller asks for the database in its constructor:

```csharp
private readonly AppDbContext _db;
public StudentController(AppDbContext db) { _db = db; }
```

We never write `new AppDbContext()`. ASP.NET creates it for us (that is **dependency injection**) because we
registered it in `Program.cs`.

### 4.5 The full journey of one request (example: viewing the student list)

```
1. Browser asks for  /Student
2. Routing picks     StudentController.Index()
3. AuthFilter runs   → is "Username" in the session?  No → redirect to /Account/Login
                                                       Yes → continue
4. Index() runs      _db.Students.Include(s => s.Grades).ToListAsync()
5. EF Core           turns that into SQL, sends it to PostgreSQL, gets rows back as Student objects
6. Controller        return View(students);   → passes the list (the model) to the view
7. View              Views/Student/Index.cshtml builds an HTML table from the list
8. Layout            _Layout.cshtml wraps it with the navbar and footer
9. Browser           receives the finished HTML page
```

---

## 5. The database

### 5.1 Tables (created by `database.sql`)

```
users                     students                       grades
─────────────             ─────────────────              ──────────────────────
id        PK              id            PK  ◄──────┐     id          PK
username  UNIQUE          student_code  UNIQUE     └──── student_id  FK → students.id
password  (BCrypt hash)   full_name                       subject
                          course                          mark  CHECK 0..100
                                                          UNIQUE(student_id, subject)
```

- **Relationship:** one student has many grades (**one-to-many**). `grades.student_id` is a **foreign key** to
  `students.id`.
- **`ON DELETE CASCADE`:** when a student is deleted, PostgreSQL automatically deletes their grades.
- **`UNIQUE(student_id, subject)`:** a student can have only one mark per subject. This is why a new mark for
  the same subject **replaces** the old one.
- **`CHECK (mark >= 0 AND mark <= 100)`:** the database itself refuses invalid marks.
- **`id` vs `student_code`:** `id` is the internal number (primary key). `student_code` (for example `STD-001`)
  is the Student ID that the teacher sees and types. It is unique.
- **`users` is a separate table:** it is not linked to students. It is only for login.

### 5.2 How C# classes map to tables

The mapping is done with attributes on the model classes:

```csharp
[Table("students")]              // this class = students table
public class Student
{
    [Column("student_code")]     // this property = student_code column
    public string StudentCode { get; set; }
    public List<Grade> Grades { get; set; }   // navigation property: this student's grades
}
```

### 5.3 `Data/AppDbContext.cs`

- `DbSet<User> Users`, `DbSet<Student> Students`, `DbSet<Grade> Grades` → one per table. Writing
  `_db.Students` means "the students table".
- `OnModelCreating` tells EF Core about the unique indexes and the one-to-many relationship with cascade delete.
  (These match the rules in `database.sql`.)

### 5.4 EF Core: the main operations used

| C# code | What it does in SQL |
|---------|--------------------|
| `_db.Students.ToListAsync()` | `SELECT * FROM students` |
| `.Include(s => s.Grades)` | also loads each student's grades (a JOIN) |
| `.Where(s => s.FullName.ToLower().Contains(x))` | `WHERE lower(full_name) LIKE @lower_contains` (EF Core puts `%alice%` into the parameter) |
| `_db.Students.FindAsync(id)` | `SELECT ... WHERE id = @id` |
| `_db.Students.AnyAsync(...)` | `SELECT EXISTS(...)` (used for duplicate checks) |
| `_db.Students.Add(s)` + `SaveChangesAsync()` | `INSERT INTO students ...` |
| change a property + `SaveChangesAsync()` | `UPDATE students SET ...` |
| `_db.Students.Remove(s)` + `SaveChangesAsync()` | `DELETE FROM students ...` |

**Important:** EF Core always uses **parameters** (`@p`). User input is never pasted into the SQL text, so
**SQL injection is not possible**. The lecturer's guide asks for exactly this.

**`async` / `await`:** database calls are asynchronous, so the server is not blocked while it waits for
PostgreSQL and can serve other users at the same time.

---

## 6. Each functional requirement: step by step

### FR1: Login and Registration

**Files:** `Controllers/AccountController.cs`, `Models/RegisterViewModel.cs`, `Models/LoginViewModel.cs`,
`Filters/AuthFilter.cs`, `Views/Account/Login.cshtml`, `Views/Account/Register.cshtml`

**Register (`Register` POST action):**
1. The form sends Username, Password and ConfirmPassword → bound to a `RegisterViewModel`.
2. `ModelState.IsValid` checks the rules: required, username 3 to 50 characters, password at least 6
   characters, and `[Compare("Password")]` so both passwords match.
3. The controller checks whether the username already exists (`AnyAsync`, ignoring upper/lower case).
4. The password is **hashed** with `BCrypt.Net.BCrypt.HashPassword(...)`. Only the hash is saved, never the real
   password.
5. The user is saved, then redirected to Login with "Your account has been created".

**Login (`Login` POST action):**
1. The controller finds the user by username.
2. `BCrypt.Net.BCrypt.Verify(typedPassword, storedHash)` checks the password.
3. Wrong → "Invalid username or password." (It does not say which one is wrong; that is safer.)
4. Correct → `HttpContext.Session.SetString("Username", user.Username)` → go to the Dashboard.

**Protecting pages (`AuthFilter`):**
- `[AuthFilter]` is placed on `HomeController`, `StudentController` and `GradeController`.
- Before any action runs, it checks `Session.GetString("Username")`. If it is empty, it redirects to Login.
- `[AllowAnonymous]` on the Error action lets that one page skip the check.

**Logout:** `Session.Clear()` → back to Login. It is a POST with an anti-forgery token, so another website
cannot log you out.

### FR2: Student Registration

**Files:** `StudentController.Create`, `Models/Student.cs`, `Views/Student/Create.cshtml`

1. GET `/Student/Create` shows the empty form.
2. POST: `[Bind("StudentCode,FullName,Course")]` accepts only these three fields (this is called
   over-posting protection).
3. The values are trimmed, and the Student ID is made upper case (so `std-001` and `STD-001` count as the same).
4. `[Required]` on each property → "Student ID is required." and similar messages.
5. Duplicate check: `AnyAsync(s => s.StudentCode.ToUpper() == model.StudentCode)` → "A student with ID ...
   already exists."
6. `Add` + `SaveChangesAsync` → INSERT → redirect to the list with a success message.

### FR3: Grade Entry

**Files:** `GradeController.Enter` (GET and POST), `Models/GradeEntryViewModel.cs`,
`Helpers/AppConstants.cs`, `Views/Grade/Enter.cshtml`

1. From the student list, click **Grades** → `/Grade/Enter/{id}`.
2. GET loads the student **with** their grades and shows the form and the marks table.
3. POST receives `StudentId`, `Subject`, `Mark` in a `GradeEntryViewModel`:
   - `Mark` is `int?` (nullable) with `[Required]` and `[Range(0, 100)]`. Being nullable means an empty box
     gives "Please enter a mark" instead of silently becoming 0.
   - Text like "abc" → "Mark must be a whole number between 0 and 100."
   - The subject must be in `AppConstants.Subjects`.
   - The student must exist.
4. **Add or replace:** it looks for an existing grade with the same student and subject.
   - Found → `existing.Mark = mark;` → UPDATE → "Science mark updated from 60 to 30."
   - Not found → `_db.Grades.Add(...)` → INSERT → "Science mark of 60 saved."
5. **Remove a mark:** the `DeleteGrade` POST action, with a JavaScript `confirm()` first.

**Pattern used: Post/Redirect/Get.** After saving, the action redirects back to the GET page. If the teacher
refreshes the page, the form is not sent a second time.

### FR4: Average and Passed/Failed

**Files:** `Models/Student.cs` (`GetAverage`, `GetStatus`), `Helpers/AppConstants.cs`

```csharp
public double GetAverage()
{
    if (Grades == null || Grades.Count == 0) return 0;
    double total = 0;
    foreach (var g in Grades) total += g.Mark;
    return total / Grades.Count;
}

public string GetStatus()
{
    if (Grades == null || Grades.Count == 0) return "No marks yet";
    return GetAverage() >= AppConstants.PassMark ? "Passed" : "Failed";
}
```

- **Example:** marks 70 and 20 → (70 + 20) / 2 = **45.0** → below 50 → **Failed**.
- **Exactly 50** counts as **Passed** (`>=`).
- `total` is a `double`, so the division keeps decimals (45.5 is not cut to 45).
- **Why is it in the Model?** It is a business rule about a student, so it belongs to the student. Every page
  (list, dashboard, grades page, delete page) uses the same method, so the result is always the same.
- **Why is the average not stored in the database?** It is calculated from the marks every time, so it can
  never be out of date.
- **Where is the pass mark?** `AppConstants.PassMark = 50`. It is in one place, so changing it updates the
  whole app.

### FR5: Record Management (View, Search, Update, Delete)

**File:** `Controllers/StudentController.cs`

| Operation | Action | How it works |
|-----------|--------|--------------|
| **View all** | `Index` (GET) | Loads all students with `.Include(s => s.Grades)`, sorted by name; the view shows marks, average and result |
| **Search** | `Index(string search)` | `/Student?search=alice` → `Where(name contains OR id contains)`, ignoring case |
| **Update** | `Edit` (GET + POST) | GET loads the student into the form. POST loads the student again from the database, copies only **FullName** and **Course**, and saves. The Student ID cannot be changed, because the SRS says "update name or course" |
| **Delete** | `Delete` (GET) + `DeleteConfirmed` (POST) | GET shows a **confirmation page** with the student's details and marks. Only the POST deletes. Cascade removes the grades |

**Why two actions for delete?** A GET request (a link) must never change data. Deleting only happens after
the user presses the confirm button (a POST with an anti-forgery token).

**Why is `[HttpPost, ActionName("Delete")]` on `DeleteConfirmed`?** C# cannot have two methods with the same
name and the same parameters (`Delete(int id)` twice). So the method is named `DeleteConfirmed`, and
`ActionName("Delete")` makes it answer the URL `/Student/Delete/5` for POST.

---

## 7. Validation: three layers

| Layer | Where | Example |
|-------|-------|---------|
| 1. Browser | jQuery Unobtrusive Validation (`_ValidationScriptsPartial`) reads the `[Required]` and `[Range]` attributes | Message appears before the form is sent |
| 2. Server | `ModelState.IsValid` + extra checks in the controllers | Duplicate ID, empty mark, invalid subject |
| 3. Database | `UNIQUE`, `NOT NULL`, `CHECK`, foreign key | Even if code had a bug, bad data is refused |

**Why check on the server if the browser already checks?** The browser check can be switched off or bypassed.
The server check cannot.

**How messages reach the user:**
- `asp-validation-for="FullName"` shows the error under that field.
- `asp-validation-summary="ModelOnly"` shows general errors (for example, wrong login).
- `TempData["Success"]` and `TempData["Error"]` show one-time green or red alerts after a redirect. They are
  displayed in `_Layout.cshtml`. TempData survives exactly one redirect, then disappears.

---

## 8. Security features (good marks if you mention them)

1. **Password hashing (BCrypt):** passwords are never stored as plain text. BCrypt adds a random "salt", so two
   users with the same password get different hashes.
2. **No SQL injection:** all queries go through EF Core with parameters.
3. **Anti-forgery tokens:** `[ValidateAntiForgeryToken]` on every POST. The form tag helper adds a hidden token
   automatically, so another website cannot submit forms for you (CSRF protection).
4. **Login required:** `AuthFilter` on every protected controller.
5. **Over-posting protection:** `[Bind(...)]` only accepts the expected fields.
6. **Session cookie:** `HttpOnly` (JavaScript cannot read it), `SameSite=Strict`, 30-minute timeout.
7. **Razor encodes output:** `@Model.FullName` is HTML-encoded automatically, so a name like
   `<script>` cannot run (XSS protection).

---

## 9. The Views: how pages are built

- **Razor** = HTML + C#. Lines starting with `@` are C#: `@Model.FullName`, `@foreach (...)`, `@if (...)`.
- **`@model Student`** at the top says which type of data the view receives from the controller.
- **Layout:** `_ViewStart.cshtml` sets `Layout = "_Layout"`. Every page's content is placed where
  `@RenderBody()` is in `_Layout.cshtml`.
- **Tag Helpers** (turned on in `_ViewImports.cshtml`):
  - `asp-controller="Student" asp-action="Edit" asp-route-id="5"` → builds the link `/Student/Edit/5`.
  - `asp-for="FullName"` → connects an input to a model property (name, value, validation attributes).
  - `<form method="post">` with tag helpers → adds the anti-forgery token automatically.
- **ViewBag:** the Dashboard uses `ViewBag.StudentCount` and similar values to pass extra numbers to the view.
- **Bootstrap 5:** the CSS framework for layout, buttons and tables. It is loaded from `wwwroot/lib`, so it
  works offline.

---

## 10. Other things to know

| Topic | Answer |
|-------|--------|
| **Database name** | `grade_tracker_mvc_db`. The SRS says `grade_tracker_db`, but that database already belongs to the Windows Forms version, which has a different table design. |
| **Windows Forms vs web** | The SRS described a desktop app. The exam requires ASP.NET Core MVC, so the same five requirements are implemented as a web app. |
| **Why PostgreSQL** | It was the database specified in the submitted SRS. EF Core with the Npgsql provider connects to it. |
| **NuGet packages** | `Npgsql.EntityFrameworkCore.PostgreSQL` (EF Core for PostgreSQL), `BCrypt.Net-Next` (password hashing) |
| **.NET version** | .NET 10 (`net10.0` in the `.csproj`) |
| **Dashboard** | Totals (students, marks, passed, failed), class average, and the top 5 students by average |

---

## 11. How to run (and fix common problems)

1. Make sure PostgreSQL is running and `grade_tracker_mvc_db` exists. If not, run `database.sql` in pgAdmin.
2. In Visual Studio: **File → Open → Project/Solution →** `StudentGradeTrackerMVCFinalExam.sln`.
   (Do **not** use "Open Folder"; then Visual Studio cannot find the project to run.)
3. Press **F5** (or the green play button). The browser opens at `https://localhost:7247`.
4. Register an account, then log in.

| Problem | Fix |
|---------|-----|
| "file is locked by StudentGradeTrackerMVCFinalExam" | The app is already running somewhere. Press Ctrl+C in that terminal, or stop it in Visual Studio (Shift+F5). |
| Visual Studio does nothing on F5 | You opened the folder. Open the `.sln` file instead. |
| Error page or connection error on login | PostgreSQL is not running, or the password in `appsettings.json` is wrong. |
| Browser warns about the certificate | Run `dotnet dev-certs https --trust` once and accept. |

---

## 12. Demo script for the viva (about 5 minutes)

1. Open `/Student` without logging in → redirected to Login (**FR1** protection).
2. Register with two different passwords → error. Register correctly → success. Log in with a wrong password →
   error. Log in correctly → Dashboard.
3. **Register student** with empty fields → errors. Use an existing ID (`STD-001`) → duplicate error. Add a new
   student → appears in the list (**FR2**, Create).
4. Click **Grades** → enter 150 → rejected. Enter Mathematics 70 → saved. Enter Mathematics 80 → "updated from
   70 to 80" (**FR3**, replace).
5. Add English 20 → average 50.0 → **Passed**. Change English to 10 → average 45.0 → **Failed** (**FR4**).
6. Students list → search part of a name (**FR5** search). **Edit** → change course → saved, ID unchanged
   (Update).
7. **Delete** → confirmation page → confirm → gone (Delete).
8. Open pgAdmin, run `SELECT * FROM students;` → show the changes really are in the database (persistence).

---

## 13. Likely viva questions, with answers

**Q: What is MVC?**
A: Model-View-Controller. The Model holds data and rules, the View shows HTML, and the Controller handles the
request, talks to the database through the model, and picks a view.

**Q: How does your app connect to the database?**
A: The connection string is in `appsettings.json`. `Program.cs` registers `AppDbContext` with `UseNpgsql(...)`.
Controllers receive `AppDbContext` through dependency injection, and EF Core turns my LINQ into SQL.

**Q: What is Entity Framework Core?**
A: An ORM (Object-Relational Mapper). It maps C# classes to database tables, so I work with objects instead of
writing SQL by hand. It also uses parameterised queries, which prevents SQL injection.

**Q: What is dependency injection?**
A: ASP.NET creates objects a class needs and passes them in, instead of the class creating them. My controllers
ask for `AppDbContext` in the constructor, and the framework provides it.

**Q: Show me where a student is inserted.**
A: `StudentController.Create` (POST): `_db.Students.Add(model);` then `await _db.SaveChangesAsync();`

**Q: How do you stop duplicate Student IDs?**
A: Two ways: the controller checks with `AnyAsync` before saving, and the database has a `UNIQUE` constraint on
`student_code`.

**Q: How does "replace an existing mark" work?**
A: In `GradeController.Enter` (POST) I look for a grade with the same `StudentId` and `Subject`. If it exists I
change its `Mark` (UPDATE). Otherwise I add a new `Grade` (INSERT). The database also has
`UNIQUE(student_id, subject)`.

**Q: How is the average calculated?**
A: `Student.GetAverage()` adds all marks and divides by the number of marks. `GetStatus()` returns Passed if the
average is 50 or more (`AppConstants.PassMark`), otherwise Failed.

**Q: What happens to the grades when you delete a student?**
A: They are deleted automatically, because the foreign key has `ON DELETE CASCADE` (in `database.sql`, and also
configured in `AppDbContext`).

**Q: Why is delete a POST and not a link?**
A: GET requests should never change data. A link could be clicked by accident or by a web crawler. Deleting
needs a confirmation page and a POST with an anti-forgery token.

**Q: What is `ModelState.IsValid`?**
A: After the form data is bound to the model, ASP.NET checks the data annotations (`[Required]`, `[Range]` and
so on). `IsValid` is false if any rule fails, and then I return the same view so the errors are shown.

**Q: What is `[ValidateAntiForgeryToken]`?**
A: It protects against CSRF. The form contains a hidden secret token, and the POST is accepted only if the token
is correct, so another website cannot submit my forms.

**Q: How are passwords stored?**
A: As BCrypt hashes. At login, `BCrypt.Verify` compares the typed password to the hash. The real password is
never stored.

**Q: How do you know the user is logged in?**
A: After login, the username is saved in the session. `AuthFilter` checks the session before every protected
action and redirects to Login if it is empty.

**Q: What is TempData and why do you use it?**
A: TempData keeps a value for one redirect. After saving, I redirect (Post/Redirect/Get) and show the success
message on the next page.

**Q: What is `Include`?**
A: It tells EF Core to load related data too. `Include(s => s.Grades)` loads each student's grades in the same
query, so I can show the marks and calculate the average.

**Q: What is a ViewModel and why use one?**
A: A class made only for a form, not for a table. `RegisterViewModel` has `ConfirmPassword`, which should not be
in the database. `GradeEntryViewModel` makes `Mark` nullable so an empty box is caught.

**Q: Why `async`/`await`?**
A: Database calls take time. With `await`, the server thread is free to handle other requests while waiting.

**Q: What would you improve?**
A: Roles (teacher vs admin), letting the admin manage the subject list, exporting class reports to PDF or
Excel, and paging for very long student lists.

---

## 14. One-line summary of every file (quick revision)

| File | One line |
|------|----------|
| `Program.cs` | Starts the app: registers MVC, the database and sessions; sets up the pipeline and routes |
| `appsettings.json` | Holds the PostgreSQL connection string |
| `database.sql` | Creates the 3 tables with keys and constraints, and inserts sample data |
| `Data/AppDbContext.cs` | EF Core context: the 3 DbSets, unique indexes, relationship, cascade |
| `Models/User.cs` | Maps the `users` table |
| `Models/Student.cs` | Maps the `students` table; `GetAverage()` and `GetStatus()` (FR4) |
| `Models/Grade.cs` | Maps the `grades` table; mark limited to 0 to 100 |
| `Models/LoginViewModel.cs` | Login form fields |
| `Models/RegisterViewModel.cs` | Register form fields, including ConfirmPassword |
| `Models/GradeEntryViewModel.cs` | Grade form fields, with a nullable Mark |
| `Filters/AuthFilter.cs` | Redirects to Login when nobody is logged in |
| `Helpers/AppConstants.cs` | PassMark = 50 and the subject list |
| `Controllers/AccountController.cs` | Register, Login, Logout (FR1) |
| `Controllers/StudentController.cs` | Create (FR2), List/Search, Edit, Delete (FR5) |
| `Controllers/GradeController.cs` | Add/replace/remove marks (FR3), page shows average (FR4) |
| `Controllers/HomeController.cs` | Dashboard statistics + error page |
| `Views/Shared/_Layout.cshtml` | The frame of every page: navbar, alerts, footer |
| `Views/Student/Index.cshtml` | Student table with marks, average, result, search, action buttons |
| `Views/Grade/Enter.cshtml` | Grade form, marks table, average/result panel |
| `wwwroot/css/site.css` | All colours and styles |

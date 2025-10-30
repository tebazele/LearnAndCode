# CURSOR AGENT: Build TaskFlow API Curriculum (FINAL INSTRUCTIONS)

## 🎯 YOUR MISSION

Transform the existing 27-week LearnAndCode curriculum into a **21-week production-ready program** with fully integrated TaskFlow API coding project. You will create a complete, fork-ready repository that junior engineers use to build real skills through practical application.

---

## ⚡ CRITICAL CONTEXT

### This Is Job Training, Not School
- **No grading, no partial credit** - assignments either work or they don't
- **Students must reach 100%** on every assignment
- **Failure is not an option** - if blocked, student seeks help from mentors
- **Real-world standards** - code must compile, tests must pass, criteria must be met
- **Agile-style discussions** - standups, retros, not lectures

### Student Profile
- First-year engineers at In Time Tec
- Diverse skill levels (some experienced, some career switchers)
- May not know C# well, but have basic programming fundamentals
- Working full-time - only 1-2 hours/week available for course

### Your Output Must Be
- ✅ **Immediately usable** - students fork and start working
- ✅ **Production-quality** - all code compiles and runs
- ✅ **Self-explanatory** - clear TODO comments and documentation
- ✅ **Time-bounded** - each week achievable in 1-2 hours

---

## 📋 WHAT YOU'RE BUILDING

### 1. Complete Repository Structure
A fork-ready repository containing:
- Working ASP.NET Core Web API project (TaskFlowAPI)
- Complete project structure with intentional code smells
- 21 detailed weekly documentation files
- Test project with example tests
- Setup guides and reference materials

### 2. Weekly Documentation (21 Files)
Each `docs/week-XX-topic.md` must include:
1. Learning Objectives (3-5 specific, measurable goals)
2. Clean Code Reading (chapter/pages + 15-min summary)
3. This Week's Work (clear assignment description)
4. Files to Modify (exact paths with line numbers)
5. Step-by-Step Instructions (detailed, unambiguous)
6. How to Test Your Work (exact commands)
7. Success Criteria (checklist format)
8. Submission Process (PR creation steps)
9. Discussion Prep (standup/retro questions)
10. Time Estimate (realistic breakdown)
11. Getting Help (where to get unblocked)

### 3. Code Scaffolding (Three Types)

**Type 1: Pre-written with Code Smells** (for "Fix" weeks)
- Complete, working code
- Intentional violations of principles
- Clear comments marking what to fix
- Example: Week 2 controller with terrible names

**Type 2: Interface + Implementation TODOs** (for "Build" weeks)
- Complete interfaces
- Method signatures defined
- Detailed TODO comments with steps
- Example: Week 7 service layer implementation

**Type 3: Monolithic to Modularize** (for "Refactor" weeks)
- Large files with embedded classes
- Clear markers showing what to extract
- Example: Week 14 800-line TaskService.cs

---

## 🗓️ 21-WEEK STRUCTURE TO BUILD

### Phase 1: Foundation (Weeks 1-4)

**Week 1: Introduction & Quality Manifesto**
- Assignment: Fork repo, run locally, explore structure
- No coding, just setup and orientation
- Document: Quality Manifesto principles, course expectations
- Time: 1 hour

**Week 2: Meaningful Names**
- Clean Code: Chapter 2 (pages 17-30)
- Assignment: **FIX** TasksController.cs with terrible names
- Pre-written code with: abbreviations (svc, t, dt), unclear methods (Get, GetOne, Add)
- Students refactor ALL names following naming principles
- Time: 1-1.5 hours

**Week 3: Functions & Comments**
- Clean Code: Chapter 3 (pages 31-52) + Chapter 4 (pages 53-68)
- Assignment: **FIX** long methods + **BUILD** new endpoints
- Extract methods that are too long
- Add UPDATE and DELETE with proper function design
- Write good comments (WHY not WHAT, when code can't explain itself)
- Time: 1.5-2 hours

**Week 4: Git Basics & Workflow**
- Assignment: Practice feature branch workflow on existing code
- Create branch for new feature (add task priority filtering)
- Make commits with meaningful messages
- Create PR, respond to review comments
- Time: 1 hour

### Phase 2: Architecture (Weeks 5-8)

**Week 5: Classes & Encapsulation**
- Clean Code: Chapter 10 (pages 135-152)
- Assignment: **BUILD** proper encapsulation in TaskEntity.cs
- Transform anemic model (public properties) to rich domain entity
- Add: private fields, validated properties, business logic methods, computed properties, factory method
- Time: 1.5-2 hours

**Week 6: Repository Pattern**
- Clean Code: Chapter 11 (pages 153-168, systems section)
- Assignment: **BUILD** repository implementations
- ITaskRepository interface provided
- Implement: GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync
- Use Entity Framework Core with TaskFlowDbContext
- Time: 1.5 hours

**Week 7: Service Layer & DTOs**
- Clean Code: Chapter 6 (pages 95-108) + Chapter 11 (pages 153-168)
- Assignment: **BUILD** TaskService methods
- ITaskService interface provided
- Implement business logic layer
- Map between entities and DTOs
- Orchestrate repository calls with validation
- Time: 1.5-2 hours

**Week 8: Error Handling & Validation**
- Clean Code: Chapter 7 (pages 109-124)
- Assignment: **BUILD** FluentValidation + custom exceptions
- Create: CreateTaskValidator, UpdateTaskValidator
- Implement custom exceptions: NotFoundException, ValidationException
- Add global exception handling middleware
- Time: 1.5 hours

### Phase 3: SOLID Principles (Weeks 9-13)

**Week 9: Single Responsibility Principle**
- Assignment: **FIX** SRP violations in TaskService (that students just built!)
- TaskService does: business logic, validation, mapping (too many things)
- Extract: TaskMapper.cs, TaskValidator.cs
- Update DI registration in Program.cs
- Students refactor their own code from Week 7
- Time: 1.5 hours

**Week 10: Open/Closed Principle**
- Assignment: **BUILD** strategy pattern for task filtering
- Create ITaskFilter interface
- Implement: StatusFilter, PriorityFilter, DueDateFilter, CompositeFilter
- Add filters without modifying existing TaskService
- Time: 1.5 hours

**Week 11: Liskov Substitution Principle**
- Assignment: **FIX** inheritance violations (if any)
- Review entity relationships
- Ensure all implementations honor interface contracts
- Fix any contract violations in repository implementations
- Time: 1 hour (lighter week)

**Week 12: Interface Segregation Principle**
- Assignment: **FIX** fat ITaskRepository interface
- Split into: ITaskReader (Get operations), ITaskWriter (Create/Update/Delete)
- Update implementations and service layer
- Time: 1.5 hours

**Week 13: Dependency Inversion Principle**
- Assignment: **FIX** ensure all dependencies use abstractions
- Audit all dependencies in constructors
- Verify Program.cs DI configuration is complete
- No concrete class dependencies anywhere
- Time: 1 hour

### Phase 4: Quality & Patterns (Weeks 14-18)

**Week 14: File Organization & Module Structure**
- Clean Code: Chapter 5 (pages 75-94, formatting/organization)
- Assignment: **MODULARIZE** monolithic files
- TaskService.cs is 800 lines with embedded classes
- Extract: TaskMapper.cs, TaskValidator.cs, TaskBusinessRules.cs to Services/Tasks/ folder
- Reorganize DTOs into feature folders (DTOs/Tasks/, DTOs/Projects/, DTOs/Shared/)
- Clean up Utils/Helpers.cs junk drawer → focused Extensions/ files
- Time: 1.5-2 hours

**Week 15: Unit Testing & TDD**
- Clean Code: Chapter 9 (pages 125-134)
- Assignment: **BUILD** unit tests for TaskService
- Test project scaffolded with example tests
- Write tests for: GetAllTasksAsync, GetTaskByIdAsync, CreateTaskAsync
- Use: Arrange-Act-Assert pattern, Moq for mocking, FluentAssertions
- Achieve 80%+ coverage on TaskService
- Practice TDD: Write test for new feature (CompleteTask), then implement
- Time: 1.5-2 hours

**Week 16: Code Smells & Refactoring**
- Assignment: **FIX** code smells in entire project
- Hunt for: long methods, large classes, duplicate code, dead code, magic numbers
- Identify minimum 3 code smells
- Refactor them using appropriate techniques
- Time: 1.5 hours

**Week 17: Essential Design Patterns**
- Assignment: **BUILD** Factory and Strategy patterns
- TaskFactory: Create different task types based on context
- Strategy: Already done in Week 10 (review and confirm)
- Repository: Already implemented (review pattern structure)
- Time: 1.5 hours

**Week 18: Code Review & Collaboration**
- Assignment: **REVIEW** 2 peer PRs + respond to feedback on yours
- Use code review checklist provided
- Leave constructive comments
- Respond to feedback professionally
- Standup/retro focuses on collaboration
- Time: 1-1.5 hours

### Phase 5: Production Ready (Weeks 19-21)

**Week 19: API Design & Documentation**
- Assignment: **REFINE** API endpoints + **BUILD** Swagger docs
- Polish RESTful conventions (proper HTTP verbs, status codes)
- Add pagination to list endpoints (PagedResponse)
- Configure Swagger with XML comments
- Add API versioning structure
- Time: 1.5 hours

**Week 20: Performance Basics & Caching**
- Assignment: **BUILD** caching layer + ensure async/await
- Add IMemoryCache to frequently accessed data
- Verify all I/O operations use async/await properly
- Add response compression
- Time: 1.5 hours

**Week 21: Final Polish & Presentation**
- Assignment: Complete documentation + create demo video
- Polish README with full project description
- Create architecture diagram
- Record 5-minute demo video showing API capabilities
- Prepare for final presentation (15 min)
- Time: 2 hours

---

## 🔧 DETAILED BUILD SPECIFICATIONS

### Repository Root Files

**README.md**
```markdown
# LearnAndCode: TaskFlow API Curriculum

A 21-week hands-on course teaching Clean Code principles through building a production-ready REST API.

## Quick Start
1. Fork this repository
2. Follow [SETUP.md](SETUP.md) to configure your environment
3. Start with [Week 1](docs/week-01-introduction.md)
4. Track your progress in [WEEKLY_PROGRESS.md](WEEKLY_PROGRESS.md)

## Course Structure
- **Weeks 1-4**: Foundation (naming, functions, Git)
- **Weeks 5-8**: Architecture (classes, repositories, services, error handling)
- **Weeks 9-13**: SOLID Principles
- **Weeks 14-18**: Quality & Patterns (file organization, testing, design patterns, code review)
- **Weeks 19-21**: Production Ready (API design, performance, documentation)

## What You'll Build
A complete task management REST API demonstrating:
- Clean Code principles from Bob Martin's book
- SOLID design principles
- RESTful API best practices
- Unit testing with TDD
- Production-ready code organization

## Final Project
By Week 21, you'll have a portfolio-quality API with:
- ✅ Proper architecture (Controller → Service → Repository)
- ✅ All SOLID principles applied
- ✅ 80%+ unit test coverage
- ✅ Clean, modular file organization
- ✅ Comprehensive API documentation
- ✅ Performance optimizations

## Weekly Commitment
1-2 hours per week (30-40 hours total)

## Getting Help
- **Blocked?** Attend office hours or ask in team chat
- **Questions?** Review [docs/](docs/) for detailed guides
- **Need mentor?** Schedule 1:1 session

**Remember: Failure is not an option. If blocked for >30 minutes, seek help.**

## Quality Standards
Each week, your code must:
- ✅ Compile without errors
- ✅ Pass all provided tests
- ✅ Meet success criteria
- ❌ Not done = not submitted

There is no partial credit. Either it works or it doesn't.
```

**SETUP.md**
```markdown
# Environment Setup Guide

## Required Software
1. **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **IDE**: Visual Studio 2022 or VS Code with C# extension
3. **Git** - [Download](https://git-scm.com/downloads)
4. **GitHub Account** - [Sign up](https://github.com)
5. **Database**: SQL Server Express or SQLite (SQLite easier for beginners)
6. **API Testing**: Postman or Insomnia

## Verification Steps

### 1. Verify .NET Installation
```bash
dotnet --version
# Should show: 8.0.x or higher
```

### 2. Clone Your Fork
```bash
git clone https://github.com/YOUR-USERNAME/LearnAndCode.git
cd LearnAndCode/TaskFlowAPI
```

### 3. Restore Packages
```bash
dotnet restore
```

### 4. Build Project
```bash
dotnet build
# Should complete without errors
```

### 5. Run Database Migrations
```bash
dotnet ef database update
# Creates local database with schema
```

### 6. Run the API
```bash
dotnet run
# Should start on https://localhost:5001
```

### 7. Test API
Open browser to: https://localhost:5001/swagger
You should see Swagger UI with TaskFlow API endpoints

### 8. Run Tests
```bash
cd ../TaskFlowAPI.Tests
dotnet test
# Should show example tests passing
```

## Troubleshooting

### "dotnet command not found"
- Restart terminal after installing .NET SDK
- Add .NET to PATH manually if needed

### "Database connection failed"
- Check connection string in appsettings.json
- Ensure SQL Server is running (if using SQL Server)
- Try SQLite instead (simpler setup)

### Port already in use
- Change port in Properties/launchSettings.json
- Or kill process using port 5001

### Package restore failed
- Check internet connection
- Clear NuGet cache: `dotnet nuget locals all --clear`

## Optional Tools
- **Cursor** - AI-powered code editor (helpful for learning)
- **GitHub Desktop** - GUI for Git (easier than command line)
- **DB Browser for SQLite** - View database contents

## Getting Help
If setup doesn't work after troubleshooting:
1. Ask in team chat with error message
2. Attend office hours
3. Schedule 1:1 with mentor

**Do not remain blocked. Setup should take <30 minutes.**
```

**WEEKLY_PROGRESS.md**
```markdown
# Weekly Progress Tracker

Track your completion of each week's assignment. Check off when you've met all success criteria and submitted your PR.

## Phase 1: Foundation
- [ ] Week 1: Introduction & Quality Manifesto
- [ ] Week 2: Meaningful Names
- [ ] Week 3: Functions & Comments
- [ ] Week 4: Git Basics

## Phase 2: Architecture
- [ ] Week 5: Classes & Encapsulation
- [ ] Week 6: Repository Pattern
- [ ] Week 7: Service Layer & DTOs
- [ ] Week 8: Error Handling & Validation

## Phase 3: SOLID Principles
- [ ] Week 9: Single Responsibility
- [ ] Week 10: Open/Closed
- [ ] Week 11: Liskov Substitution
- [ ] Week 12: Interface Segregation
- [ ] Week 13: Dependency Inversion

## Phase 4: Quality & Patterns
- [ ] Week 14: File Organization
- [ ] Week 15: Unit Testing & TDD
- [ ] Week 16: Code Smells & Refactoring
- [ ] Week 17: Essential Design Patterns
- [ ] Week 18: Code Review & Collaboration

## Phase 5: Production Ready
- [ ] Week 19: API Design & Documentation
- [ ] Week 20: Performance & Caching
- [ ] Week 21: Final Polish & Presentation

## Notes
- Each checkbox represents 100% completion (code works, tests pass, criteria met)
- If unchecked, assignment is incomplete - seek help to finish
- Track your hours to ensure staying within 1-2 hours per week
```

### TaskFlowAPI Project Structure

**Program.cs** (Complete and Working)
```csharp
using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.Data;
using TaskFlowAPI.Repositories;
using TaskFlowAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<TaskFlowDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository Layer (Week 6)
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// Service Layer (Week 7)
builder.Services.AddScoped<ITaskService, TaskService>();

// TODO: Week 9 - Add TaskMapper and TaskValidator registrations here
// TODO: Week 10 - Add filter strategy registrations here

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

**appsettings.json** (Complete)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taskflow.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Intentional Code Smells Examples

**Controllers/TasksController.cs** (Week 2 - Bad Names)
```csharp
// WEEK 2 ASSIGNMENT: Meaningful Names
// 
// This controller WORKS but has TERRIBLE names.
// Your job: Refactor EVERY name following Clean Code Chapter 2 principles.
//
// Problems to fix (there are many!):
// 1. Abbreviations: svc, s, t, dt, req
// 2. Unclear method names: Get(), GetOne(), Add()
// 3. Single-letter variables: t, s, dt
// 4. Inconsistent naming style
// 5. Non-descriptive parameter names
//
// Success criteria:
// - Every name reveals intention without comments
// - No abbreviations (except standard: HTTP, API, ID, DTO)
// - Method names are verb phrases (GetAllTasks, not Get)
// - Variable names explain what they hold (task, not t)
//
// Time estimate: 50 minutes
// - Identify all bad names: 10 min
// - Refactor controller: 30 min
// - Refactor service interface: 10 min
//
// When done: Run tests (dotnet test) - they should still pass!

using Microsoft.AspNetCore.Mvc;
using TaskFlowAPI.Services;
using TaskFlowAPI.DTOs;

namespace TaskFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService svc;  // TODO: What's svc? Fix this!
        
        public TasksController(ITaskService s)  // TODO: What's s? Fix this!
        {
            svc = s;
        }
        
        // TODO: Get what? All tasks? One task? Be specific!
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var t = await svc.GetAll();  // TODO: What's t? Fix this!
            return Ok(t);
        }
        
        // TODO: GetOne? Why not GetTaskById?
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var t = await svc.Get(id);  // TODO: Again with t!
            if (t == null)
                return NotFound();
            return Ok(t);
        }
        
        // TODO: Add? Add what? CreateTask is clearer
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateTaskRequest req)  // TODO: req!
        {
            var dt = await svc.Add(req);  // TODO: What's dt?
            return CreatedAtAction(nameof(GetOne), new { id = dt.Id }, dt);
        }
        
        // TODO: Week 3 Assignment - Add UPDATE and DELETE methods
        // This time, use GOOD names from the start!
        // Examples:
        // - UpdateTask (not Update or Modify)
        // - DeleteTask (not Remove or Del)
        // - Parameters should be: taskId (not id), request (not req)
    }
}
```

**Services/ITaskService.cs** (Week 2 - Interface with bad names)
```csharp
// WEEK 2: This interface also has bad names - fix them!
namespace TaskFlowAPI.Services
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetAll();  // TODO: GetAll what?
        Task<TaskDto?> Get(int id);    // TODO: Get what by what?
        Task<TaskDto> Add(CreateTaskRequest request);  // TODO: Add what?
        
        // TODO: Week 3 - Add Update and Delete method signatures with good names
    }
}
```

---

## ✅ QUALITY CHECKLIST

Before you submit this repository to students, verify:

### Repository Structure
- [ ] All 21 week folders exist (docs/week-01 through docs/week-21)
- [ ] TaskFlowAPI project compiles without errors
- [ ] TaskFlowAPI.Tests project compiles and example tests pass
- [ ] All NuGet packages are included in .csproj files
- [ ] .gitignore is complete (bin/, obj/, *.db, etc.)

### Code Quality
- [ ] All provided code follows C# conventions
- [ ] Intentional code smells are clearly marked with comments
- [ ] TODOs are specific and actionable (not vague)
- [ ] Example implementations follow best practices
- [ ] No placeholder code (no "// TODO: Implement this later")

### Documentation
- [ ] All 21 week docs have all 11 required sections
- [ ] Clean Code chapter references include page numbers
- [ ] Time estimates are realistic (verified by test run)
- [ ] Success criteria are specific and measurable
- [ ] Getting help section lists actual resources

### Consistency
- [ ] All weeks reference "21 weeks" (not 20 or 27)
- [ ] Terminology is consistent (TaskEntity, not Task class or TaskModel)
- [ ] File paths are correct throughout
- [ ] Week numbers match across all references

### Student Experience
- [ ] Setup takes <30 minutes for new developer
- [ ] Week 1 requires no coding (just setup)
- [ ] Each week's assignment is achievable in 1-2 hours
- [ ] Instructions are clear enough for non-C# developers
- [ ] Tests validate completion (students know when done)

---

## 🎯 TONE & STYLE GUIDELINES

### Voice Characteristics
- **Direct**: "Your job: Refactor every name" (not "You might want to consider refactoring")
- **Supportive**: "If blocked >30 min, seek help" (not "Figure it out yourself")
- **Professional**: Work-appropriate, like a senior developer guiding junior
- **Realistic**: "This is challenging" (not "This is easy")
- **Encouraging**: "You can do this" (not "This might be hard for you")

### What to Avoid
- ❌ Academic language ("In this module, learners will...")
- ❌ Condescending tone ("Obviously, you should...")
- ❌ Vague instructions ("Improve the code")
- ❌ Perfectionism ("Your code must be flawless")
- ❌ Excessive hand-holding (give fish, don't teach fishing)

### Examples

**Bad**: "In this module, you will learn about the importance of meaningful names and hopefully apply these principles to your code."

**Good**: "This week: Refactor every name in TasksController.cs. No abbreviations, no single letters. Every name must reveal intention. You have 50 minutes."

**Bad**: "If you're having trouble, you might want to consider asking for help."

**Good**: "Blocked for more than 30 minutes? Stop. Ask in team chat or attend office hours. There is no excuse for remaining blocked."

**Bad**: "Try to make your functions smaller if you can."

**Good**: "Extract any method longer than 20 lines. Each function should do ONE thing. See examples in docs/week-03-functions-comments.md."

---

## 🚀 FINAL START PROMPT FOR YOU

I'm ready to begin when you confirm understanding of:

1. ✅ **21-week structure** (not 20, not 27)
2. ✅ **Real-world tone** (job training, not school)
3. ✅ **100% or nothing** (no partial credit)
4. ✅ **Comments principle included** (Chapter 4, Week 3)
5. ✅ **All Clean Code chapters covered** (except 8, 12, 13)
6. ✅ **Three scaffold types** (fix smells, build TODOs, modularize)
7. ✅ **1-2 hours per week** (achievable time estimates)
8. ✅ **Complete documentation** (all 11 sections per week)
9. ✅ **Agile discussions** (standups/retros, not lectures)
10. ✅ **Support system** (office hours, chat, mentors)

Confirm you understand these requirements, then I'll give you the go-ahead to start building the repository.

---

## 📝 WHAT YOU'LL DELIVER

A complete GitHub repository containing:
1. **README.md, SETUP.md, WEEKLY_PROGRESS.md** (root files)
2. **TaskFlowAPI/** (complete, working ASP.NET Core project)
3. **TaskFlowAPI.Tests/** (test project with examples)
4. **docs/** (21 weekly instruction files, each with 11 sections)
5. **.github/** (PR template, issue templates)

This repository will be forked by junior engineers who will build production-quality skills through practical application of Clean Code principles in a manageable 21-week program.

Ready to build this? Confirm understanding and await go-ahead.

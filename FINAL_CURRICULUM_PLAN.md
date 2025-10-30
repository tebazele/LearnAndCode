# TaskFlow API Curriculum - Complete Project Context (FINAL)

## 🎯 PROJECT OVERVIEW

This is a complete refactor of In Time Tec's 27-week Learn & Code curriculum into a streamlined **21-week program** with an integrated hands-on coding project (TaskFlow API). The program transforms junior engineers into production-ready developers through practical application of Clean Code principles.

---

## 📋 CORE PHILOSOPHY

### Real-World Preparation
This is NOT academic training - this is **job training**:
- Assignments mirror actual work tasks
- Discussions include agile standups and retrospectives
- Failure is not an option - students must reach 100%
- If blocked, students must seek help from mentors
- No grading, no partial credit - it either works or it doesn't

### Standards
- ✅ Code compiles
- ✅ Tests pass
- ✅ Meets success criteria
- ❌ Not production-ready = not done

If a student cannot complete an assignment, they:
1. Attend office hours
2. Ask in team chat
3. Schedule 1:1 with mentor
4. Review examples and documentation

**There is no excuse for remaining blocked.**

---

## 🎓 STUDENT PROFILE

### Who They Are
- **First-year engineers** at In Time Tec
- **Diverse backgrounds** - some experienced, some career switchers
- **Varied tech stack experience** - may not know C# well
- **Minimum baseline**: Basic understanding of C#, HTML, CSS

### What They Need
- **Practical skills** that transfer to their actual work
- **Concrete examples** of principles (not just theory)
- **Portfolio project** to demonstrate competence
- **1-2 hours per week** (manageable with full-time job)
- **Clear path** from junior to competent professional

---

## 📚 CLEAN CODE COVERAGE (Bob Martin)

### Covered Chapters
- ✅ **Chapter 1**: Clean Code → Week 1 (Quality Manifesto)
- ✅ **Chapter 2**: Meaningful Names → Week 2 (dedicated week)
- ✅ **Chapter 3**: Functions → Week 3 (dedicated week)
- ✅ **Chapter 4**: Comments → Week 3 (integrated with Functions)
- ✅ **Chapter 5**: Formatting → Week 14 (File Organization)
- ✅ **Chapter 6**: Objects & Data Structures → Weeks 5-7 (Entities, DTOs, Services)
- ✅ **Chapter 7**: Error Handling → Week 8 (dedicated week)
- ✅ **Chapter 9**: Unit Tests → Week 15 (dedicated week)
- ✅ **Chapter 10**: Classes → Week 5 (dedicated week)
- ✅ **Chapter 11**: Systems → Weeks 6-7 (Repository, Service layers)

### Removed Chapters (Too Advanced for Year 1)
- ❌ **Chapter 8**: Boundaries (third-party integrations - defer to year 2)
- ❌ **Chapter 12**: Emergence (too abstract/philosophical)
- ❌ **Chapter 13**: Concurrency (threading - defer to year 2)

### Integration Strategy
Each week connects Clean Code reading to practical implementation:
- **Week 2**: Read Chapter 2 → Refactor terrible names in TasksController
- **Week 3**: Read Chapter 3 & 4 → Extract long methods, write good comments
- **Week 5**: Read Chapter 10 → Transform anemic entities to rich domain models
- **Week 8**: Read Chapter 7 → Implement comprehensive error handling
- **Week 15**: Read Chapter 9 → Write unit tests with TDD

---

## 🗓️ 21-WEEK CURRICULUM STRUCTURE

### Phase 1: Foundation (Weeks 1-4)
**Goal**: Establish fundamentals and workflow

- **Week 1**: Introduction & Quality Manifesto
- **Week 2**: Meaningful Names (Clean Code Ch. 2)
- **Week 3**: Functions & Comments (Clean Code Ch. 3-4)
- **Week 4**: Git Basics & Workflow

### Phase 2: Architecture (Weeks 5-8)
**Goal**: Build proper system structure

- **Week 5**: Classes & Encapsulation (Clean Code Ch. 10)
- **Week 6**: Repository Pattern (Clean Code Ch. 11)
- **Week 7**: Service Layer & DTOs (Clean Code Ch. 6, 11)
- **Week 8**: Error Handling & Validation (Clean Code Ch. 7)

### Phase 3: SOLID Principles (Weeks 9-13)
**Goal**: Refactor to follow professional principles

- **Week 9**: Single Responsibility Principle
- **Week 10**: Open/Closed Principle
- **Week 11**: Liskov Substitution Principle
- **Week 12**: Interface Segregation Principle
- **Week 13**: Dependency Inversion Principle

### Phase 4: Quality & Patterns (Weeks 14-18)
**Goal**: Professional practices and collaboration

- **Week 14**: File Organization & Module Structure (Clean Code Ch. 5)
- **Week 15**: Unit Testing & TDD (Clean Code Ch. 9)
- **Week 16**: Code Smells & Refactoring
- **Week 17**: Essential Design Patterns
- **Week 18**: Code Review & Collaboration

### Phase 5: Production Ready (Weeks 19-21)
**Goal**: Polish and deployment readiness

- **Week 19**: API Design & Documentation
- **Week 20**: Performance Basics & Caching
- **Week 21**: Final Polish & Presentation

---

## 🏗️ TASKFLOW API PROJECT

### What It Is
A RESTful API for task and project management built with ASP.NET Core.

### Why This Project
- **Simple domain** - everyone understands tasks and projects
- **Natural complexity** - starts basic, grows sophisticated
- **Mistake-friendly** - easy to violate principles, then fix them
- **Portfolio-worthy** - demonstrates professional API development
- **Real-world applicable** - similar to actual work projects

### Progressive Evolution

**Week 1-4**: Basic CRUD with intentional code smells
**Week 5-8**: Proper architecture (entities, repositories, services, validation)
**Week 9-13**: Refactor everything to follow SOLID principles
**Week 14-18**: Modularize files, add tests, apply patterns, peer review
**Week 19-21**: Polish API design, optimize performance, document

### Final State
By Week 21, students have:
- Production-ready REST API with comprehensive features
- Clean architecture following SOLID principles
- Unit tested with 80%+ coverage
- Well-documented with Swagger
- Properly organized file structure
- Performance optimized with caching
- Portfolio-ready demonstration project

---

## ⏱️ TIME MANAGEMENT (1-2 Hours/Week)

### How We Achieve This

**Pre-Built Structure**
- Complete project scaffold (folders, namespaces, DI config)
- All interfaces and method signatures defined
- Working Program.cs, database context, migrations
- No time wasted on project setup

**Clear Guidance**
- Step-by-step TODO comments in every file
- Detailed weekly documentation (docs/week-XX-topic.md)
- Code examples showing patterns
- Tests that validate completion

**Focused Scope**
- Only 1-3 files to modify per week
- One principle at a time
- No feature creep or scope expansion

**Support Available**
- Office hours for technical help
- Team chat for quick questions
- 1:1 mentoring when stuck
- Example code and reference implementations

### Weekly Time Breakdown Example

**Week 5: Classes & Encapsulation (1.5-2 hours)**
- 15 min: Read assignment doc and Clean Code excerpts
- 20 min: Review examples and understand requirements
- 60 min: Implement encapsulation in TaskEntity (follow TODOs)
- 15 min: Run tests, commit, create PR

**Week 9: Single Responsibility Principle (1.5 hours)**
- 10 min: Read about SRP
- 20 min: Identify violations in TaskService (guided)
- 50 min: Extract TaskMapper and TaskValidator classes
- 10 min: Update DI, test, commit

---

## 🔄 LEARNING APPROACH: Build + Fix + Modularize

### Distribution by Phase

**Phase 1** (Weeks 1-4): **Mix**
- Week 1: Setup (no coding)
- Week 2: **FIX** bad names (80% pre-written with smells)
- Week 3: **FIX** long methods + **BUILD** new ones (50/50)
- Week 4: **APPLY** Git workflow to existing code

**Phase 2** (Weeks 5-8): **Mostly Build (70%)**
- Week 5: **BUILD** entity encapsulation from anemic model
- Week 6: **BUILD** repository implementations
- Week 7: **BUILD** service layer methods
- Week 8: **BUILD** validation and error handling

**Phase 3** (Weeks 9-13): **Mostly Fix (85%)**
- Week 9-13: **FIX** SOLID violations in code they just built
- This is the payoff - students refactor their own work

**Phase 4** (Weeks 14-18): **Mix (60% Fix, 40% Build)**
- Week 14: **MODULARIZE** monolithic files into modules
- Week 15: **BUILD** unit tests
- Week 16: **FIX** code smells identified
- Week 17: **BUILD** design pattern implementations
- Week 18: **REVIEW** peer code

**Phase 5** (Weeks 19-21): **Mostly Polish (70% Fix)**
- Week 19: **REFINE** API design
- Week 20: **ADD** performance optimizations
- Week 21: **POLISH** documentation and presentation

### Why This Works

**Natural Progression**
- Students create problems (Weeks 5-8)
- Then fix those problems (Weeks 9-13)
- This makes refactoring meaningful and memorable

**Authentic Learning**
- Not fixing someone else's code
- Not following a tutorial
- Making real mistakes and fixing them

**Skill Building**
- Week 2: Learn to refactor names
- Week 9: Apply SRP (includes extracting classes like Week 2)
- Week 14: Apply SRP at file level (modularization)
- Concepts reinforce and build on each other

---

## 📂 REPOSITORY STRUCTURE

Students fork this complete project:

```
LearnAndCode/
├── README.md (course overview)
├── SETUP.md (environment setup guide)
├── WEEKLY_PROGRESS.md (student checklist)
│
├── TaskFlowAPI/ (the actual project)
│   ├── TaskFlowAPI.csproj (complete with all packages)
│   ├── Program.cs (complete, working DI setup)
│   ├── appsettings.json (complete with connection strings)
│   │
│   ├── Controllers/
│   │   ├── TasksController.cs (Week 2: has code smells)
│   │   └── ProjectsController.cs (Week 7: TODOs to implement)
│   │
│   ├── Services/
│   │   ├── ITaskService.cs (interface complete)
│   │   └── TaskService.cs (Week 7: implement, Week 9: refactor)
│   │
│   ├── Repositories/
│   │   ├── ITaskRepository.cs (interface complete)
│   │   └── TaskRepository.cs (Week 6: implement methods)
│   │
│   ├── Entities/
│   │   ├── TaskEntity.cs (Week 5: add encapsulation)
│   │   └── ProjectEntity.cs (Week 5: add validation)
│   │
│   ├── DTOs/
│   │   ├── TaskDto.cs (structure provided)
│   │   └── Requests/ (Week 8: add validation)
│   │
│   ├── Data/
│   │   ├── TaskFlowDbContext.cs (complete with config)
│   │   └── Migrations/ (initial migration included)
│   │
│   ├── Validators/
│   │   └── CreateTaskValidator.cs (Week 8: implement rules)
│   │
│   ├── Exceptions/
│   │   └── (Week 8: create custom exceptions)
│   │
│   └── Extensions/
│       └── (Week 14: created during file organization)
│
├── TaskFlowAPI.Tests/
│   ├── TaskFlowAPI.Tests.csproj (xUnit, Moq, FluentAssertions)
│   ├── Examples/
│   │   └── TaskServiceTests.Example.cs (example tests to learn from)
│   └── Unit/ (Week 15: students write tests here)
│
├── docs/
│   ├── week-01-introduction.md (detailed instructions)
│   ├── week-02-meaningful-names.md
│   ├── week-03-functions-comments.md
│   [... one doc per week through week-21]
│   ├── week-21-final-polish.md
│   ├── architecture-diagram.png
│   └── clean-code-quick-reference.md
│
└── .github/
    ├── pull_request_template.md
    └── ISSUE_TEMPLATE/
        └── weekly-submission.md
```

---

## 📝 WEEKLY STRUCTURE

Each week includes these components:

### 1. Weekly Documentation (docs/week-XX-topic.md)

**Required Sections:**
1. **Learning Objectives** - Specific, measurable goals
2. **Clean Code Reading** - Chapter/sections (15 min with summary provided)
3. **This Week's Work** - Clear description of assignment
4. **Files to Modify** - Exact list with line numbers if applicable
5. **Step-by-Step Instructions** - Detailed guidance
6. **How to Test** - Commands to verify work
7. **Success Criteria** - Checklist of completion requirements
8. **Submission Process** - PR creation and review request
9. **Discussion Prep** - Questions to consider for standup/retro
10. **Time Estimate** - Realistic time breakdown
11. **Getting Help** - Where to get unblocked

### 2. Code Files with TODO Comments

**Three Types of Scaffolding:**

**Type 1: Pre-written with Code Smells** (Fix weeks)
```csharp
// WEEK 2 ASSIGNMENT: Meaningful Names
// This code WORKS but has TERRIBLE names.
// Your job: Refactor every name following Clean Code Chapter 2.
//
// Problems to fix:
// - Abbreviations: svc, s, t, dt
// - Unclear methods: Get(), GetOne()
// - Single letters everywhere
//
// When done: Every name reveals intention without comments!

private readonly ITaskService svc;  // TODO: Fix this name!
```

**Type 2: Interface + Implementation TODOs** (Build weeks)
```csharp
// WEEK 7 ASSIGNMENT: Service Layer Implementation
// 
// TODO: Implement this method
// Steps:
// 1. Call _taskRepository.GetAllAsync()
// 2. Map each TaskEntity to TaskDto (use MapToDto helper below)
// 3. Return the list of DTOs
//
// Hint: Use LINQ .Select() for mapping
// Time: ~10 minutes
public async Task<List<TaskDto>> GetAllTasksAsync()
{
    // Your implementation here
    throw new NotImplementedException();
}
```

**Type 3: Monolithic Files to Break Apart** (Modularize weeks)
```csharp
// WEEK 14 ASSIGNMENT: File Organization
//
// This 800-line file contains TOO MANY THINGS:
// - TaskService (core service)
// - TaskMapper (mapping logic) ← Extract this
// - TaskValidator (validation) ← Extract this
// - TaskBusinessRules (business logic) ← Extract this
//
// Your job: Break this file into focused modules
```

### 3. Weekly Discussions (Agile-Style)

**Format (60 minutes):**

**Standup (15 min)**
- Each student shares (2 min max):
  - What I completed this week
  - What I learned
  - What I'm blocked on (if anything)
- Instructor identifies common patterns

**Deep Dive (25 min)**
- Technical discussion on this week's principle
- Live code review of student submissions
- Before/after comparisons
- Common mistakes and fixes

**Retrospective (15 min)**
- What went well this week?
- What was challenging?
- What could improve?
- How can we support each other better?

**Looking Ahead (5 min)**
- Preview next week's assignment
- Clarify expectations
- Remind about office hours/support

---

## 🎯 SUCCESS CRITERIA

### For Students
By Week 21, every student must:
- ✅ Have a working, production-ready TaskFlow API
- ✅ Demonstrate all SOLID principles applied
- ✅ Include 80%+ unit test coverage on business logic
- ✅ Have clean, well-organized file structure
- ✅ Include comprehensive API documentation
- ✅ Be able to explain every design decision
- ✅ Have a portfolio-quality demo video

### Assignment Completion
Each week, code must:
- ✅ Compile without errors
- ✅ Pass all provided unit tests
- ✅ Meet all success criteria in checklist
- ✅ Be submitted via PR before next session

**If any criterion is not met:**
1. Assignment is not complete
2. Student must attend office hours
3. Student must fix and resubmit
4. No partial credit - either done or not done

### Support System
Students have multiple paths to get unblocked:
- **Office Hours**: Scheduled times for technical help
- **Team Chat**: Quick questions, pair programming
- **1:1 Mentoring**: Scheduled sessions for deeper help
- **Documentation**: Examples, guides, reference materials
- **Peer Support**: Students help each other in chat

**Expectation: If you're blocked for more than 30 minutes, seek help.**

---

## 🔧 TECHNICAL REQUIREMENTS

### Development Environment
- .NET 8 SDK
- Visual Studio 2022 or VS Code with C# extension
- Git + GitHub account configured
- SQL Server Express or SQLite
- Postman or Insomnia for API testing

### NuGet Packages (Pre-installed in scaffold)
- Entity Framework Core + EF.Tools
- FluentValidation.AspNetCore
- Serilog.AspNetCore
- Swashbuckle.AspNetCore (Swagger)
- xUnit + Moq + FluentAssertions (test project)

### Skills Prerequisites
- Basic C# syntax (variables, loops, conditionals)
- Basic OOP concepts (classes, methods, properties)
- Basic HTML/CSS (for understanding web concepts)
- Command line basics
- Text editor proficiency

**If lacking prerequisites:** Self-study resources provided in SETUP.md

---

## 📊 PROJECT METRICS

### Time Investment
- **Total course**: 21 weeks
- **Weekly commitment**: 1-2 hours (30-40 hours total)
- **Reading time**: 15-20 min per week
- **Coding time**: 60-90 min per week
- **Discussion**: 60 min per week

### Code Evolution
- **Week 2**: ~300 lines (basic CRUD with bad names)
- **Week 8**: ~1200 lines (architecture in place)
- **Week 13**: ~1500 lines (SOLID refactoring complete)
- **Week 21**: ~2000 lines (production-ready with tests)

### Learning Outcomes
By completion, students can:
- Write clean, maintainable C# code following industry standards
- Apply SOLID principles in real codebases
- Design and implement RESTful APIs
- Write effective unit tests with TDD approach
- Refactor legacy code safely and systematically
- Organize code into proper modules and files
- Collaborate through code review and Git workflow
- Explain design decisions clearly

---

## 🎓 QUALITY MANIFESTO INTEGRATION

In Time Tec's Quality Manifesto emphasizes:
- **Customer-centric design** - Code serves business needs
- **Clear technical documentation** - Code is self-documenting
- **Security best practices** - Input validation, error handling
- **CI/CD and automation** - Tests validate every change
- **Code review culture** - Peer review improves quality

### How Curriculum Integrates
- **Week 1**: Explicit Quality Manifesto discussion
- **Week 2-3**: Self-documenting code (names, functions, comments)
- **Week 8**: Security (validation, error handling)
- **Week 15**: Automation (unit tests)
- **Week 18**: Code review culture (peer review week)
- **Week 19-21**: Production readiness (documentation, performance)

---

## 🚀 EXPECTED OUTCOMES

### For Students
- **Employability**: Production-ready skills
- **Confidence**: Can contribute to real projects immediately
- **Portfolio**: Demonstrable project showcasing abilities
- **Foundation**: Ready for advanced topics in year 2

### For In Time Tec
- **Faster ramp-up**: Juniors productive sooner
- **Better code quality**: Juniors write maintainable code from day 1
- **Reduced tech debt**: Fewer bad practices to unlearn
- **Stronger culture**: Shared vocabulary around clean code

---

This curriculum transforms junior engineers into competent professionals through practical application of Clean Code principles in a real-world project, completed in manageable weekly increments over 21 weeks.

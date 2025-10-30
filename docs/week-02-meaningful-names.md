# Week 2 · Meaningful Names (Clean Code Ch. 2)

## 1. Learning Objectives
- Refactor ambiguous names so code documents itself without comments.
- Align controller, service, and DTO naming with Clean Code conventions.
- Practice batch renaming with Git-friendly commits.

## 2. Clean Code Reading (15 min)
- **Chapter 2: Meaningful Names (pp. 17-34).**
  - Key takeaways: reveal intent, avoid encodings/abbreviations, use pronounceable names.
  - Summary: Good names reduce the need for comments and make defects obvious. Every rename is a design decision.

## 3. This Week’s Work
- Refactor every bad name in `TasksController` and `ITaskService`.
- Update docstring comments where necessary to reflect new names.
- Ensure all new names are consistent across files.

## 4. Files to Modify
- `TaskFlowAPI/Controllers/TasksController.cs`
- `TaskFlowAPI/Services/Interfaces/ITaskService.cs`
- Any other files impacted by renaming (use compiler errors as your guide).

## 5. Step-by-Step Instructions
1. Create branch `week-02/<your-name>`.
2. Read through both files and list every abbreviation or vague name.
3. Refactor constructor parameters, private fields, method names, and local variables.
4. Update XML comments and `nameof` references to match new names.
5. Run `dotnet build TaskFlowAPI.sln` to surface missed references.
6. Stage your changes and inspect diff for any missed renames.

## 6. How to Test
```bash
dotnet build TaskFlowAPI.sln
dotnet test TaskFlowAPI.sln
```

## 7. Success Criteria
- No abbreviations remain (`svc`, `s`, `t`, `dt`, `req`, etc.).
- Method names are verb phrases (`GetAllTasksAsync`, `CreateTaskAsync`, etc.).
- Controller action names align with HTTP verbs.
- Build and tests succeed without warnings.

## 8. Submission Process
1. Commit with message `Week 02 – naming refactor`.
2. Open PR using the template, attach build/test output.
3. Submit weekly issue using the Week Submission template.

## 9. Discussion Prep (Standup & Retro)
- Where did poor naming hide important behavior?
- Which rename felt controversial and why?
- How did you verify you didn’t miss any references?

## 10. Time Estimate
- 10 min – Reading & planning.
- 30 min – Refactoring and compile checks.
- 10 min – Review + PR/issue.
**Total:** ~50 minutes.

## 11. Getting Help
- Share renamed diff in team chat if uncertain about a name.
- Office hours: walk through naming before/after examples.
- Mentor escalation for disagreement or domain naming questions.

# Week 1 · Introduction & Quality Manifesto

## 1. Learning Objectives
- Internalise In Time Tec’s Quality Manifesto principles and how they translate to TaskFlow API work.
- Stand up the repository locally without guidance from mentors.
- Map the 21-week milestones to the TaskFlow API architecture.
- Identify escalation paths when blocked more than 30 minutes.

## 2. Clean Code Reading (15 min)
- **Clean Code – Chapter 1: Clean Code (pp. 1-14).**
  - Focus on the definition of clean code, professional responsibility, and the “Boy Scout Rule.”
  - Summary: Professional developers keep the codebase cleaner with every touch. Quality is non-negotiable, and messy code is a liability to customers.

## 3. This Week’s Work
- Fork and clone the repository.
- Run the TaskFlow API locally and explore Swagger.
- Review repository structure, intentional smells, and weekly docs overview.
- Document your escalation plan (where you ask for help and when).

## 4. Files to Modify
- `WEEKLY_PROGRESS.md`
- `docs/week-01-introduction.md` (fill in “Escalation Plan” section at the bottom)
- No code changes yet—this week is orientation.

## 5. Step-by-Step Instructions
1. Fork the repo on GitHub. Clone your fork locally (`git clone ...`).
2. Follow `SETUP.md` exactly. Stop and document any blockers.
3. Run `dotnet run` inside `TaskFlowAPI/` and verify Swagger at `https://localhost:5001/swagger`.
4. Run `dotnet test TaskFlowAPI.sln` from the repo root. Confirm only skipped tests.
5. Read `FINAL_CURRICULUM_PLAN.md` and skim all 21 weekly docs.
6. At the bottom of this document, fill in the Escalation Plan template (who/where/when).
7. Check off Week 1 in `WEEKLY_PROGRESS.md` once everything above is done.

## 6. How to Test
```bash
dotnet build TaskFlowAPI.sln
dotnet test TaskFlowAPI.sln
```

## 7. Success Criteria
- Repository forks successfully and builds locally.
- Swagger UI reachable and shows TaskFlow endpoints.
- `dotnet test` executes with two skipped tests and zero failures.
- Escalation plan documented in this file.
- Week 1 checkbox ticked in `WEEKLY_PROGRESS.md`.

## 8. Submission Process
1. Create branch `week-01/<your-name>`.
2. Commit changes with message `Week 01 – environment ready`.
3. Open PR using `.github/pull_request_template.md`.
4. Create issue using `.github/ISSUE_TEMPLATE/weekly-submission.md` and link your PR.

## 9. Discussion Prep (Standup & Retro)
- What did you learn about the curriculum structure?
- Where do you expect to struggle?
- What’s your plan when blocked longer than 30 minutes?

## 10. Time Estimate
- 10 min – Fork + clone.
- 10 min – Environment setup + build/test verification.
- 20 min – Read Clean Code chapter + curriculum plan.
- 10 min – Document escalation plan + PR/issue.
**Total:** ~50 minutes.

## 11. Getting Help
- Team chat `#taskflow-api` for quick questions.
- Weekly office hours (see shared calendar invite).
- Schedule 1:1 with mentor if still blocked after chat/office hours.

---

### Escalation Plan (fill this out before submitting)
- **Team chat channel:** `#_______________`
- **Office hours to attend if blocked:** `______________`
- **Mentor escalation path (name + how to contact):** `______________`

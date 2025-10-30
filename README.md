# LearnAndCode: TaskFlow API Curriculum

Build a production-ready ASP.NET Core REST API while mastering Clean Code principles in 21 focused weeks. This repository is forked by junior engineers at In Time Tec as their hands-on job training program.

## Quick Start

1. Fork this repository.
2. Follow the environment checklist in `SETUP.md`.
3. Read `docs/week-01-introduction.md` before touching code.
4. Track completion in `WEEKLY_PROGRESS.md` (100% required each week).

## Course Structure (21 Weeks)

- **Phase 1 · Foundation (Weeks 1-4)** – Quality Manifesto, naming, functions/comments, Git workflow.
- **Phase 2 · Architecture (Weeks 5-8)** – Entities, repositories, services, validation & error handling.
- **Phase 3 · SOLID (Weeks 9-13)** – SRP, OCP, LSP, ISP, DIP applied to the TaskFlow code you just wrote.
- **Phase 4 · Quality & Patterns (Weeks 14-18)** – File organization, testing/TDD, smell hunting, design patterns, peer review.
- **Phase 5 · Production Ready (Weeks 19-21)** – API design, performance & caching, final polish + demo.

## What You Will Ship

- `TaskFlowAPI/` – ASP.NET Core Web API with intentional code smells, TODOs, and EF Core SQLite database.
- `TaskFlowAPI.Tests/` – xUnit project with example tests and Week 15 scaffolding.
- `docs/week-XX-*.md` – Detailed weekly playbooks (11 required sections each).
- `.github/` – PR template and weekly submission issue template to standardise reviews.

By Week 21 you must deliver:
- Clean architecture (Controller → Service → Repository) with SOLID applied.
- TaskFlow database schema + migrations running locally.
- 80%+ unit test coverage on business logic.
- Swagger docs, API versioning, caching, and production-ready README.
- 5-minute demo video walking through the API.

## Expectations

- **Job training, not school**: No partial credit. Your code either works or it doesn’t.
- **Time-boxed**: Each assignment is scoped to 1–2 hours. Verify and call out if it takes longer.
- **Get unstuck fast**: Blocked >30 minutes? Ask in team chat, book office hours, or meet with your mentor. No exceptions.
- **Agile discussions**: Weekly standup + retro questions are built into every doc. Come prepared.

## Support & Resources

- `docs/` includes Clean Code chapter summaries, standup prompts, testing instructions, and help paths.
- `TaskFlowAPI.http` contains example requests for Postman or VS Code REST Client.
- `Quality Manifesto.pdf` and `FINAL_CURRICULUM_PLAN.md` explain the “why” behind every decision.

## Contributing

This repository is production-ready curriculum. Open a PR only when:
- You validated the change with `dotnet build` and `dotnet test`.
- Documentation, TODOs, and time estimates are updated together.
- You followed the PR template in `.github/pull_request_template.md`.

For major changes, create an issue using `.github/ISSUE_TEMPLATE/weekly-submission.md` and tag the program maintainers.

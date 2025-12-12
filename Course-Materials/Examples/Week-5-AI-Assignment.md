# Week 5: AI Tools Assignment

This assignment has two main components:
1. **AI Practical Assessment** - Compare AI-generated code to your manual Week 4 work
2. **AI Ethics Journal** - Reflect on professional responsibility and AI use

**Estimated Time:** 80 minutes total (50 min practical + 30 min ethics)

---

## Part 1: AI Practical Assessment (50 minutes)

### Task Overview
Use an AI agent to complete the same assignments you did manually in Week 4, then critically analyze the differences.

### Step-by-Step Instructions

#### 1. Select Your AI Tool (5 min)

Choose one of the following:
- **GitHub Copilot Chat** (recommended - built-in to Codespaces and has best access to your code)

*If you use any of the below options, you will need to either upload your files individually, or give the LLM access to your GitHub fork:*
- Claude (claude.ai)
- ChatGPT (chat.openai.com)
- Cursor (corporate license available via [Freshrealm Cursor Subscription Request](https://intimetec.freshservice.com/support/catalog/items/118))
- Perplexity AI
- Gemini
- Any other LLM-based coding assistant

#### 2. Create New Branch for AI Work (2 min)

```bash
git checkout main
git pull origin main
git checkout -b week-05-ai-test
```

**Important:** Keep this separate from your Week 4 work!

#### 3. AI-Assisted Refactoring (20 min)

Ask your chosen AI tool to complete the Week 4 assignments:

**Prompt Template:**
```
I need to refactor the GenerateProjectSummaryReport method in ReportsController.cs 
according to Clean Code principles. The method should:
- Be no more than 15 lines
- Extract logical blocks into private helper methods with clear names
- Follow the Stepdown Rule

[Paste the current GenerateProjectSummaryReport method]

Please provide the refactored code with extracted helper methods.
```

**Additional Prompts:**
- Request `UpdateTaskAsync` and `DeleteTaskAsync` method signatures for `ITaskService`
- Request controller actions for `PUT /api/tasks/{id}` and `DELETE /api/tasks/{id}`

#### 4. Test AI-Generated Code (10 min)

```bash
dotnet build TaskFlowAPI.sln
dotnet test TaskFlowAPI.sln
```

If it compiles, test manually:
```bash
dotnet run --project TaskFlowAPI
```

- Test refactored endpoint: `GET https://localhost:5001/api/Reports/project-summary/1`
- Verify new endpoints in Swagger: `PUT /api/tasks/{id}` and `DELETE /api/tasks/{id}`
- Note: New endpoints will return 500 errors (NotImplementedException) - this is expected

#### 5. Document Your Comparison (13 min)

Create `docs/week-05-ai-comparison.md` in your repository with the following analysis:

```markdown
# Week 5: AI Tools Comparison

## AI Tool Used
- Tool: [Name]
- Version/Model: [if applicable]
- Date: [Date]

## Code Quality Analysis

### Build Results
- [ ] Compiles without errors
- [ ] Compiles with warnings: [list warnings]
- [ ] Fails to compile: [error message]

### Runtime Testing
- Manual test via Swagger (projectId=1): [Pass/Fail]
- Expected results returned: [Yes/No]
- Runtime errors: [List or "None"]

### Extracted Methods Comparison

**Methods in common:**
- [List methods both you and AI extracted]

**AI extracted but you didn't:**
- [Method name] - Analysis: [Why did AI extract this? Was it a good decision?]

**You extracted but AI didn't:**
- [Method name] - Analysis: [Why did you extract this? Should AI have extracted it?]

### Naming Quality Comparison

**Example where AI naming was better:**
- AI name: `___`
- Your name: `___`
- Why AI's is better: ___

**Example where your naming was better:**
- Your name: `___`
- AI name: `___`
- Why yours is better: ___

### Boundary Decisions

Did AI extract the same logical boundaries as you, or different chunking?
- [Your analysis here]

### Surprising Extractions

Did AI suggest extracting something you didn't think of? Was it a good idea?
- [Your analysis here]

### Final Verdict

- [ ] Ready to use as-is
- [ ] Needs minor tweaks: [list changes needed]
- [ ] Completely broken: [explain why]

### Key Takeaways

**When should I trust AI-generated code?**
- [Your answer]

**What checks should you ALWAYS do before using AI code?**
1. [Check 1]
2. [Check 2]
3. [Check 3]

**How does this relate to professional responsibility (Week 1)?**
- [Your reflection]

### Agent Quality Assessment

Did the AI agent:
- Provide clear explanations? [Yes/No] - Notes: ___
- Miss any obvious issues? [List them or "None"]
- Hallucinate non-existent problems? [List them or "None"]
- Follow Clean Code principles from Week 4? [Yes/No/Partially]

### What signals tell you to stop iterating with AI and switch to manual investigation?
- [Your answer based on this experience]
```

---

## Part 2: AI Ethics Journal (30 minutes)

Reflect on three professional scenarios involving AI use. Document your answers in the same `docs/week-05-ai-comparison.md` file.

### Scenario 1: AI-Generated Code in PRs (10 min)

**Situation:**
You used GitHub Copilot to generate a `CalculateCompletionPercentage` method for Week 4. It works perfectly. The PR is ready to merge.

**Questions:**

1. **Disclosure:** Should you disclose to your team that AI wrote this code? Why or why not?

2. **Responsibility:** If the code has a subtle bug discovered 6 months later (e.g., division by zero when no tasks exist), who is responsible?
   - [ ] You (the developer who merged it)
   - [ ] GitHub (the AI provider)
   - [ ] The team (for not catching it in code review)
   - [ ] Shared responsibility - explain: ___

3. **Professional Context:** If this was partner code (client paying $200/hour for your expertise), does your answer change?

**Your Position:**
_____________

---

### Scenario 2: AI-Assisted Learning (10 min)

**Situation:**
It's Week 8. Your `TaskRepository.GetByIdAsync` implementation returns an error you don't understand:
```
System.InvalidOperationException: Sequence contains no matching element
```

You ask AI: "Why am I getting this error?" AI immediately shows you the fix: change `Single()` to `SingleOrDefault()`.

**Questions:**

1. **Learning vs Copying:** If you copy the fix without understanding WHY, did you actually learn anything?

2. **The Line:** What's the difference between "AI helping you learn" vs. "AI doing your homework"?
   - Acceptable: ___
   - Unacceptable: ___

3. **Your Policy:** Where is YOUR personal line?
   - I will use AI for: ___
   - I will NOT use AI for: ___
   - I will disclose AI usage when: ___

**Your Reflection:**
_____________

---

### Scenario 3: Intellectual Property & Training Data (10 min)

**Situation:**
GitHub Copilot was trained on millions of public GitHub repositories, including some with restrictive licenses. When you ask it to generate a "task priority algorithm," it produces code that looks suspiciously similar to code you've seen in an open-source project.

**Questions:**

1. **Originality:** Is AI-generated code "original" if the AI was trained on existing code?
   - Your stance: ___

2. **Ownership:** If AI produces code similar to someone's copyrighted work (but you didn't know), who owns the code you ship?
   - [ ] You (you wrote the prompt)
   - [ ] The original author (AI copied their pattern)
   - [ ] The AI company (their model generated it)
   - [ ] Public domain (can't prove direct copying)

3. **Partner Risk:** Should you use AI in partner codebases? What risks exist?
   - Legal risks: ___
   - Reputation risks: ___
   - Mitigation strategies: ___

**Your Answer:**
_____________

---

### Final Reflection: My AI Use Principles

Add this section to the end of your `docs/week-05-ai-comparison.md`:

```markdown
## My AI Use Principles

Based on these scenarios and my practical experience this week, I commit to:

**1. Disclosure:**
I will disclose AI usage when ___

**2. Verification:**
I will always verify AI code by ___

**3. Learning:**
I will use AI to enhance (not replace) learning by ___

**4. Professional Integrity:**
In partner projects, I will ___

**5. Quality Manifesto Alignment:**
The ITT Quality Manifesto value that most applies to AI use is ___ because ___

---

**Signature:** [Your name], Week 5, [Date]
```

---

## Submission

Once you've completed both parts:
1. Save your `docs/week-05-ai-comparison.md` file
2. Commit it to your `week-05-submission` branch (NOT the `week-05-ai-test` branch)
3. Continue with the standard Week 5 submission process

---

## Why This Assignment Matters

**Practical Skills:**
- Hands-on experience with YOUR actual code (not abstract examples)
- Experience AI failures directly (hallucinations, logic errors)
- Builds healthy skepticism ("trust but verify")
- Comparison teaches evaluation skills
- Prepares you for real workplace AI use

**Professional Ethics:**
- Makes abstract ethics CONCRETE (you have to take a stance)
- Prepares you for real workplace scenarios (clients WILL ask about AI)
- Aligns with ITT professional responsibility values
- Forces you to articulate YOUR boundaries (not just follow rules)
- Creates accountability (you've stated your principles in writing)
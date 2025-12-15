# Week 5: AI Tools Assignment

This assignment has two main components:
1. **AI Practical Assessment** - Compare AI-generated code to your manual Week 4 work
2. **AI Ethics Journal** - Reflect on professional responsibility and AI use

**Estimated Time:** 60 minutes total (40 min practical + 20 min ethics)

---

## Part 1: AI Practical Assessment (40 minutes)

### Task Overview
Use an AI agent to complete the same assignments you did manually in Week 4, then critically analyze the differences.

### Step-by-Step Instructions

#### 1. Select Your AI Tool (2 min)

**Recommended: GitHub Copilot Chat** (built-in to Codespaces, has best access to your code, requires no additional setup)

*Alternative options if Copilot is unavailable:*
- Cursor (corporate license available via [Freshrealm Cursor Subscription Request](https://intimetec.freshservice.com/support/catalog/items/118))
- Other LLM-based coding assistant such as:
   - Perplexity AI
   - Claude (claude.ai)
   - ChatGPT (chat.openai.com)
   - Gemini
*Note: Alternative tools will require you to upload files or grant access to your GitHub fork.*

#### 2. Create New Branch for AI Work (2 min)

```bash
git checkout main
git pull origin main
git checkout -b week-05-ai-test
```

**Important:** Keep this separate from your Week 4 work!

#### 3. AI-Assisted Refactoring (20 min)

Use your chosen AI tool to complete the Week 4 assignments:
- Refactor `GenerateProjectSummaryReport` method in `ReportsController.cs`
- Add `UpdateTaskAsync` and `DeleteTaskAsync` method signatures to `ITaskService`
- Implement controller actions for `PUT /api/tasks/{id}` and `DELETE /api/tasks/{id}`

**Example prompt for GitHub Copilot Chat:**
```
I need to refactor the GenerateProjectSummaryReport method in ReportsController.cs 
according to Clean Code principles. The method should:
- Be no more than 15 lines
- Extract logical blocks into private helper methods with clear names
- Follow the Stepdown Rule

[Paste or reference the current GenerateProjectSummaryReport method]

Please provide the refactored code with extracted helper methods.
```
**Continue to prompt for the rest of the week 4 tasks**
#### 4. Test AI-Generated Code (5 min)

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

#### 5. Document Your Comparison (11 min)

Create `docs/week-05-ai-comparison.md` with your analysis:

```markdown
# Week 5: AI Tools Comparison

## AI Tool Used
- Tool: [Name]
- Date: [Date]

## Build and Runtime Results

Did the AI-generated code compile and run correctly?
- [Your answer - what worked, what didn't]

## Comparison Analysis

Compare your Week 4 manual refactoring to the AI-generated version:

### What did AI do better than you?
- [Your analysis]

### What did AI do worse than you?
- [Your analysis]

### What surprised you most about the AI's approach?
- [Your analysis]

### Specific Examples

Give at least one concrete example comparing your code to AI's:
- Method extraction decisions: [Compare a specific extraction]
- Naming quality: [Compare specific names]
- Code organization: [Compare structure]

## Trust and Verification

### Would you trust this code in production?
- [Yes/No/Partially] - Why: ___

### What checks did you perform before deciding?
1. [Check 1]
2. [Check 2]
3. [Check 3]

### Agent Quality

Did the AI agent:
- Provide clear explanations? [Yes/No] - Notes: ___
- Miss any obvious issues? [List them or "None"]
- Hallucinate non-existent problems? [List them or "None"]

### Key Takeaway

What's the most important lesson about using AI for code generation?
- [Your reflection - how does this relate to professional responsibility from Week 1?]
```

---

## Part 2: AI Ethics Journal (20 minutes)

Reflect on three professional scenarios involving AI use. Add these to the end of your `docs/week-05-ai-comparison.md` file.

### Scenario 1: Disclosure and Responsibility (~7 min)

**Situation:**
You used GitHub Copilot to generate a `CalculateCompletionPercentage` method for Week 4. It works perfectly. The PR is ready to merge.

**Core Question:**
Should you disclose to your team that AI wrote this code? If the code has a bug discovered 6 months later (e.g., division by zero when no tasks exist), who is responsible? Does your answer change if this is partner code where the client is paying $200/hour for your expertise?

**Your Position:**
[Write your reflection here]

---

### Scenario 2: Learning vs. Copying (~7 min)

**Situation:**
It's Week 8. Your `TaskRepository.GetByIdAsync` implementation returns an error:
```
System.InvalidOperationException: Sequence contains no matching element
```

You ask AI: "Why am I getting this error?" AI immediately shows you the fix: change `Single()` to `SingleOrDefault()`.

**Core Question:**
What's the difference between "AI helping you learn" vs. "AI doing your homework"? Where is YOUR personal line for using AI in this course?

**Your Reflection:**
[Write your answer here - include: what you WILL use AI for, what you WON'T use AI for, and when you'll disclose AI usage]

---

### Scenario 3: Intellectual Property (~6 min)

**Situation:**
GitHub Copilot was trained on millions of public GitHub repositories, including some with restrictive licenses. When you ask it to generate a "task priority algorithm," it produces code that looks suspiciously similar to code you've seen in an open-source project.

**Core Question:**
Is AI-generated code "original"? Should you use AI in partner codebases? What legal, reputation, and quality risks exist?

**Your Answer:**
[Write your reflection here]

---

### My AI Use Principles

Based on these scenarios and your practical experience this week:

```markdown
## My AI Use Principles

**1. Disclosure:**
I will disclose AI usage when ___

**2. Verification:**
I will always verify AI code by ___

**3. Learning:**
I will use AI to enhance (not replace) learning by ___

**4. Professional Integrity:**
In partner projects, I will ___

**5. Quality Manifesto Alignment:**
The ITT Quality Manifesto value that most applies to responsible AI use is ___ because ___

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
- Experience AI's real capabilities and limitations with YOUR code.
- Learn to critically evaluate AI output (not just accept it).
- Build "trust but verify" habits for professional work.

**Professional Ethics:**
- Articulate YOUR boundaries for AI use (not just follow rules).
- Prepare for real client conversations about AI-generated code.
- Align AI use with ITT values and professional responsibility.
# Week 5: AI Tools & Prompt Engineering

This week, we are focusing on how developers can leverage AI tools and prompt engineering techniques to enhance their research and development processes. We will explore core concepts, best practices, and practical applications of AI in software development.

## 1. Learning Objectives

- Understand the strengths and limitations of Large Language Models and Agentic AI in day-to-day engineering.
- Craft effective prompts that accelerate work.
- Understand the ethical and legal problems associated with AI use in the professional setting, and how these relate to the Quality Manifesto and ITT values.

## 2. Reading & Resources (60-120 min)

- **`learn-and-code-ai-use-rules.md`** - Our AI use policy for this course.

### AI Safety and Ethics:
- **[AI Safety Considerations](https://www.alignmentforum.org/posts/HdWKEWfifaEcXAj4j/ai-safety-fundamentals-curriculum)**

### Understanding LLMs:
(read at least one of the following:)
- **[What are Large Language Models? | A Comprehensive LLMs Guide](https://www.elastic.co/what-is/large-language-models)**
- **[How do large language models work?](https://aws.amazon.com/what-is/large-language-model/)**

### Prompt Engineering:
(read at least one of the following:)
- **[Prompt Engineering Techniques](https://www.promptingguide.ai/)**
- **[Google AI: Prompt Design Best Practices](https://ai.google/static/documents/prompt-design-best-practices.pdf)**
- **[Anthropic's Prompt Engineering Tutorial](https://www.anthropic.com/index/a-guide-to-writing-prompts-for-text-generation-ai)**

## 3. This Week’s Work

- Create a new fork of the original [L&C Repo](https://github.com/In-Time-Tec/LearnAndCode-2.1)
- Use an AI agent to complete the assignments you did manually last week (week 4)
---
   1. Refactor the `GenerateProjectSummaryReport` method in `TaskFlowAPI/Controllers/ReportsController.cs`. 
   2. Extend `ITaskService` with `UpdateTaskAsync` and `DeleteTaskAsync` signatures using expressive parameter names.
   3. Implement controller actions:
   4. `PUT /api/tasks/{id}` consumes `UpdateTaskRequest`, returns `204 No Content`.
   5. `DELETE /api/tasks/{id}` returns `204 No Content` (idempotent).
   6. Leave service/repository implementations as `NotImplementedException` (students will implement in Week 9) but ensure controller flow reads cleanly.
---
- Compare AI-generated work to your Week 4 changes. If you want to bring some of those changes over to your own branch, do so with a comment showing that the code was generated or inspired by AI
- **Part C:** Critical analysis of AI-generated code quality (30 min)
- **Part D:** AI Ethics in Practice scenarios (20 min)

## 4. Files to Modify

***AI CHANGES SHOULD BE DONE ON A SEPARATE BRANCH!***
**don't make the following changes on the AI branch or you will lose them!**

- This file (`Course-Materials/Weekly-Modules/week-05-ai-tools.md`) – append your journal and discussion prompt responses.
- `WEEKLY_PROGRESS.md`
- (optional) any files modified by agentic AI that you would like to bring over to enhance your manual work from last week

## 5. Step-by-Step Instructions

1. Branch `week-05/<your-name>`.
2. Review `learn-and-code-ai-use-rules.md` to understand AI use policy.
3. Complete AI-Assisted Refactoring Challenge <!-- TODO: write these step-by-step -->
**Task:** Compare AI refactoring to your Week 4 solution

1. **Select AI Tool:**
   - GitHub Copilot Chat (built-in to codespaces and has the best access to your code)
   *If you use any of the below options, you will need to either upload your files individually, or else give the LLM access to your github fork*
   - Claude (claude.ai) 
   - ChatGPT (chat.openai.com)
   - Cursor (corporate license can be granted via [Freshrealm Cursor Subscription Request](https://intimetec.freshservice.com/support/catalog/items/118))
   - Perplexity AI
   - Gemini
   - Any other LLM-based coding assistant
   
2. **Open your Week 4 refactored code** side-by-side

3. 
**Comparison:**
- Methods in common: [list]
- AI extracted but you didn't: [list] - Why did AI extract these?
- You extracted but AI didn't: [list] - Why did you extract these?
- **Name quality:** AI names clearer (Yes/No) - Examples: ___

### Analysis Questions

1. **Boundary Decisions:**
   Did AI extract same logical boundaries as you, or different chunking?

2. **Naming Comparison:**
   Whose names are more intention-revealing: yours or AI's?
   - Example where AI was better: ___
   - Example where you were better: ___

3. **Surprising Extraction:**
   Did AI suggest extracting something you didn't think of? Was it a good idea?


### Part C: Critical Thinking - Don't Trust, Verify (30 minutes)

**Task:** Analyze AI-generated implementation quality

### Dynamic Testing (After Running)

11. **Now copy into a test branch:**
   ```bash
   git checkout -b week-05-ai-test
   # Add method to ReportsController.cs
   dotnet build
   ```

**Build Result:**
- ✅ Compiles without errors
- ⚠️ Compiles with warnings: [list warnings]
- ❌ Fails to compile: [error message]

12. **If it compiles, test it:**
   - Manual test via Swagger with projectId=1
   - Does it return expected results? (Yes/No)
   - Any runtime errors? (List them)

**Final Verdict:**
- [ ] Ready to use as-is
- [ ] Needs minor tweaks: [list changes needed]
- [ ] Completely broken: [explain why]

### Lessons Learned

**When should I trust AI-generated code?** 

- What checks should you ALWAYS do before using AI code?
- How does this relate to professional responsibility (Week 1)?]

**Why This Matters:**
- Hands-on with YOUR actual code (not abstract examples)
- Experience AI failures directly (hallucinations, logic errors)
- Builds healthy skepticism ("trust but verify")
- Comparison teaches evaluation skills
- Prepares you for real workplace AI use

---

## 12. AI Ethics in Practice (NEW - Professional Responsibility)

**Goal:** Articulate YOUR ethical stance on AI use in professional development

**Time:** 20 minutes

### Scenario 1: AI-Generated Code in PRs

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

**Your Position (100 words):**
_____________

---

### Scenario 2: AI-Assisted Learning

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

_____________

---

### Scenario 3: Intellectual Property & Training Data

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

**Your Answer (100 words):**
_____________

---

### Deliverable for Ethics Scenarios

**Add to end of `docs/week-05-ai-comparison.md`:**

```markdown
## Part D: AI Ethics in Practice

### Scenario 1: AI-Generated Code in PRs
**Your position:**
[Your 100-word answer]

**Key principle:** [One sentence - what ITT Quality Manifesto value applies here?]

### Scenario 2: AI-Assisted Learning
**Your policy for this course:**
[Your 50-75 word answer]

**Key principle:** [How does this align with "professional responsibility" from Week 1?]

### Scenario 3: Intellectual Property
**Your answer:**
[Your 100-word answer]

**Key principle:** [What does "Customer-Centric Design" mean in context of AI-generated code?]

### Reflection: My AI Use Principles

Based on these scenarios, I commit to:

1. **Disclosure:** I will disclose AI usage when ___
2. **Verification:** I will always verify AI code by ___
3. **Learning:** I will use AI to enhance (not replace) learning by ___
4. **Professional Integrity:** In partner projects, I will ___

**Signature:** [Your name], Week 5, [Date]
```

**Why This Matters:**
- Makes abstract ethics CONCRETE (you have to take a stance)
- Prepares you for real workplace scenarios (clients WILL ask about AI)
- Aligns with ITT professional responsibility values
- Forces you to articulate YOUR boundaries (not just follow rules)
- Creates accountability (you've stated your principles in writing)

---

## 13. 
4. Test AI changes and record any problems in your journal!
5. Compare the AI solutions with your own.
6. Complete AI Ethics in Practice scenarios (see Section 12 below)
7. Summarize outcomes in the Journal section of this doc.

## 6. How to Test

Be sure to test the AI generated changes on the AI fork! And if you bring any changes to this branch, be sure to build before making your PR!
```bash
dotnet build TaskFlowAPI.sln
dotnet test TaskFlowAPI.sln
```

## 7. Success Criteria

- Completed week 4 assignments with the use of AI
- All three ethics scenarios answered with your position
- `docs/week-05-ai-comparison.md` completed with all sections
- Journal and Discussion prep completed

## 8. Submission Process

1.  Create a new branch for your weekly work (e.g., `git checkout -b week-05-submission`).
2.  Commit your changes to this branch (e.g., `git commit -m "feat: Complete Week 5 work"`).
3.  Push the branch to your forked repository on GitHub.
4.  On GitHub, create a Pull Request from your new branch to your `main` branch.
5.  Review, approve, and merge your own Pull Request.

## 9. Journal and Discussion Prep

(Use this section as a journal of your learning. Answer the questions below after completing the reading and assignment. ALSO record any questions or comments you would like to bring up during this week's discussion.)

### Journal:

- *Human Oversight: Describe a time AI output was misleading. How did you detect and correct it?*
**Quality Assessment:**
- Did the agent: 
   - provide clear explanations? (Yes/No)
   - Miss any obvious issues? (List them)
   - Hallucinate non-existent problems? (List them)
- *Core values: How do you believe ITT values and the Quality Manifesto should reflect in our use of AI tools with partner code?*

### Discussion Prep:
- *Share examples of how AI tools enhanced your development process and any unexpected challenges you faced.*
- *Discuss the most effective prompts you created for development tasks and explain your reasoning.*
- *Compare the performance and usefulness of different AI-powered developer tools you experimented with.*
- *Explore the ethical considerations and potential biases in AI-assisted development.*
- *Brainstorm innovative ways to integrate AI tools into your team's development workflow.*
- *What signals tell you to stop iterating with AI and switch to manual investigation?*
- *How will you use AI responsibly in today's highly demanding work environment?*

## 10. Time Estimate

- 60 min – Reading.
- 30 min – New Branch and AI Refactoring Assignment.
- **20 min – Part D: AI Ethics Scenarios (NEW)**
- 20 min - Journal + discussion prep.
- 15 min – Test => PR => Review => Merge.
**Total:** ~3 hours 5 minutes (increased, but structured and concrete).

## 11. Additional Resources

- **[ITT Building with Agents Channel](https://teams.microsoft.com/l/chat/19:meeting_ODU4MDBkOWMtNWRjZi00ZDE1LWFmMzktYTRlZjM0ZDMxMDBk@thread.v2/conversations?context=%7B%22contextType%22%3A%22chat%22%7D)**

### AI Tools for Developers:
- **[Perplexity AI](https://www.perplexity.ai/)** - An AI-powered search engine for quick, accurate research.
- **[GitHub Copilot](https://github.com/features/copilot)** - AI pair programmer for code suggestions.
- **[Cursor](https://www.cursor.com/)** - AI IDE built on VS Code.
- **[Pieces for Developers](https://pieces.app/)** - AI-powered code snippet manager and collaborator.
- **[MarsCode](https://www.marscode.com/)** - AI IDE.
- **[PearAI](https://trypear.ai/)** - AI IDE.

### Video Resources:
- **[Introduction to Prompt Engineering](https://www.youtube.com/watch?v=dOxUroR57xs)**
- **[AI Code Generation Ethics](https://www.youtube.com/results?search_query=ai+code+ethics)**
- **[ITT Tech Forum with Brad Frazier on the Legal Implications of AI](https://drive.google.com/file/d/1XTgfkLuSGeU3LP4hgDL7u_HM3gbmRI1L/view?usp=sharing)

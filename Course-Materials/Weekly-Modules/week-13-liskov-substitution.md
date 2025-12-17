# Week 13: Liskov Substitution Principle (LSP)

This week, we are focusing on the Liskov Substitution Principle (LSP) and how it contributes to writing maintainable, extensible, and testable code. You will learn to ensure that different implementations of the same interface can be substituted without breaking consumers, aligning with In Time Tec's emphasis on technical excellence.

## 1. Learning Objectives

- Understand the Liskov Substitution Principle and why it matters for testing and production code.
- Ensure repository implementations can be substituted without breaking behavioral contracts.
- Create contract tests that verify all implementations honor the same rules.
- Build an in-memory fake repository that behaves identically to the real repository.

## 2. Reading & Resources (45 min)

- **[LSP by Barbara Liskov - Wikipedia](https://en.wikipedia.org/wiki/Liskov_substitution_principle)** — Original definition and the famous Rectangle/Square problem (15 min).
- **[Understanding LSP - Dev.to](https://dev.to/extinctsion/solid-the-liskov-substitution-principle-lsp-in-c-1hl9)** — Practical C# examples showing violations and fixes (15 min).
- **[LSP in Practice - ITU Online](https://www.ituonline.com/tech-definitions/what-is-the-liskov-substitution-principle-lsp/)** — Real-world scenarios and anti-patterns (15 min).

## 3. This Week's Work

- Add explicit behavioral contracts to `ITaskRepository` using XML documentation.
- Create `FakeTaskRepository` — an in-memory implementation for testing.
- Write contract tests that verify BOTH implementations honor the same behavioral rules.
- Fix any discrepancies between real and fake until all contract tests pass for both.

## 4. Files to Modify

- `TaskFlowAPI/Repositories/Interfaces/ITaskRepository.cs` (add contract documentation).
- `TaskFlowAPI/Repositories/TaskRepository.cs` (ensure behavior matches documented contract).
- `TaskFlowAPI.Tests/Unit/FakeTaskRepository.cs` (create — scaffolded with TODOs).
- `TaskFlowAPI.Tests/Unit/TaskRepositoryContractTests.cs` (create — scaffolded with one example test).
- This file (`Course-Materials/Weekly-Modules/week-13-liskov-substitution.md`) — append your journal and discussion prompt responses.
- `WEEKLY_PROGRESS.md`

## 5. Step-by-Step Instructions

1. Create branch `week-13-submission`.

2. **Read About LSP First (45 min)**
   
   Complete all reading before writing code. Pay special attention to:
   - The Rectangle/Square problem (Wikipedia article)
   - What "behavioral contract" means
   - How test fakes can lie if they violate LSP

3. **Document Behavioral Contracts (15 min)**
   
   Open `TaskFlowAPI/Repositories/Interfaces/ITaskRepository.cs` and add explicit contracts to each method's XML documentation.
   
   **Example for GetByIdAsync:**
   ```csharp
   /// <summary>
   /// Retrieves a task by its unique ID.
   /// <para><strong>Contract:</strong> Returns null when task with given ID does not exist. NEVER throws NotFoundException.</para>
   /// </summary>
   Task<TaskEntity?> GetByIdAsync(int id, CancellationToken ct = default);
   ```
   
   **Add contracts for:**
   - `GetByIdAsync` — Returns null when not found (never throws)
   - `CreateAsync` — Returns entity with generated ID > 0
   - `DeleteAsync` — Silently succeeds if ID doesn't exist (idempotent)
   - `GetAllAsync` — Returns tasks ordered by Priority, then DueDate

4. **Create FakeTaskRepository (30 min)**
   
   Open `TaskFlowAPI.Tests/Unit/FakeTaskRepository.cs` (scaffolded with TODOs).
   
   **Your job:** Implement an in-memory repository that honors the SAME contracts as `TaskRepository`.
   
   **Key requirements:**
   - Use `List<TaskEntity>` to store tasks in memory
   - Generate IDs starting from 1 (increment for each create)
   - `GetByIdAsync` returns null when not found (don't throw)
   - `DeleteAsync` silently succeeds when ID doesn't exist
   - `GetAllAsync` returns tasks in same order as real repo (Priority → DueDate)
   
   **Complete all TODOs in the scaffolded file.**

5. **Study the Example Contract Test (10 min)**
   
   Open `TaskFlowAPI.Tests/Unit/TaskRepositoryContractTests.cs`.
   
   You'll find ONE complete example test showing the pattern:
   ```csharp
   [Theory]
   [InlineData(typeof(TaskRepository))]
   [InlineData(typeof(FakeTaskRepository))]
   public async Task GetByIdAsync_WhenNotFound_ReturnsNull(Type repoType)
   {
       // This test runs for BOTH implementations
       // If behavior differs, the test will fail for one of them
   }
   ```
   
   **Study how it:**
   - Tests both implementations with same assertions
   - Creates repository instances using test helper
   - Verifies behavioral contract

6. **Write Additional Contract Tests (30 min)**
   
   Add tests for the remaining contracts (scaffolded with TODOs):
   
   **Test 2: CreateAsync generates ID**
   - Arrange: Create repository and entity
   - Act: Call CreateAsync
   - Assert: `result.Id` should be > 0 for BOTH implementations
   
   **Test 3: DeleteAsync is idempotent**
   - Arrange: Create repository
   - Act: Call DeleteAsync with non-existent ID (999)
   - Assert: Should NOT throw for BOTH implementations
   
   **Test 4: GetAllAsync ordering**
   - Arrange: Create repository with 3 tasks (different priorities)
   - Act: Call GetAllAsync
   - Assert: Results ordered by Priority first, then DueDate for BOTH implementations

7. **Run Contract Tests (5 min)**
   
   ```bash
   dotnet test --filter TaskRepositoryContractTests
   ```
   
   **Expected on first run:** Some tests may FAIL.
   
   **Why?** Real and Fake repositories behave differently (LSP violation).
   
   **Example failures:**
   - Fake throws exception when Real returns null
   - Fake doesn't generate ID when Real does
   - Fake returns different ordering than Real

8. **Fix Behavioral Discrepancies (20-30 min)**
   
   For each failing test:
   1. Identify which implementation is wrong (or if both are)
   2. Check the documented contract in `ITaskRepository`
   3. Fix the implementation to match the contract
   4. Re-run tests
   
   **Common fixes:**
   - Fake: Remove exception throwing, return null instead
   - Fake: Add ID generation logic
   - Real: Add ordering to GetAllAsync query
   
   **Goal:** ALL contract tests pass for BOTH implementations.

9. **Verify Perfect Substitutability (5 min)**
   
   Run all tests:
   ```bash
   dotnet test TaskFlowAPI.sln
   ```
   
   **Success criteria:**
   - All contract tests pass
   - No conditional logic in tests (same assertions for both)
   - You could swap Real ↔ Fake without breaking anything

10. **Commit and create PR**
    ```bash
    git add .
    git commit -m "feat: add LSP contract tests for TaskRepository"
    git push origin week-13-submission
    ```

## 6. How to Test

```bash
# Run contract tests only
dotnet test --filter TaskRepositoryContractTests

# Run all tests
dotnet test TaskFlowAPI.sln
```

**Expected:** All contract tests pass for both `TaskRepository` and `FakeTaskRepository`.

## 7. Success Criteria

- Interface documentation clearly states behavioral contracts for all methods.
- `FakeTaskRepository` implements all methods honoring the same contracts as `TaskRepository`.
- Contract tests pass for BOTH implementations without conditional logic.
- You can explain in your journal why test fakes must honor LSP.
- Week 13 checkbox ticked in `WEEKLY_PROGRESS.md`.

## 8. Submission Process

1. Create a new branch for your weekly work (e.g., `git checkout -b week-13-submission`).
2. Commit your changes to this branch (e.g., `git commit -m "feat: Complete Week 13 work"`).
3. Push the branch to your forked repository on GitHub.
4. On GitHub, create a Pull Request from your new branch to your `main` branch.
5. Review, approve, and merge your own Pull Request.

## 9. Journal and Discussion Prep

(Use this section as a journal of your learning. Answer the questions below after completing the reading and assignment. ALSO record any questions or comments you would like to bring up during this week's discussion.)

### Journal:

- *The Contract Violation: Which contract test failed first? What was the behavioral difference between Real and Fake?*
- *Why It Matters: Imagine your tests all pass using FakeTaskRepository, but production uses TaskRepository. If they behave differently, what goes wrong?*
- *LSP in 2 Sentences: How would you explain LSP to a teammate who's never heard of it?*

### Discussion Prep:

- *What other interfaces in TaskFlowAPI might violate LSP (think: ITaskService, ITaskFilter)?*
- *How will you maintain contract tests as new repository methods are added in future weeks?*
- *Should all interfaces have contract tests, or only some? What's your criteria?*
- *How does LSP relate to the "test fake behaves differently than prod" problem you might have experienced before?*

## 10. Time Estimate

- 45 min — Reading.
- 15 min — Document behavioral contracts in interface.
- 30 min — Implement FakeTaskRepository.
- 10 min — Study example contract test pattern.
- 30 min — Write additional contract tests.
- 5 min — Run tests (first time, some fail).
- 20-30 min — Fix discrepancies until all pass.
- 5 min — Verify and commit.
- 20 min — Journal and discussion prep.
- 15 min — Create PR and merge.

**Total:** ~3 hours 15 minutes.

## 11. Additional Resources

### Understanding Behavioral Contracts

**What is a "behavioral contract"?**

A behavioral contract is a promise about how a method behaves, beyond just its type signature.

**Example: GetByIdAsync**

```csharp
// Type signature tells you:
Task<TaskEntity?> GetByIdAsync(int id);  // Returns TaskEntity or null

// Behavioral contract tells you:
// - Returns null when ID doesn't exist
// - NEVER throws NotFoundException
// - Completes within reasonable time
// - Safe to call with any int value
```

**Why it matters:**

If `TaskRepository` returns null when not found, but `FakeTaskRepository` throws an exception, they have DIFFERENT behavioral contracts. Code that works with one will break with the other (LSP violation).

---

### Contract Testing Pattern

**Structure of a contract test:**

```csharp
[Theory]
[InlineData(typeof(ImplementationA))]
[InlineData(typeof(ImplementationB))]
public async Task MethodName_Scenario_Behavior(Type implementationType)
{
    // Arrange: Create instance of EITHER implementation
    var instance = CreateInstance(implementationType);
    
    // Act: Call the method
    var result = await instance.MethodAsync();
    
    // Assert: SAME expectation for BOTH implementations
    result.Should().Be(expectedValue);
}
```

**Key points:**
- Same test runs for all implementations
- Same assertions for all (no `if (type == Fake)` logic)
- If one fails, you found an LSP violation

---

### Common LSP Violations in Repositories

**Violation 1: Different exception behavior**
- Real: Returns null when not found
- Fake: Throws NotFoundException
- **Fix:** Both return null (or both throw, but be consistent)

**Violation 2: Different ID generation**
- Real: Database generates ID
- Fake: Doesn't set ID (stays 0)
- **Fix:** Fake generates ID starting from 1

**Violation 3: Different ordering**
- Real: Returns tasks ordered by Priority
- Fake: Returns tasks in insertion order
- **Fix:** Fake sorts by Priority before returning

**Violation 4: Different null handling**
- Real: Accepts null values gracefully
- Fake: Throws NullReferenceException
- **Fix:** Both handle nulls the same way

---

### Why This Matters for Testing

**The Problem:**

You write tests using `FakeTaskRepository`. All tests pass. You deploy to production with `TaskRepository`. Everything breaks.

**Why?**

Your fake made promises (threw exceptions, ignored ordering) that the real repository doesn't keep. Your tests lied to you.

**The Solution:**

Contract tests verify both implementations behave identically. If tests pass with Fake, they'll pass with Real.

**This is LSP in practice.**

---

### Examples

- **[Liskov Substitution Example](../Examples/LiskovSubstitution.cs)** — Additional code examples showing LSP violations and fixes.

### External Resources

- **[Rectangle-Square Problem](https://en.wikipedia.org/wiki/Circle-ellipse_problem)** — The classic LSP violation explained (covered in your reading).
- **[Design by Contract](https://en.wikipedia.org/wiki/Design_by_contract)** — Formal basis for LSP and behavioral contracts.

### Optional Deep Dives

- **[LSP Implementation - Stackify](https://stackify.com/solid-design-liskov-substitution-principle/)** — In-depth design discussion.
- **[Contract Testing in Practice](https://martinfowler.com/bliki/ContractTest.html)** — Martin Fowler on testing interface contracts.
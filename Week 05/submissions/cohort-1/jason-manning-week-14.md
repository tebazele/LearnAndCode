# **Week 14: GIT**

I will share the IRIS Projects version control strategy.

## **Table of Contents**

- **[Git Strategy](#git-strategy)**

## **Git Strategy**

Our strategy on the IRIS project is pretty standard I imagine. We use Azure for our version control. Each solution for each app has it's own separate repository of code. So generally speaking the strategy when working on a new work item is as follows:
1. Find a work item and determine which solution/repository the work will need to be done in.
2. Clone down or switch to that repository in our IDE. We use Visual Studio 2022.
3. Switch to the dev branch and do a pull. This is where all the latest code that has passed peer reviews is.
4. Create a new branch with a consistent and meaningful name based on dev branch. Names typically look something like this "UserStory/8525_ISIF_Assessment_Generation" That is a real branch from my local machine. I start with the type of work item then give the work item number and then a meaningful name that corresponds with the work items title separated by underscores for readability.
5. Do whatever work is required and link the work item in one or more commits that are made.
6. Push changes after all work is done and create a pull request that is sent out to a team chat for review.
7. Resolve any comments from the peer review if there are any and push the changes to update the peer review for another round of review.
8. If the peer review is accepted and approved by two approvers besides the author it will merge into our dev branch.

Another thing we do is we have a solution file that has a version number that is generated based on a timestamp. If you push a PR that is behind the current version number a conflict will appear and this helps to prevent someone from undoing any work another dev might have done between creating a branch from the latest from dev and another person getting a PR successfully merged. 

# **Week 14: GIT - Jeff Maughan**

This is my submission regarding git commands and branching strategies.

## **Table of Contents**

- **[Example 1: Interactive Rebase](#example-1-staging-chunks-via-patching)**
- **[Example 2: IRIS Branching Strategy](#example-2-iris-branching-strategy)**

## **Example 1: Staging Chunks via Patching**

On our project we have gotten used to using the tools built into the Visual Studio GUI for creating branches, commits, etc.  In the earlier versions of Visual Studio (pre-2022) the ability to stage changes line by line was not built into the UI, making it difficult to commit different work in different commits if you had been working on a more complicated story. Using the Patch flag on the **`add`** command is a way to achiave some of the same functionality via the command line, allowing you to decide which lines to include in each commit. This essentially allows you to explicitly decide if each chunk belongs in the current commit, so that the commits can be single in purpose.  The command for this might look like this:

```bash
git add -p .
```

## **Example 2: IRIS Branching Strategy**

On our project, we have used a close approximation to the GitFlow branching model. We do have a main branch for each of our repositories, but we really have not merged anything back into them.  

We create feature branches off of our dev branch, merge them back into the dev branch via PRs. When we are ready to create a release, we merge the HEAD of the dev branch into our latest release branch, which initiates a release pipeline to build and deploy our release artifact to our UAT environment, and requires approvals to move from there to the PROD environment. 

Our release branches essentially are serving as our main branch since we have never merged them back into main. 


## **Example 3: Aliases**

I've added some aliases to my .gitconfig file to enhance my git log and create some shorthand aliases when working with git on the command line.

```bash
[alias]
  st = status
  lg = lg1-specific -10
  lg1 = lg1-specific --all
  lg2 = lg2-specific --all
  lg3 = lg3-specific --all

  lg1-specific = log --graph --abbrev-commit --decorate --format=format:'%C(bold blue)%h%C(reset) - %C(bold green)(%ar)%C(reset) %C(white)%s%C(reset) %C(dim white)- %an%C(reset)%C(auto)%d%C(reset)'
  lg2-specific = log --graph --abbrev-commit --decorate --format=format:'%C(bold blue)%h%C(reset) - %C(bold cyan)%aD%C(reset) %C(bold green)(%ar)%C(reset)%C(auto)%d%C(reset)%n''          %C(white)%s%C(reset) %C(dim white)- %an%C(reset)'
  lg3-specific = log --graph --abbrev-commit --decorate --format=format:'%C(bold blue)%h%C(reset) - %C(bold cyan)%aD%C(reset) %C(bold green)(%ar)%C(reset) %C(bold cyan)(committed: %cD)%C(reset) %C(auto)%d%C(reset)%n''          %C(white)%s%C(reset)%n''          %C(dim white)- %an <%ae> %C(reset) %C(dim white)(committer: %cn <%ce>)%C(reset)'
  ```

Executing the **`git lg`** alias, for example, would have a pretty output as seen below:

![Alt text](resources/jeff-maughan-git-lg.png)

And executing the **`git lg3`** alias, will have a more detailed output as seen below:

![Alt text](resources/jeff-maughan-git-lg3.png)
# **Week 14: GIT**

## **Overview of the branching strategy in my projects**

I feel like the concepts and learning that we got in this week are a lot deeper than what I've ever experienced on any of my projects, here at ITT or prior companies. The tutorial did say that the beginning is 90% of what you will run into, but I had heard of a few concepts in the past just not used them. Squashing and cherry-picking are concepts I had heard of, but never actually used. I find both concepts interesting because they sound like they have their uses, but are specific uses.
For instance, cherry-picking is a strange concept in a normal workflow. Either you want all changes in the main branch you're working off of, or you don't. However, this is where cherry-picking can be useful. What if you are working on a feature that requires something that was in progress by another developer who just merged his changes into a specific branch? The merge came with a lot more changes than the specific one or two you want, so you can cherry-pick them.

Something I didn't see mentioned, is stashing. While I've not used reset or revert too often, stashing is something I do a lot. It's sort of a way to "stash" or set aside your changes without having a commit. It goes back to the way the branch was before you made any changes, and you can do things, then unstash. This is incredibly useful when working through merge conflicts (for me at least).

One thing I struggled with on the tutorial was remembering what the commands were after the explanation. There wasn't much help with remembering what the command was for relative refs and forcing branches around.

I'm still really confused on rebasing. This sounds like a fancy merge. You are merging your changes into the branch you're wanting to "rebase" into.

Ultimately, I really do feel like it's the truth when 90% of what you do with Git normally is the basics. Some of these other things are much deeper in their capabilities, but seem to be for very niche situations. I'm very glad there are resources I can google for the instances I need to do something like they do.
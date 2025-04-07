# **Week 7: Joe Calvi**
## **Story Description**

Here was the description of the need for the story I took:

"On the new Auto Ship webpage in the Feature-ltw-integration branch that we will be deploying for the new HBF there is currently a drop down that displays and lets the user search for any order in the Lp_Global_Transfer table. This works in general, but once they start using it and a lot of orders get in this table, I think it will start to get slow. We need to add a day selector to the page just for the Select order portion that looks to show the pallets for and order and allows a reprint. Default the date to the current day and allow them to select whatever they want. 

Add a button to show/hide the search criteria, similar to how the Inquiries page is."

## **Feedback from Code Review**

Below is a comment I received from a partner on one my more recent PRs:

"@Joseph Calvi
It looks like the date selector is working but I think it might make more sense for the user to have it aligned to the right of select order like is in the screenshot in the story.

It also looks like you missed the last point in the story to hide the search criteria on results return and give a button to show/hide. If you look at the inquiries page that is what we are looking for.

Also apparently, I missed adding it in the story but I think if we could add a way to clear what is in entry field with like an X or something that would be great. it is kind of annoying to have to delete it manually.

Let me know if any of that does not make sense."

## **After Implementing Feedback**

There's a few different files affected by the changes in my PR, so I won't include them all here. If needed, I can share my screen and talk about them, though. I for sure missed the things from the original ask that were mentioned in the comment, but I addressed them after the feedback was given. After watching the youtube video on doing PRs like a human, however, I can definitely see some differences in practice. I didn't feel attacked or discouraged, and I didn't take it personally though. The comment was clear on the need, and from it, I was able to get to where I should have gone in the first place.
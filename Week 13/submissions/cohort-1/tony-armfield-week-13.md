# **Week 13: Concurrency & Performance**

**Explanation:**

This week has been a very busy week for me and while I was able to get the reading done, I only had enough time to tie the concepts to a new set of code I'm working with for the time being. Unfortunately, I am unable to show that code in this course. I am at the end of the deadline for submission and do not have time to look for examples in the normal weekly code.

That being said, this was a "perfect timing" kind of week. We are working on a pdf merging service and have placed it in Azure. We ran into speed problems where 300mb files were taking 10+ minutes when the current legacy code (using PHP) takes less than 5. We initially looked at optimizing the code and where that can take place. One thing I noticed monitoring Azure was that we seemed to have a difference in start and processing times between when the team in India sends the files and when I do. After some investigation I found that this simply was an issue with the speed of the internet connection.

Where am I going with this? One thing I identified and discussed with a teammate was configuring our Azure web app to reduce the number of CPU cores allocated to the resource and allowing our code to utilize parallelism and thread safe concepts from this week.

We can configure the resource to utilize the cores of the CPU instead of bottleneck at each job. Our environment requires a script to run every 5 minutes to push any merged documents to a different resource for longer term storage. The thread safe discussion came about because if we don't implement this concept, if the 5 min job is waiting on a process to finish, but we never mark that document in a way the system will know, we could end up with conflicting data points much like the example in the book. Enabling thread safe concepts will allow us to sweep the data in one thread and start a new thread for another job sweep.

I'm not really sure how to implement this concept on the code side, but I think Azure has some built in tools that will allow us to implement these concepts from a non-coding perspective.

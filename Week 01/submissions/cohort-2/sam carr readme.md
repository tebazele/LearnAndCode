Project choice
---------------
I am choosing the Hansen-Rice project for Clean Coding.

Clean Code Feelings
--------------------
Code is clean when it is intuitive, understandable, well-described, and does not do more or less than it needs to. Concerns are separated- methods that operate on data are pure, and methods that perform an effect do not do data transformations. The complex GoF Design Patterns are only used when that complexity is justified, such as when processes are dynamic and in flux at runtime. Simpler data and methods are preferred for their inherent simplicity, but should be replaced the second it's clear there is a need for indirection.

Code is Clean(tm) when any conciseness, precision, understandability, or efficiency is eliminated for the sake of a style checklist. It becomes, paradoxically, both easy to read but incomprehensible. I've been on many Clean Code(tm) projects, and they have all ended up like this. Much of this is because the more indirections there are, the Cleaner(tm) it is. If it is getting too easy to track the logic, then the book advises you Clean(tm) it up by spinning conditions out into class methods with 5+ word names, or better yet, new classes entirely. This creates the artificial illusion of simplicity which also prevents one from finding a simpler or better design, as each method is small but overspecified.

In other words, in my view, Clean Code(tm) raises the bar for quality somewhat, but drastically lowers the ceiling of quality.

Clean Code(tm) has many good ideas, and its heart is in the right place, but it also has, in my view, many bad ideas.
For more information, see the article: https://qntm.org/clean, which has validated my experiences.

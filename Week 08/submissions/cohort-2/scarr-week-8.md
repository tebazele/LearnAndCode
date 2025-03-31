  My project doesn’t have classes. Instead, units of computation are delineated by functions and modules on plain data types. This is a style known as Functional Programming, and can be seen as being the opposite of Object-Oriented Programming. It is SOLID™ by default, and highly Agile™. Plus, it is Data-Driven™ and Scrum™. To top it all off, AI™ Insights™ are Synergized™ effortlessly in such a language. By this I mean that the focus of Functional Programming is on the data itself, not on the combinatorial permutations of possible data systems à la Object-Oriented Programming.

  Yes, it is modular and I even daresay Clean™ to have an AbstractWidgetFactoryBuilder that creates an IWidgetable using approx. 500 one-argument, one-line setter functions to build it from scratch, but it hurts the soul. People are moving away from such a paradigm. Slowly, yes, but surely. In fact, our dearest Uncle Bob He/Himself is now a Functional Programmer. He moved from Java and now primarily uses an FP language called Clojure. This is all true [0].

  Thus, I have decided to take a step in his shoes, and use a language called F#. A similar equivalent for C# as Clojure is to Java (for these purposes, at least). The refactoring I do is not by class, but by function.

  You now see the dilemma. What is the FP equivalent of class refactoring? Probably module refactoring. Okay. Now let’s start.

  I had a FlightTracker module which was an icky sticky bundle of all the random globs of code I had for my project. Instead of that, I am working to separate it out by source of truth. Now there is one module each for: ingesting external APIs, parsing them, sending that information to the data modeler, and building the backend API routes.

  Such a set of modules is so simple and clean that it’s hard to let it go.

[0]: https://blog.cleancoder.com/uncle-bob/2019/08/22/WhyClojure.html

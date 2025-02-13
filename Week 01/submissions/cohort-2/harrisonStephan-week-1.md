## Project Selection

I will be using the Feedlot Manager code for my project. It is a code base that works on creating up-to-date technology for feed lots, which is for cattle care. The framework is React, the coding language for the FE is typescript, and we use redux toolkit for global state management. I have BE code that I can access, but I am only currently working in the FE. The BE is C#, dotNet, and SQL based (if I remember correctly).

## Reflection on Chapter

Next Gen recently took a pause on developing new features for that exact reason. Bad code was preventing the current features from working as expected and anticipated. It took courage to stand up to the managers and get approval for this, but they wanted that feedback. The mess from my project has stemmed from a variety of people and deadlines, Bjarne Stroustrup makes a good point that clean code is more efficient. There aren't unnecessary useEffects that don't always fire when expected, and the useEffect is usually built on in ways that make it worse (it tempts you)! 

When getting into some of the code, the code is difficult to figure out what the code is attempting to do. That according to "Big" Dave Thomas is not good code, I can't figure out what someone else is trying to do. 

I like the quote, "You cannot write code if you cannot read the surrounding code." That is something I am still working on to this day. 

## Discussion Answers

- Clean code is really important, which is something that I have learned as bad code has slowed us down or made it essentially impossible to add new features. As we have refactored and even redone pages, we have gotten to a point where it allows for the code to be built upon. Clean code would have helped us to avoid refactoring so much and redoing code. 
- Feedlot Manager, as mentioned before, is built on Typescript with a React framework and redux toolkit for global state management. It is kind of fragile in some parts and quite robust in others. It needs some love on certain pages and better handling of non-happy-path uses. We are working on implementing some of these principles as the team just finished Clean Coder and we are readig Clean Architecture. 
- I think that the biggest challenge is being able to get the pages to behave in the same way or the expected path without totally rewriting those files. I think that it might be necessary in some cases, but it would be nice if we could just take the existing code and alter pieces of it to get the new functionality. 
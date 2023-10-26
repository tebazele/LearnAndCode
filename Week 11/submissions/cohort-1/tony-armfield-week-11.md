# **Week 11: Design Patterns**
To start, I would like to explain that I found this entire assignment to be really intriguing and interesting. What I thought of as development patterns from my experience was much different than what was layed out this week. I had only really known about MVC and MVVM patterns. However, after going through the material this week, I found that those really are architecture patterns more than design patterns. Also, I found that some of these seem like algorithms from the explanations.

## **Table of Contents**

- **[Builder Pattern](#builder-pattern)**
- **[Singleton Pattern](#singleton-pattern)**
- **[Observer Pattern](#observer-pattern)**
- **[Module Pattern](#module-pattern)**
- **[Decorator Pattern](#decorator-pattern)**

## **Builder Pattern**

I found this one pretty intriguing. It feels counter-intuitive for clean code since you are adding so much code, so many functions. However, I also could see without doing this, passing in a bunch of parameters into the function call would be confusing ("what is this 'false' and this 'null?'") but breaks one of the clean code rules that too many parameters in the function call is bad, too.
However, I feel like it's easier to read and follow when someone uses the Builder Pattern and keeps my anxiety down when debugging code.

## **Observer Pattern**

I find this one to be pretty common as it is, but I do see that this can get to be too large too quickly. Instead of instantiating the class when/as it's needed, this creates a bunch of observers that could get quite big. Then, you have 1 event trigger for all of them and that can drag the system performance down. I'm not sure if this is a consideration for front-end technologies, since these design patterns seem to be focused on front-end, but I'm wondering if this is one of the less liked patterns?

## **Module Pattern**

Isn't this the whole point of technologies like React and Angular? I mean, everything is broken up into nice neat little modules that are reusable anywhere, right? Is this specifically a design pattern and not just "coding practices?"

## **Proxy Pattern**

The article that compared this to a credit card made all of the other content make complete sense. I honestly had no idea why we would want to create a proxy until that scenario was described. While I do understand it, I'm just not sure of where it would be applied in projects I've worked on. However, I'm starting to get more familiar with my project's legacy and future code bases, so I have a feeling I'm going to find this in our new PDF service. I'll keep an eye out.

## **Summary**

So, I found this week's reading/videos really heavy. I had a hard time getting through all of the content and I am still kind of confused on some of the design patterns and their application (Modules still confuse me on why we even separate that as a design pattern), but one thing I will definitely take away from this is this:

I may have been programming my entire career with patterns and not even know about it. I think of it as just "normal" programming with no reason to make it make sense with a structured approach. However, it does still make sense to not use patterns in some circumstances simply because it's just too cumbersome to create it. Liek the Refactoring Guru article said "For example, the Strategy pattern can be implemented with a simple anonymous (lambda) function in most modern programming languages." and I feel that exact same way with the Module pattern. Some languages just have it naturally implemented.
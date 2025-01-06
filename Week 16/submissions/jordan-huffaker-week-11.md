# **Week 11: Design Patterns**

## **Table of Contents**

- **[Chain of Responsibility](#chain-of-responsibility)**
- **[Adapter Pattern](#adapter-pattern)**
- **[Observer Pattern](#observer-pattern)**

## **Chain of Responsibility**

The Chain of Responsibilty pattern sparked my interest because it's a very different approach to completing consecutive steps than I am used to. I would never have thought to have each handler refer to another handler and pass the request down in a chain. Typically, I would create instances of each class required and then call them one by one.

To me, the most interesting aspect of the Chain of Responsibility is that each handler can prevent the next handler from being called, and makes it very easy to add or remove handlers from the chain. This is a very flexible approach to handling requests and allows for a lot of customization.

## **Adapter Pattern**

The Adapter pattern (or wrapper) has intrigued me since we discussed boundaries several weeks ago. It's pretty common for our code to not meet the requirements of the third-party apps we use and vice versa, and wrapper will help to alleviate the issue without making our code dependent on the third-party app and its requirements. Software is constantly changing and getting replaced, so it's important to be able to adapt to those changes without having to rewrite our code. Additionally, the Adapter pattern respects the Open/Closed principle by allowing us to add new adapters without modifying existing code.

The only con I see the the Adapter pattern is having to create new classes for each adapter, but I see this as a small price to pay for the benefits it provides.

## **Observer Pattern**

The Observer pattern is a useful pattern for tracking changes to an object, especially if we are wanting the subscriber to kick off an action as well. It's flexible and allows for a lot of customization, such being able to create multiple subscribers for just one publisher. It also allows for the publisher to notify subscribers of changes without knowing anything about them, which is a great way to keep code loosely coupled. The closest thing I've seen to an observer is the useState hook in React, so I was curious to look at this from a non-front-end perspective. The only con I can identify is that the subscribers are notified in no specific order, but I imagine for the most part that this shouldn't be a big issue.

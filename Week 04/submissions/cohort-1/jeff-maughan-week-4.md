# **Week 4: Code Review - Jeff Maughan**

This README showcases an example of a code review process with a focus on improving code quality and maintainability. The purpose of this example is to demonstrate the positive impact of code review and implementing feedback on software quality and technical excellence.

## **Table of Contents**

- **[Before Code Review](#before-code-review)**
- **[Feedback from Code Review](#feedback-from-code-review)**
- **[After Implementing Feedback](#after-implementing-feedback)**
- **[Code Review Impact](#code-review-impact)**

## **Before Code Review**

```bash
├── Plugins
│   ├── ClaimAdminTable
│   └── ClaimAdminXmlApi
└── .gitignore
```

## **Feedback from Code Review**

1. Relocate **`ClaimAdminTable`** class to a more appropriate location in the file structure. This was for the same PR that Jason Manning used for this assingment, and we had two levels of mentors looking at it. I had suggested we should put it in an existing folder called Adapters, although it didn't quite feel like the right place for it, so I mentioned Scott Colson to bring him into the review, and he suggested we create a new folder called DataContracts. (We have this in other solutions, but hadn't been used yet in this one.)

## **After Implementing Feedback**

```bash
├── Plugins
│   ├── DataContracts
│   │   ├── ClaimAdminTable
│   └── ClaimAdminXmlApi
└── .gitignore
```

## **Code Review Impact**

The code review process and the subsequent implementation of feedback have led to the following improvements in the code:

1. Keeps the DataContracts in an expected place in the code structure.
2. Keeps the top level of the plugin directory free of clutter that doesn't belong there, reserving it for the actual plugin code.
3. Helped both Jason and I with considerations for future placement/organization of files.

These changes have made the code more readable, maintainable, and adherent to best practices, showcasing the importance of code review in ensuring high-quality software.

# **Mike DiLulo - Week 2: Meaningful Names**

## **Table of Contents**

- **[Introduction](#introduction)**
- **[Changes Made](#changes-made)**
- **[Reflection](#reflection)**

## **Introduction**

This week in learn and code we focused on the importance of naming things throughout your project. While I am in a low code no code environment, naming conventions from a declarative (non programming) standpoint can be very important in the project as well. Here are a few examples that I came across this week.

## **Changes Made**

Here are some examples of the changes I made:

1. **Before**:

Name of field: validation key received date

   **After**:

Name of field: validation key received

   **Reason**: Adding context to this field naming convention, the validation key received is a field that is a randomly generated globally unique identifier (string). When you add date to the end of the field, you can assume as a programmer that a date is involved. This is not the case at all. Thankfully having the experience of working on this particular part of the project, I was able to spot the issue, explain the issue and fix it. Somebody who might be stepping into the project would have had to do some research. They would have found out that the field is generated using an automatic process as well, which for a date, you wouldn't expect to look. Great example for this week's learn and code lesson.

   2. **BEFORE**

   Topic: Avoiding Disinformation
   Name of Entity (Table): Form IC53 Submission

   **AFTER**

Name of Entity (Table): IC53 Submission

**REASON**: This is a common pitfall I happen to find myself in from time to time. In the project I am working on the form, so therefore I add 'Form' to the beginning or end of the field when in reality it is not a form at all. It is a table or entity. I spoke on this during the L&C session and it's just something that I need to get better about as the time goes along. One big reason for the change is using it in other parts of the project, it might not always be a form I am working with. 


## **Reflection**

Taking the time to refactor in the IRIS project to have more meaningful names has made a difference in the way the code is improved and has readability. Going through that chapter I was able to point out things that I do as a developer and things to look out for. I will be applying the principals that Clean Code has for naming conventions with every project I am on.

I've also had to write technical documenation for the IRIS project, and not just for developers but for members at the IIC. This really gave me the perspective that even though I can understand the documentation, there is always a way to be more clear so somebody who isn't technical can read and understand what is going on in the project. While the documentation was really watered down, it helped me really understand the ins and outs of the plugin I was writing it for. 
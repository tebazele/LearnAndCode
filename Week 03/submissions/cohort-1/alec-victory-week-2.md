# **Alec Victory - Week 2: Meaningful Names**

## **Table of Contents**

- **[Introduction](#introduction)**
- **[Changes Made](#changes-made)**
- **[Reflection](#reflection)**

## **Introduction**

This week, we focused on the importance of meaningful names in code and how they contribute to clean code principles. I have identified some naming conventions in the MarkMonitor project to help with readability.

## **Changes Made**

Here are some examples of the changes I made:

1. **Before**:

   ```cs
   getAuthenticatedUserId(){
       return getUserId()
   }
   getAuthenticatedUserAccountId(){
       return getUserAccountId()
   }

   ```

   **After**:

   ```cs
   TBD
   getAuthenticatedUserId(){
   }
   getAuthenticatedUserAccountId(){
   }

   ```

   **Reason**: I know this naming convention needs changing but I'm not sure of how it needs changed. It is descriptive and conveys the purpose of the functions but it's likely to be confused with each other. I ran into an issue myself where I was copy+pasting these exact methods when I was refactoring these methods to add conditional checks and tests were failing because I didn't change the **`getUserAccountId`** method. At first glance it looked like it belonged in the AuthenticatedUserId method which caused maintainability issues.

2. **Before**:

   ```cs
   AlpineAuthenticationToken token = getAlpineAuthentication()

   ```

   **After**:

   ```cs
   AlpineAuthenticationToken alpineAuthenticationToken = getAlpineAuthentication()

   ```

   **Reason**: Expanded the token variable to it's object name for better understanding of what the variable is being used for

3. **Before**:

   ```cs
   Authentication auth = getAuthentication();

   ```

   **After**:

   ```cs
   Authentication authentication = getAuthentication();

   ```

   **Reason**: Renamed **`auth`** to **`authentication`** for a clearer understanding of the variable's purpose.

## **Reflection**

Refactoring the MarkMonitor project to have more meaningful names has made a difference in the way I read the code and I believe have improved it's maintainability. There is one change that I didn't complete because I would like to have a discussion/feedback on. These changes help with understanding what the variable objects are being used for and you get a clear understanding when referecing the object in the method process.

I will be applying these principles to the rest of the project as I run across them and continue to improve the readability of code.

# **Jordan Huffaker - Week 2: Meaningful Names**

## **Table of Contents**

- **[Introduction](#introduction)**
- **[Changes Made](#changes-made)**
- **[Reflection](#reflection)**

## **Changes Made**

Here are some examples of the changes I made:

1. **Before**:

   ```cs
   animalsInHospital?.map(item => ...)

   ```

   **After**:

   ```cs
   animalsInHospital?.map(animal => ...)

   ```

   **Reason**: Changed **`item`** to **`animal`** since the map function is looping through a list of animals, not items.

2. **Before**:

   ```cs
   export const fetchAnimalsIds = ...

   ```

   **After**:

   ```cs
   export const fetchAnimals = ...

   ```

   **Reason**: Renamed **`fetchAnimalIds`** to **`fetchAnimals`** since this function is fetching animals, not animal id's.

## **Reflection**

In "Clean Code," Uncle Bob says, "Readers shouldn't have to mentally translate your names into other names they already know." This quote points out that readers shouldn't have to mentally map the variable and function names they see. For instance, in my second example above, the function was called **`fetchAnimalIds`**, but the function is actually retrieving animal Id's. As a user, each time I read this function, I have to remember that this function name is not indicative of its true behavior.

If we can give variable and functions names that accurately describe their true behavior, then we can minimize the mental gymnastics that us and other developers have to do to understand the code.

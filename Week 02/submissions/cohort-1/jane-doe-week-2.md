# **Jane Doe - Week 2: Meaningful Names**

## **Table of Contents**

- **[Introduction](#introduction)**
- **[Changes Made](#changes-made)**
- **[Reflection](#reflection)**

## **Introduction**

This week, we focused on the importance of meaningful names in code and how they contribute to clean code principles. I have refactored the Online Bookstore project I chose for this course by improving variable names to make the code more readable and maintainable.

## **Changes Made**

Here are some examples of the changes I made:

1. **Before**:
    
    ```cs
    List<Book> bks;
    
    ```
    
    **After**:
    
    ```cs
    List<Book> books;
    
    ```
    
    **Reason**: Changed the abbreviation **`bks`** to the full word **`books`** for better readability.
    
2. **Before**:
    
    ```cs
    void dispOrdDetls(Order ord)
    
    ```
    
    **After**:
    
    ```cs
    void displayOrderDetails(Order order)
    
    ```
    
    **Reason**: Expanded the abbreviated method and parameter names to their full words for better understanding of their purpose.
    
3. **Before**:
    
    ```cs
    private Date crtDt;
    
    ```
    
    **After**:
    
    ```cs
    private Date creationDate;
    
    ```
    
    **Reason**: Renamed **`crtDt`** to **`creationDate`** for a clearer understanding of the variable's purpose.
    
4. **Before**:
    
    ```cs
    public void updPrc(double prc)
    
    ```
    
    **After**:
    
    ```cs
    public void updatePrice(double price)
    
    ```
    
    **Reason**: Expanded the abbreviated method and parameter names for better readability and understanding of their purpose.

## **Reflection**

Refactoring the Online Bookstore project to have more meaningful names has made a significant difference in the code's readability and maintainability. The changes allow for better understanding of the variables, methods, and their purposes without having to dig deeper into the code. I have also discussed the role of clear technical documentation in the Quality Manifesto and understood how it plays an essential part in making code maintainable and more accessible to all team members.

I'm looking forward to applying these principles to the rest of the project and continuing my learning journey with the Learn & Code Curriculum.

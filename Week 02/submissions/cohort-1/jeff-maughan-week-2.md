# **Jeff Maughan - Week 2: Meaningful Names**

## **Table of Contents**

- **[Introduction](#introduction)**
- **[Changes Made](#changes-made)**
- **[Reflection](#reflection)**

## **Introduction**

This week, we focused on the importance of meaningful names in code and how they contribute to clean code principles. I focused my efforts this week on the names for our new data structure in the application for the fiscal department.

## **Changes Made**

Here is one example of a change I made this week:

1. **Before**:
    
    ```mermaid
    erDiagram
        ISIF-TOTAL ||--o{ ISIF-REPORT : groups
        SURETY ||--o{ ISIF-REPORT : submits
        SURETY ||--o{ PAYMENT : submits
        SURETY ||--o{ ISIF-ASSESSMENT : "is billed"
        ISIF-ASSESSMENT ||--|{ PAYMENT : has
        ISIF-ASSESSMENT ||--o{ PENALTY : has
        ISIF-REPORT ||--o{ PAYMENT : has
    
    ```
    
    **After**:
    
    ```mermaid
    erDiagram
        SURETY ||--o{ ISIF-REPORT : submits
        SURETY ||--o{ ISIF-ASSESSMENT : "is assessed"
        ISIF-REPORTING-PERIOD ||--o{ ISIF-REPORT : groups
        ISIF-REPORT ||--|{ ISIF-ASSESSMENT : informs
        ISIF-ASSESSMENT ||--|{ ISIF-BILL : has
        ISIF-BILL ||--|{ ISIF-TRANSACTION : has
        ISIF-REPORT ||--o{ ISIF-TRANSACTION : has
    
    ```
    
    **Reason**: Because this is not in the code, but in the data structure, I chose to represent this as a mermaid diagram. I'm hoping the markdown displays it correctly. The tables associated with the Idaho Second Injury Fund reporting and the subsequent assessments, bills, payments and penalties was not straightforward in the old system. Focusing just on the naming conventions, we changed the ISIF Totals table to be named the ISIF Reporting Period, which will still include summary information about the period in question.  We also split the assessments table into two tables, both to establish the correct data structure, as well as to make it more apparent what and assessment actually is/means to the commission.  In the old system, they were called assessments, but what they were really recording in that table were the bills.  Splitting the tables out and naming them appropriately give them the context needed to understand their data more completely.  Lastly, we merged two tables together to form the ISIF Transactions table. This will contain payments, penalties, and writeoffs that are applied against both the reports and the bills/assessments. 

## **Reflection**

As I have interacted with other team members regarding the importance of choosing names that describe the intent of the thing they are naming, whether it be a variable, a function name, or a table/column name in our database, it has highlighted that the required effort to create meaningful names has a large downstream impact for all who will touch or use that application in the future. In some cases, we even opted to select a schema name from the solution domain, but a display name from the problem domain so that both developers and end users are perfectly clear about what a particular field means in the new application. 

I'm excited for the extra thought that is taking place by my other team members that are part of this Learn and Code cohort.

# **Week 3: Functions - Refactoring**

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Refactoring Explanation](#refactoring-explanation)**

## **Before Refactoring**

![image](https://github.com/In-Time-Tec/LearnAndCode/assets/137820800/b3b0d104-c7fa-4c3a-bf92-8cf94aa0ed36)



## **After Refactoring**

![image](https://github.com/In-Time-Tec/LearnAndCode/assets/137820800/ee1e2e3b-723d-4ebd-ac5d-63aa845dbc03)


## **Refactoring Explanation**

My change was actually very simple, but I think will be helpful for readability and maintainability of the plugin's unit test that I altered. 

1. I changed a variable name from preImagePremiumTaxPeriodName to currentPremiumTaxPeriodName. PreImage is a microsoft dynamics snapshot of the database as it is currently. It simply means the current value before the update. I thought PreImage might be confusing when read, especially by someone unfamiliar with how dynamics works. Current is more accurate and readable than preImage I felt.
2. I also realized that even though I have expectedPremiumTaxPeriod name I actually had the expected value in the actual argument spot and vice versa. So I made the change to have the expected value in the appropriate location and the actual value in the correct location.

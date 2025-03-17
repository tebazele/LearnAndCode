# Week 2 Assignment - Naming

## Example

This example is a piece of high-level code that runs in test setup and is used to get all valid insurance plan ids. Robot Framework allows and encrourages spaces in keyword names. Variables are wrapped with {}, and the preceding sign indicates if it should be treated as a single value '$' or a list '@'.

```
Get all plans id and restrict test to valid environments
    Restrict Tests To Valid Environments
    Get All Legacy Plans Id
    Get All Gemstone Plans Id
    @{_AllPlans_}   Create List
    Append To List    ${_AllPlans_}    @{_AllPlansLegacy_}    @{_AllPlansGemstone_}
    Set Test Variable   ${_AllPlans_}
```

This shows some decent naming practices and some bad naming practices.

1. There are a few ways that we could differentiate between 'Legacy' and 'Gemstone' plans (Within the project team, it is pretty commonly known that Gemstone is the new set of databases from a major upgrade that completed last year, and Legacy is the old ones).I chose to use the names 'legacy' and 'gemstone', as they reflect why we need to combine data from two separate databases (getting old records that were not migrated off, but also haven't expired yet, and getting the new records that have been created since the migration to the gemstone databases). Although even this may not be perfect, espicially as time goes on and that migration is farther in the past (I believe by tht point there will be nothing left on legacy to retreive). If I had named them after the databases types that they were on ('sybase' and 'mssql'), then there wouldn't even be a hint of why we needed to combine those two results.
2. In this keyword we wrap test-level variables in underscores - this adds emphasis to them, which I think is a good thing. However, that style is not consistently applied throughout the test repository. We could remove the underscores and keep the test-level variables in upper camel case. That is consistently applied across the repository and emphasizes the variables without adding noise like the underscores. 
3. We use a lot of test-level variable in this keyword (scoped between a local variable and a global variable.). Dependence on these could be reduced by changing the Get Plan Ids keywords to return a value instead of setting a test variable. We could configure this to return a value as well, but I think that would cause too many variables to need to be passed around at the top level of the tests. Reducing the number of test-level variables reduces the number of naming conflicts and scope problems that can occur. It also improves readability by not obfuscating what data a keyword is returning/making available.

```
Get all plans id and restrict test to valid environments
    Restrict Tests To Valid Environments
    ${legacyPlanIds}    Get All Legacy Plans Id
    ${gemstonePlanIds}  Get All Gemstone Plans Id
    @{AllPlans}   Create List
    Append To List    ${AllPlans}    @{legacyPlanIds}    @{gemstonePlanIds}
    Set Test Variable   ${AllPlans}
```

## Impact
Most of our time writing new code is reading all of the code that our new code interacts with. And since most of what we are reading is things that we have named, then when variables and functions are named well, we can read code faster and improve the entire development process. Good names should fit into both the Technical Domain and the Project Domain. 
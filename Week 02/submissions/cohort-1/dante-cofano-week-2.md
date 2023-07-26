Week 2 - Dante Cofano
_________________________

Introduction

The readings for this week focused on meaningful names that convey intent and are easy to understand. Independent of the structure of the overall program, names can be informative to readers to help them understand what code is doing, and at worst, bad names can be actively disinformative and hinder understanding.

Changes Made

$duplicate -> $duplicateHolidayExists
Made more clear that it is talking about duplicate holidays, also before it was unclear that it was a boolean, it could have been storing a duplicate value

$filteredUsers -> $filteredSQLUsers
filteredUsers is filtered using rmGroupUsers as a reference, but it is actually a filtered list of data from the SQL server

$levelsCodes -> $levelsFields
The original name was a holdover from when this variable only held the codes for each of the levels. At a certain point it was realized that this would have to be a table with fields for both the codes and descriptions, but the name of the variable was never changed.

$customFieldsUpdated -> $customFieldIDsUpdateNeeded
Original name doesn't really reflect that it's a boolean seeing if the IDs of the custom fields stored locally need to be updated because fields were added/changed in resource manager

Reflection

These name changes that I made primarily reflect the principle in Learn and Code that names should be informative  and convey intent. In these instances, my goal with these renames was to make it clearer what kind of data is stored in these variables, where the data comes from, and what the variable will be used for. In the case of $levelsCodes, that name was actively disinformative and so definitely had to be changed. When someone reads this code, better naming will allow them to understand it in a simple, sentence-like structure as opposed to having to decipher what certain elements of the code are from their unclear names.

I will continue to use these principles in my future endeavors. 

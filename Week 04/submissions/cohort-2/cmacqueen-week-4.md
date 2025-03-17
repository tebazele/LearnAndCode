# Caleb MacQueen Week 4 Functions Assignment

For this week's assignment, I will be refactoring a keyword that we use in our automated tests to validate that a list returned from the API was sorted properly. I'll probably describe it mostly in pseudocode here, but am happy to show the whole thing during the meeting.

The initial keyword is 17 lines long - so it is not excessive, but also could be simplified. It accepts 4 arguments, which indicates a degree of complexity and multi-tasking. There are a few places where logic can be simplified, or code styles can be applied more consistently, and this will also help. There are a few limitations I have in robot framework because it is more script oriented than object oriented. I'll try to call those out as they come up.

The refactored keyword is 9 lines long and 2 additional helper functions were created. I removed one argument, so now it only accepts three arguments.

On to the keyword itself: its job is to validate that a list was sorted properly by the API. To do this, it sorts the list itself (in python), and then compare the lists together and assert that they are identical. Here's a description of that original functionality:
1. Accept arguments: API Response, Sort Column, Sort Direction, Date Format
2. Set up variables to store the original list and the expected list. This is done by extracting just the 'column' that we want from each entry in the JSON response, and copying those into each list.
3. If the list is a date.
    1. If the sort direction is ascending, sort the list as a date
    2. If the sort direction is descending, sort the list and reverse it as a date
4. If the list is not a date (and should be sorted as a string)
    1. If the sort direction is descending, sort the list and reverse it
    2. If the sort direction is ascending, sort the list
5. Compare that the lists should be equal

In addition the length/arguments, we have nested conditionals, code that can be simplified, and inconsistently organized logic (For example: the date conditional check if ascending else descending, while the string conditional checks if descending else ascending).

In my refactoring:
1. I merged the sort column and sort direction arguments into a single sort dictionary. (If this was object oriented and this code was in a class, the json response and the date format could be set in the constructor, or the date format could be handled with inheritance)
2. I improved the code for setting up the actual and expected lists
3. I removed the nested conditionals by having the innards of each conditional moved to a helper keyword.
4. I modified the conditionals in the helper keywords so that they both follow the pattern of if descending else ascending

Bonus thoughts:
Another approach to the nested conditionals would have been to separate them into separate conditionals at the same level. So we would have a conditional to sort the list based on either a date or a string. Then separately, we would ahve had a conditional to reverse the list if the sort order was descending.

This keyword is still doing two things: It prepares the expected result and it compare the expected and actual results. Those two could be separated from each other, but that would have taken more time and required more changes to the structure of the test than I had time for at the moment. As things stand now, I think the refactoring has accomplished my goal of making the keyword more readable. (Also this would only remove like 1 line of code from the function, so while it might save on complexity, impact on the size of the function is negligible)

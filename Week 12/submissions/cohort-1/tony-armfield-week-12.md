# **Week 12: Emergent Design**

This README showcases examples related to the concept of emergent design, focusing on applying principles learned from Clean Code and other resources that can result in improvements to your codebase through continuous, iterative enhancements.

## **Table of Contents**

- **[Example 1: Refactoring and Simplifying Code](#example-1-refactoring-and-simplifying-code)**

## **Example 1: Refactoring and Simplifying Code**

Before:

```cs
function format_email ($employeeid) {
   global $name_list;
   
   if(array_key_exists($employeeid, $name_list)){
      $output = $name_list[$employeeid]['email'];
   } elseif($employeeid == 'accountspayable'){
      $output = 'accountspayable@email.com';
   } elseif($employeeid == 'qaprogram'){
      $output = 'qaprogram@email.com';
   } else {
      $output = '[not assigned]';
   }
   
   return $output;
}

```

After:

```cs
function format_email ($employeeid) {
   global $name_list;
   
   if(array_key_exists($employeeid, $name_list)){
      $output = $name_list[$employeeid]['email'];
   } elseif($employeeid == 'accountspayable' || $employeeid == 'qaprogram'){
      $output = $employeeid + '@email.com';
   } else {
      $output = '[not assigned]';
   }
   
   return $output;
}

```
**Explanation:**

In the first example, we are formatting the email based on the employeeid and we are looking for 2 specific ones, otherwise the email is already formatted or it's not assigned. By adding an OR statement to the first elseif and removing the second one, we are reducing the duplicated code and making the code much cleaner. While I would have done this to begin with, this goes with emergent design because it would also be something I would handle as I came across the code. To be completely honest, if I had more time I would investigate why we call those two out specifically. If there is a way to have the email set up correctly for these two employeeids, then there would be no need for this formatting. It would either be if it exists, use the email.. or it's not assigned.


I didn't have enough time to find examples for #2 and #3, so my code examples end here.

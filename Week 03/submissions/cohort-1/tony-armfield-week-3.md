# **Week 3: Functions - Refactoring Example**

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Refactoring Explanation](#refactoring-explanation)**

## **Before Refactoring**

```cs
function clean_input($type, $index, $format, $default="") { //Further clean SQL variables before they are put into the database

   $error = FALSE;
   $code = '';

   if ($format == 'int' && $default == '') {
      $default = NULL;
   }
   $attempted_value = '';
   if ($type == 'POST' && isset($_POST[$index])) {
      $attempted_value = $_POST[$index];
      //Check if the variable is empty (which should never happen for ints)
      if ($_POST[$index] == '' && $format == 'int') {
         $code = 1;
         $error = TRUE;
      }
      //Check if it was supposed to be an integer, but it really isn't
      if ($format == 'int' && $_POST[$index] != $default && $_POST[$index] != strval(intval($_POST[$index]))) {
         $error = TRUE;
         $code = 2;
      }
      //Check if it's supposed to be text but it has invalid characters
      if ($format == 'text' && $_POST[$index] != preg_replace("/[^A-Za-z0-9 % _ & : -]/", '', $_POST[$index])) {
         $error = TRUE;
         $code = 3;
      }
      $value = ($error) ? $default : $_POST[$index];
   } elseif ($type == 'GET' && isset($_GET[$index])) {
      $attempted_value = $_GET[$index];
      //Check if the variable is empty (which should never happen for ints)
      if ($_GET[$index] == '' && $format == 'int') {
         $error = TRUE;
         $code = 4;
      }
      //Check if it was supposed to be an integer, but it really isn't
      if ($format == 'int' && $_GET[$index] != $default && $_GET[$index] != strval(intval($_GET[$index]))) {
         $error = TRUE;
         $code = 5;
      }
      if ($format == 'text' && $_GET[$index] != preg_replace("/[^A-Za-z0-9 % _ & : -]/", '', $_GET[$index])) {
         $error = TRUE;
         $code = 6;
      }
      $value = ($error) ? $default : $_GET[$index];
   } else {
      $value = $default;
   }

   if ($error){
      error_log("Error: '{$type}' value of '{$attempted_value}' for index '{$index}' with format of '{$format}' is not acceptable for URL '{$_SERVER['REQUEST_URI']}'.  Redirect to default of '{$default}'. (code {$code})");
   }

   return $value;
}

```

## **After Refactoring**

```cs
function getInputValueBasedOnType($type, $index, $default) {
   switch ($type) {
       case 'POST':
           return $_POST[$index] ?? $default;
       case 'GET':
           return $_GET[$index] ?? $default;
       default:
           return $default;
   }
}

function isValidInteger($value) {
   return $value === strval(intval($value));
}

function isValidText($value) {
   return $value === preg_replace("/[^A-Za-z0-9 % _ & : -]/", '', $value);
}

function logError($type, $value, $index, $format, $default, $code) {
   error_log(
       "Error: '{$type}' value of '{$value}' for index '{$index}' with format of '{$format}' is not acceptable for URL '{$_SERVER['REQUEST_URI']}'.  Redirect to default of '{$default}'. (code {$code})"
   );
}

function cleanInput($type, $index, $format, $default="") {
    
    if ($format == 'int' && $default == ''){
        $default = null;
    }

   $value = getInputValueBasedOnType($type, $index, $default);
   $error = false;
   $code = 0;

   if ($format == 'int' && empty($value)) {
       $error = true;
       $code = ($type == 'POST') ? 1 : 4;
   } elseif ($format == 'int' && !isValidInteger($value)) {
       $error = true;
       $code = ($type == 'POST') ? 2 : 5;
   } elseif ($format == 'text' && !isValidText($value)) {
       $error = true;
       $code = ($type == 'POST') ? 3 : 6;
   }

   if ($error) {
       logError($type, $value, $index, $format, $default, $code);
       return $default;
   }
    
   return $value;
}

```

## **Refactoring Explanation**

In this refactoring, I did multiple things. To start off with, I split it into multiple functions because it wasn't abiding by the single responsibility principle:

1. I took out the check for the **`$type`** since it was repeated in many steps in the IF statement. I put it into the **`getInputValue`** so we get whatever the input value is. There are only 2 possible options and then a default. Having to split a larger function across those possibilities makes the function much larger.
2. The second repetitive item I found was checking if a value is an int. It was checked many times and I thought it should be removed and made into it's own function. I created **`isValidInteger`** for this purpose.
3. In addition to that, I noticed it was checking if there are any invalid text characters multiple times. I split this out into it's own function as well. I created **`isValidText`** for this purpose.
4. As the book talked about error handling, and the fact the error handling was done in a very strange way, I decided it was better to take it out into it's own function as well. I created **`logError`** for this purpose, but I'm also wondering if there might be another place in the code that has this already. For now, I will utilize separating this function out.
5. I reorganized the main part of the function so there are ternary operators to make the code much cleaner and easier to read. This also eliminates the need for strange variables like **`$attempted_value`** that clutter and confuse things a little more.

After discussing the changes with my mentor, I made some additional changes:
1. I added an assignment for **`NULL`** for **`$default`** if the format is **`int`** so there isn't a database error.
2. I refactored the name of **`getInputValue`** to be more clear on what it is accomplishing by renaming it to **`getInputValueBasedOnType`**.
3. I removed the **`$default`** from the **`isValueInteger`** function because it could cause issues where **`$default`** is a non-numeric string, it could still be considered a valid integer.

We discussed at length whether or not this refactored code will execute with the same result. Because the code is changed so much, we would need to do testing on it to make sure my changes don't break something. What we found in exploring this is that it's possible my methods of extracting functions out of the main function caused too much complication and therefore confusion. He was impressed with the use of the ternary operators and how simplified that makes the code.
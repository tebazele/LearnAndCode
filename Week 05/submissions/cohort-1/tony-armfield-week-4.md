# **Week 4: Code Review - Example**


## **Table of Contents**

- **[Before Code Review](#before-code-review)**
- **[Feedback from Code Review](#feedback-from-code-review)**
- **[After Implementing Feedback](#after-implementing-feedback)**
- **[Code Review Impact](#code-review-impact)**

## **Before Code Review**

```cs
function getInputValue($type, $index, $default) {
   switch ($type) {
       case 'POST':
           return $_POST[$index] ?? $default;
       case 'GET':
           return $_GET[$index] ?? $default;
       default:
           return $default;
   }
}

function isValidInteger($value, $default) {
   return $value == strval(intval($value)) || $value == $default;
}

function isValidText($value) {
   return $value == preg_replace("/[^A-Za-z0-9 % _ & : -]/", '', $value);
}

function logError($type, $attemptedValue, $index, $format, $default, $code) {
   error_log(
       "Error: '{$type}' value of '{$attemptedValue}' for index '{$index}' with format of '{$format}' is not acceptable for URL '{$_SERVER['REQUEST_URI']}'.  Redirect to default of '{$default}'. (code {$code})"
   );
}

function cleanInput($type, $index, $format, $default="") {
   $value = getInputValue($type, $index, $default);
   $error = false;
   $code = 0;

   if ($format == 'int' && empty($value)) {
       $error = true;
       $code = ($type == 'POST') ? 1 : 4;
   } elseif ($format == 'int' && !isValidInteger($value, $default)) {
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

## **Feedback from Code Review**

1. Need to add a condition to check for int and an empty default string and then set default to null before calling getInputValue.

## **After Implementing Feedback**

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

## **Code Review Impact**

After discussing the changes with my mentor, I made some additional changes:
1. I added an assignment for **`NULL`** for **`$default`** if the format is **`int`** so there isn't a database error.
2. I refactored the name of **`getInputValue`** to be more clear on what it is accomplishing by renaming it to **`getInputValueBasedOnType`**.
3. I removed the **`$default`** from the **`isValueInteger`** function because it could cause issues where **`$default`** is a non-numeric string, it could still be considered a valid integer.

We discussed at length whether or not this refactored code will execute with the same result. Because the code is changed so much, we would need to do testing on it to make sure my changes don't break something. What we found in exploring this is that it's possible my methods of extracting functions out of the main function caused too much complication and therefore confusion. He was impressed with the use of the ternary operators and how simplified that makes the code.

# **Week 7: Error Handling - Example**

This README showcases examples of improving error handling in a project, focusing on creating robust, reliable software that aligns with the Quality Manifesto's emphasis on domain knowledge.

## **Table of Contents**

- **[Before Error Handling Improvements](#before-error-handling-improvements)**
- **[Changes Made](#changes-made)**
- **[After Error Handling Improvements](#after-error-handling-improvements)**
- **[Impact of Changes](#impact-of-changes)**

## **Before Error Handling Improvements**

```cs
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

## **Changes Made**

- The changes made to the project have led to the following improvements in error handling

## **After Error Handling Improvements**

```cs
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
      throw new InvalidArgumentException("Invalid input: {$type} value of '{$value}' for index '{$index}' with format of '{$format}' is not acceptable.");
   }

   return $value;
}

```

## **Impact of Changes**
The refactored cleanInput function now throws an InvalidArgumentException when the input is not valid. By keeping the error logged, the developer will be able to utilize debugging skills much easier, also. In turn this will allow the application to take in an invalid argument and catch the error and log it.

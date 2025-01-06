## **Week 2**

## **Code changes**

**Before**
```
    //Function to prevent SQL poisoning
    function GetSQLValueString($theValue, $theType, $theDefinedValue = "", $theNotDefinedValue = "")
    {
    $theValue = addslashes($theValue);

    switch ($theType) {
        case "text":
            $theValue = ($theValue != "") ? "'" . $theValue . "'" : "''";
            break;
        case "long":
        case "int":
            $theValue = ($theValue != "") ? intval($theValue) : "NULL";
            break;
        case "double":
            $theValue = ($theValue != "") ? "'" . floatval(str_replace(",","",$theValue)) . "'" : "NULL";
            break;
        case "date":
            $theValue = ($theValue != "") ? "'" . $theValue . "'" : "NULL";
            break;
        case "defined":
            $theValue = ($theValue != "") ? $theDefinedValue : $theNotDefinedValue;
            break;
    }
    return $theValue;
    }
```

**After**
```
    function sanitizeSqlInput($inputValue, $inputType, $definedValue = "", $undefinedValue = "")
    {
    $inputValue = addslashes($inputValue);

    switch ($inputType) {
        case "text":
            $inputValue = ($inputValue != "") ? "'" . $inputValue . "'" : "''";
            break;
        case "long":
        case "int":
            $inputValue = ($inputValue != "") ? intval($inputValue) : "NULL";
            break;
        case "double":
            $inputValue = ($inputValue != "") ? "'" . floatval(str_replace(",","",$inputValue)) . "'" : "NULL";
            break;
        case "date":
            $inputValue = ($inputValue != "") ? "'" . $inputValue . "'" : "NULL";
            break;
        case "defined":
            $inputValue = ($inputValue != "") ? $definedValue : $undefinedValue;
            break;
    }
    return $inputValue;
    }
```

## **Explanation**
Here's what I changed and why:

1. The function name itself. I changed the function name because the comment states this is to prevent SQL poisoning and to do that, the developer should be "sanitizing" the values. Changing the name to **`sanitizeSqlInput`** helps clarify what the purpose of the function is.
2. Removed the comment. The new name should give the information on what the function does.
3. Added "input" since these are input variables.
4. Changing **`theNotDefinedValue`** to **`undefinedValue`** makes the variable name shorter and explains the same purpose. "Not defined" is the same thing as "undefined."
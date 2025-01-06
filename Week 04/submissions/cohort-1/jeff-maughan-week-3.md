# **Week 3: Functions - Jeff Maughan**

This README showcases an example of refactoring code with a focus on improving function names and structure. The purpose of this example is to demonstrate the positive impact of well-named and well-structured functions on code readability and maintainability.

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Refactoring Explanation](#refactoring-explanation)**

## **Before Refactoring**

```js
function resizeIframe(webresourceName, height) {
    parent.document.getElementById(webresourceName).style.height = (height + 155) + "px";
}

function showHideLoadingSpinner() {
    if (document.getElementById("spinner").style.display == "none") {
        document.getElementById("spinner").style.display = "block";
        return
    } else if (document.getElementById("spinner").style.display == "block") {
        document.getElementById("spinner").style.display = "none";
        return
    }
    return
}

```

## **After Refactoring**

```js
const iframeId = "#WebResource_Searchhtml";

function resizeIframe(newHeight) {
    $(parent.document).find(iframeId).height((newHeight + 155) + "px");
}

function showLoadingSpinner() {
    $("#spinner").css("display", "block");
}

function hideLoadingSpinner() {
    $("#spinner").css("display", "none");
}

function resetSearchResultsSection() {
    clearSearchResults();
    hideSearchResultsHeader();
}

function clearSearchResults() {
    $("#resultTable").empty();
}

function hideSearchResultsHeader() {
    $("#searchResultHeader").css("display", "none");
    $("#initiateDataChangeSearch").css("display", "none");
    $("#dataChangeCreate").css("display", "none");
    $("#activityribbonhr").css("display", "none");
}

```

## **Refactoring Explanation**

In this refactoring example, we made the following changes to improve the function names and structure:

1. Split the function **`showHideLoadingSpinner()`** to two separate functions, **`showLoadingSpinner()`** and **`hideLoadingSpinner()`**. This change makes it more clear what the intention is when calling the function, whereas in the past it would toggle the current state to the opposite state, sometimes resulting in unexpected behavior if it was called one time too often in the code.
2. Removed the **`webresourceName`** parameter from the **`resizeIframe()`** function and added it as a global constant as it is always the same ID that is being updated by this function, so it was unnecessary to pass it in every time as a parameter. This makes it more readable/maintainable as the number of parameters was reduced to one.
3. Added three new functions for resetting the search results section of the UI.  One for clearing the existing results, one for hiding the header elements, and one for performing the actual reset, which calls the other two.

These changes make the code more readable and maintainable by providing clearer context and reducing ambiguity in the function's purpose and structure.

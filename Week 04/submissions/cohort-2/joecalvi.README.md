# **Week 4: Functions - Joe Calvi**

This README showcases an example of refactoring code with a focus on improving function names and structure. The purpose of this example is to demonstrate the positive impact of well-named and well-structured functions on code readability and maintainability.

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Refactoring Explanation](#refactoring-explanation)**

## **Before Refactoring**

```cs
// Sample code with poor function names and structure

function toggleEmarkHTML() {
				var WeightStdValue = document.getElementById("ptedit_WeightStd").value;
				var EmarkInputContainer = document.getElementById("ptedit_EmarkPrintedOnPoly");
				var EmarkLeftLabel = document.getElementById("leftlabel_ptedit_EmarkPrintedOnPoly");
				var EmarkRightLabel = document.getElementById("rightlabel_ptedit_EmarkPrintedOnPoly");

				if (WeightStdValue == 2 || WeightStdValue == 3) {
					EmarkInputContainer.style.display = "none";
					EmarkLeftLabel.style.display = "none";
					EmarkRightLabel.style.display = "none";
					EmarkInputContainer.value = 3;
				} else {
					EmarkInputContainer.style.display = "";
					EmarkLeftLabel.style.display = "";
					EmarkRightLabel.style.display = "";
				}
			}

```

## **After Refactoring**

```cs
// Refactored code with improved function names and structure

function toggleEmarkHTML() {
				var WeightStdValue = document.getElementById("ptedit_WeightStd").value;
				var EmarkInputContainer = document.getElementById("ptedit_EmarkPrintedOnPoly");
				var EmarkLeftLabel = document.getElementById("leftlabel_ptedit_EmarkPrintedOnPoly");
				var EmarkRightLabel = document.getElementById("rightlabel_ptedit_EmarkPrintedOnPoly");

				if (WeightStdValue != 1) {
					EmarkInputContainer.style.display = "none";
					EmarkLeftLabel.style.display = "none";
					EmarkRightLabel.style.display = "none";
					EmarkInputContainer.value = 3;
				} else {
					EmarkInputContainer.style.display = "";
					EmarkLeftLabel.style.display = "";
					EmarkRightLabel.style.display = "";
				}
			}

```

## **Refactoring Explanation**

I know it's small, but this is the most recent refactoring example I could think of in my actual project, and I made the following change to improve the structure:

1. I changed the condition in the if from (WeightStdValue == 2 || WeightStdValue == 3) to (WeightStdValue != 1).

WeightStdValue can only be equal to 1 ("AQS"), 2 ("UTML"), or 3 ("NO UNDER"), and if the value is equal to anything other than 1 ("AQS"), then we need to hide the dropdown for the EmarkPrintedOnPoly input. When I originally wrote the function, I used "if (WeightStdValue == 2 || WeightStdValue == 3)", but upon going back and rereading the function, I realized that using "if (WeightStdValue != 1)" provides the same exact functionality and also reads easier.

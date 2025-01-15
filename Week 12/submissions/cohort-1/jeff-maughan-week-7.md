# **Week 7: Error Handling - Jeff Maughan**

This README showcases examples of improving error handling in a project, focusing on creating robust, reliable software that aligns with the Quality Manifesto's emphasis on domain knowledge.

## **Table of Contents**

- **[Before Error Handling Improvements](#before-error-handling-improvements)**
- **[Changes Made](#changes-made)**
- **[After Error Handling Improvements](#after-error-handling-improvements)**
- **[Impact of Changes](#impact-of-changes)**

## **Before Error Handling Improvements**

A cloud flow step that calls a custom API fails with an exception that the recipient doesn't have a valid address. Our cloud flow did not elegantly catch/handle this exception, and prevented the flow from reporting a successful run.
![Before error handling improvements](jeff-maughan-assets/before.png)

```json
{
  "error": {
    "code": "0x80040265",
    "message": "Unhandled Plugin Exception Recipient Party 08fc1c61-eccc-ed11-b596-001dd806a09f does not have a valid address."
  }
}
```

## **Changes Made**

- Added a step to catch expected failures within the loop, preventing that step from causing the parent process to be reported as a failure.
- Add a step for refreshing and checking the updated status of the letter to see if subsequent steps should be attempted.
- Implemented a scope block for catching other errors, which sends a notification to an admin user in the event of an unexpected step failure.

## **After Error Handling Improvements**

![After error handling improvements](jeff-maughan-assets/after.png)

## **Impact of Changes**

The changes made to the project have led to the following improvements in error handling:

- The Correspondence Batch Processing cloud flow no longer is reported as a failed run when expected exceptions are encountered. 
- An admin user is notified appropriately if other uncaught exceptions are encountered in the processing of batched correspondence.

These changes have made it easier to identify when true issues that need to be examined pop up in the processing of correspondence for the Industrial Commission.

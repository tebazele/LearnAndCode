let globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime = [];

// Function to add a user object to the array
function takeAUserObjectAndCreateANewUserBasedOnThisObjectUsingNameAndEmailAndRegisterItInTheGlobalTable(
    theNameFieldArgumentOfTheNewUserWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable,
    theAgeFieldArgumentWhichWillBeAddedToTheNewUserObject,
    theEmailAddressArgumentWhichWillBeAddedToTheNewUserObject) {
    let theNewObjectWhichCombinesTheArgumentsOfThisFunctionIntoASingleItemAndWillHenceBePushedToTheGlobalTable = {
        theNameFieldOfTheObjectWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable: theNameFieldArgumentOfTheNewUserWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable,
        theAgeFieldOfTheUserCorrespondingToTheCurrentObject: theAgeFieldArgumentWhichWillBeAddedToTheNewUserObject,
        theEmailAddressFieldOfTheUserCorrespondingToTheCurrentObject: theEmailAddressArgumentWhichWillBeAddedToTheNewUserObject
      };
    globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime.push(theNewObjectWhichCombinesTheArgumentsOfThisFunctionIntoASingleItemAndWillHenceBePushedToTheGlobalTable);
}

// Function to find a user object by name
function takeAUserNameNameAndFindTheCorrespondingUserObjectInTheGlobalDatabaseOrReturnNullIfNotFound(theNameOfTheUserWhichWillBeFoundIfItExistsAndReturnedByThisFunction) {
    for (let iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction = 0;
      iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction < globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime.length;
      iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction++) {
        if (globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[
          iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction
              ].theNameFieldOfTheObjectWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable === theNameOfTheUserWhichWillBeFoundIfItExistsAndReturnedByThisFunction) {
            return globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction];
        }
    }
    return null;
}

// Function to update a user object's age and email by name
function takeAUserNameAndUpdateTheAgeAndEmailOfThatCorrespondingUserObjectInTheGlobalTableAssumingItExists(
    theUserNameFieldWhoseCorrespondingItemInTheGlobalTableWillBeDestructivelyMutatedByThisFunctionParticularlyInTheNameAndAgeFields, 
    theNewAgeToUpdateForAGivenUser,
    theNewEmailAddressToUpdateForAGivenUser) {
    for (let iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction = 0;
      iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction < globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime.length;
      iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction++) {
        if (globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[
          iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction
              ].theNameFieldOfTheObjectWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable
              === theUserNameFieldWhoseCorrespondingItemInTheGlobalTableWillBeDestructivelyMutatedByThisFunctionParticularlyInTheNameAndAgeFields) {
            globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[
              iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction
            ].theAgeFieldOfTheUserCorrespondingToTheCurrentObject = theNewAgeToUpdateForAGivenUser;
            globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[
              iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction
            ].theEmailAddressFieldOfTheUserCorrespondingToTheCurrentObject = theNewEmailAddressToUpdateForAGivenUser;
        }
    }
}

// Function to delete a user object by name
function deleteAUserObjectByUserNameWhereItWillBeLookedUpInTheGlobalTableAndRemovedIfItExists(theUserNameFieldWhoseCorrespondingItemInTheGlobalTableWillBeRemovedByThisFunctionIfItExists) {
    for (let iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction = 0;
      iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction < globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime.length;
      iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction++) {
        if (globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction]
              .theNameFieldOfTheObjectWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable === theUserNameFieldWhoseCorrespondingItemInTheGlobalTableWillBeRemovedByThisFunctionIfItExists) {
            globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime.splice(
              iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeComparedWithTheNameFieldOfThisFunction, 1);
            return;
        }
    }
}

// Add some data
takeAUserObjectAndCreateANewUserBasedOnThisObjectUsingNameAndEmailAndRegisterItInTheGlobalTable('John', 30, 'john@doe.com');
takeAUserObjectAndCreateANewUserBasedOnThisObjectUsingNameAndEmailAndRegisterItInTheGlobalTable('Jane', 25, 'jane@doe.com');
takeAUserObjectAndCreateANewUserBasedOnThisObjectUsingNameAndEmailAndRegisterItInTheGlobalTable('Bob', 35, 'bob@doe.com');

// Print data
for (let iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeLoggedToTheConsole = 0;
  iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeLoggedToTheConsole < globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime.length;
  iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeLoggedToTheConsole++) {
    console.log('Name: ' + globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeLoggedToTheConsole].theNameFieldOfTheObjectWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable
                + ', Age: ' + globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeLoggedToTheConsole].theAgeFieldOfTheUserCorrespondingToTheCurrentObject
                + ', Email: ' + globalTableWhichStoresUserObjectsWithANameAgeAndEmailAddressForThePurposeOfReadingAtALaterPointInTime[iteratorOverTheGlobalValueOfStoredUsersEachOfWhichWillBeLoggedToTheConsole].theEmailAddressFieldOfTheUserCorrespondingToTheCurrentObject);
}

// Find a user
let theFoundUserNamedJaneWhoWillHenceBePrintedToTheConsole = takeAUserNameNameAndFindTheCorrespondingUserObjectInTheGlobalDatabaseOrReturnNullIfNotFound('Jane');
if (theFoundUserNamedJaneWhoWillHenceBePrintedToTheConsole != null) {
    console.log('Found user: ' + theFoundUserNamedJaneWhoWillHenceBePrintedToTheConsole.theNameFieldOfTheObjectWhichWillAlsoBeUsedAsAnIndexForTheGlobalTable
                + ', Age: ' + theFoundUserNamedJaneWhoWillHenceBePrintedToTheConsole.theAgeFieldOfTheUserCorrespondingToTheCurrentObject
                + ', Email: ' + theFoundUserNamedJaneWhoWillHenceBePrintedToTheConsole.theEmailAddressFieldOfTheUserCorrespondingToTheCurrentObject);
}

// Update a user
takeAUserNameAndUpdateTheAgeAndEmailOfThatCorrespondingUserObjectInTheGlobalTableAssumingItExists('John', 31, 'john@doe.com');

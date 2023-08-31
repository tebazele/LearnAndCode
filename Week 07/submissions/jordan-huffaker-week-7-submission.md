# **Week 7: Error Handling**

## **Table of Contents**

- **[Before Error Handling Improvements](#before-error-handling-improvements)**
- **[Changes Made](#changes-made)**
- **[After Error Handling Improvements](#after-error-handling-improvements)**
- **[Impact of Changes](#impact-of-changes)**

## **Before Error Handling Improvements**

```cs
private async Task<bool> UpdateAnimalForNewTreatment(CreateCattleTreatmentModel newCattleTreatment)
{
    Animal animal = await _animalRepository.GetById(newCattleTreatment.AnimalId, nameof(Animal.CattleTreatments));

    List<CattleTreatment> futureTreatments = animal.CattleTreatments.Where(ct => ct.Date > newCattleTreatment.Date).ToList();
    .
    .
    .
}

```

## **Changes Made**

- Create new method to validate that the animal is not null.
- Throws exception when animal is null.
- Adds logging for better troubleshooting and monitoring.

## **After Error Handling Improvements**

```cs
private async Task<bool> UpdateAnimalForNewTreatment(CreateCattleTreatmentModel newCattleTreatment)
{
    Animal animal = await _animalRepository.GetById(newCattleTreatment.AnimalId, nameof(Animal.CattleTreatments));

    ValidationAnimalIsNotNull(animal);

    List<CattleTreatment> futureTreatments = animal.CattleTreatments.Where(ct => ct.Date > newCattleTreatment.Date).ToList();
    .
    .
    .
}

private void ValidationAnimalIsNotNull(Animal animal)
{
    if (animal == null)
    {
        Dictionary<string, string> paramDict = new()
        {
            { nameof(newCattleTreatment.AnimalId), newCattleTreatment.AnimalId.ToString() },
        };

        throw new ApiException(ErrorResponse.ErrorEnum.NotFound,
            LogExtensions.GetLogMessage(nameof(UpdateAnimalForNewTreatment),
            paramDict,
            nameof(newCattleTreatment.AnimalId).GetGuidNotFoundLog()),
            null,
            _logger);
    }
}

```

## **Impact of Changes**

- By handling the null case, we can avoid a null reference exception and instead throw a more meaningful exception.
- We also log the error for better troubleshooting and monitoring.
- By throwing a meaningful exception and logging, we can more easily identify the root cause of the error to fix it.
- By putting the exception handling into its own validation function, we are minimizing the amount of code in the `UpdateAnimalForNewTreatment` function and keep its responsibilities simple.

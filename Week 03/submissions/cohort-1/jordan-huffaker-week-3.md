# **Week 3: Functions - Refactoring Example**

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Refactoring Explanation](#refactoring-explanation)**

## **Before Refactoring**

```cs
// Sample code with poor abstraction
 public async Task UpdateHealthChargesByMedicalItemVersionId(MedicalItemVersion newMedicalItemVersion, DateTime? tillDate)
{
    List<BaseCharge> chargesToUpdate = new();
    MedicalItemModel newMedicalItemModel = _mapper.Map<MedicalItemModel>(newMedicalItemVersion.MedicalItem);

    string processingIncludeString = $"{nameof(ProcessingWorksetCharge.ProcessingWorkset)}, {nameof(ProcessingWorksetCharge.ProcessingWorkset)}.{nameof(ProcessingWorksetCharge.ProcessingWorkset.ProcessingMedicalItems)}";

    List<ProcessingWorksetCharge> processingWorksetCharges = await _billingRepository.GetList<ProcessingWorksetCharge>(processingIncludeString, predicate: charge => charge.ProcessingWorkset.ProcessedDate >= newMedicalItemVersion.InEffect && (!tillDate.HasValue || charge.ProcessingWorkset.ProcessedDate < tillDate) && (charge.ProcessingWorkset.Status == LotProcessing.Processed || charge.ProcessingWorkset.Status == LotProcessing.Reprocessed) && charge.MedicalItemVersion.MedicalItemId == newMedicalItemVersion.MedicalItemId);

    string cattleTreatmentIncludeString = $"{nameof(CattleTreatmentCharge.CattleTreatment)}, {nameof(CattleTreatmentCharge.CattleTreatment)}.{nameof(CattleTreatmentCharge.CattleTreatment.MedicalItems)}";

    foreach(ProcessingWorksetCharge charge in processingWorksetCharges)
    {
        ProcessingMedicalItem processingMedicalItem = charge.ProcessingWorkset.ProcessingMedicalItems.ToList().Find(pmi => pmi.MedicalItemId == newMedicalItemVersion.MedicalItemId && charge.MedicalLotName == pmi.MedicalLotId);

        charge.ChargeInCents = (int)Math.Ceiling(CalculateMedicalItemPrice(newMedicalItemModel, charge.ProcessingWorkset.AverageWeight ?? 0, processingMedicalItem.ActualDose) * 100 * (charge.HeadCount ?? 0));

        charge.MedicalItemVersionId = newMedicalItemVersion.MedicalItemVersionId;

        chargesToUpdate.Add(charge);
    }

    List<CattleTreatmentCharge> cattleTreatmentCharges = await _billingRepository.GetList<CattleTreatmentCharge>(cattleTreatmentIncludeString, predicate: charge => charge.CattleTreatment.Date >= newMedicalItemVersion.InEffect && (!tillDate.HasValue || charge.CattleTreatment.Date < tillDate) && charge.MedicalItemVersion.MedicalItemId == newMedicalItemVersion.MedicalItemId);

    foreach (CattleTreatmentCharge charge in cattleTreatmentCharges)
    {
        charge.ChargeInCents = (int)Math.Ceiling(CalculateMedicalItemPrice(newMedicalItemModel, charge.CattleTreatment.CurrentWeight ?? charge.CattleTreatment.LotAverageCurrentWeight, charge.ActualDose) * 100);

        charge.MedicalItemVersionId = newMedicalItemVersionId;

        chargesToUpdate.Add(charge);
    }

    await _billingRepository.UpdateRange(chargesToUpdate);
}

```

## **After Refactoring**

```cs
// Refactored code with improved abstraction and clear function names
public async Task UpdateHealthChargesByMedicalItemVersionId(MedicalItemVersion newMedicalItemVersion, DateTime? tillDate)
{
    List<BaseCharge> chargesToUpdate = new();

    List<ProcessingWorksetCharge> updatedProcessingWorksetCharges = await GetUpdatedProcessingWorksetCharges(newMedicalItemVersion, tillDate);

    chargesToUpdate.AddRange(updatedProcessingWorksetCharges);

    List<CattleTreatmentCharge> updatedCattleTreatmentCharges = await GetUpdatedCattleTreatmentCharges(newMedicalItemVersion, tillDate);

    chargesToUpdate.AddRange(updatedCattleTreatmentCharges);

    await _billingRepository.UpdateRange(chargesToUpdate);
}

private async Task<List<ProcessingWorksetCharge>> GetUpdatedProcessingWorksetCharges(MedicalItemVersion newMedicalItemVersion, DateTime? tillDate)
{
    string include = $"{nameof(ProcessingWorksetCharge.ProcessingWorkset)}, {nameof(ProcessingWorksetCharge.ProcessingWorkset)}.{nameof(ProcessingWorksetCharge.ProcessingWorkset.ProcessingMedicalItems)}";

    Expression<Func<ProcessingWorksetCharge, bool>> predicate = charge => charge.ProcessingWorkset.ProcessedDate >= newMedicalItemVersion.InEffect && (!tillDate.HasValue || charge.ProcessingWorkset.ProcessedDate < tillDate) && (charge.ProcessingWorkset.Status == LotProcessing.Processed || charge.ProcessingWorkset.Status == LotProcessing.Reprocessed) && charge.MedicalItemVersion.MedicalItemId == newMedicalItemVersion.MedicalItemId;

    List<ProcessingWorksetCharge> processingWorksetCharges = await _billingRepository.GetList(include, predicate: predicate);

    List<int> lotIds = processingWorksetCharges.Where(charge => charge.LotId.HasValue).Select(charge => charge.LotId.Value).ToList();

    List<ProcessingWorksetCharge> updatedProcessingWorksetCharges = CalculateUpdatedProcessingWorksetCharges(processingWorksetCharges, newMedicalItemVersion.MedicalItemVersionId);

    return processingWorksetCharges;
}

private async Task<List<CattleTreatmentCharge>> GetUpdatedCattleTreatmentCharges(MedicalItemVersion newMedicalItemVersion, MedicalItemModel medicalItem, DateTime? tillDate)
{
    string include = $"{nameof(CattleTreatmentCharge.CattleTreatment)}, {nameof(CattleTreatmentCharge.CattleTreatment)}.{nameof(CattleTreatmentCharge.CattleTreatment.MedicalItems)}";

    Expression<Func<CattleTreatmentCharge, bool>> predicate = charge => charge.CattleTreatment.Date >= newMedicalItemVersion.InEffect && (!tillDate.HasValue || charge.CattleTreatment.Date < tillDate) && charge.MedicalItemVersion.MedicalItemId == newMedicalItemVersion.MedicalItemId;

    List <CattleTreatmentCharge> cattleTreatmentCharges = await _billingRepository.GetList(include, predicate: predicate);

    List<CattleTreatmentCharge> updatedCattleTreatmentCharges = CalculateUpdatedCattleTreatmentCharges(cattleTreatmentCharges, newMedicalItemVersion.MedicalItemVersionId);

    return updatedCattleTreatmentCharges;
}

```

## **Refactoring Explanation**

In this refactored example, I decided to work in the function **`UpdateHealthChargesByMedicalItemVersionId()`**, which consisted of retrieving processing workset charges and cattle treatment charges and updating each set in a separate foreach loop. There was a lot more going on in this function than just making updates to health charges.

1. I separated the processing workset charges logic and the cattle treatment charges logic into two different functions- **`GetUpdatedProcessingWorksetCharges()`** and **`GetUpdatedCattleTreatmentCharges()`**. Each of these functions is responsible for returning their respective updated charges.

2. Within **`GetUpdatedProcessingWorksetCharges()`** and **`GetUpdatedCattleTreatmentCharges()`**, we fetch the respective charges and then pass them into two new functions responsible for calculating and updating the charges (I ommitted showing these calculation functions for length sake).

Uncle Bob teaches that the logic inside of a function should be just one level of abstraction below that of the function name as it improves readability and maintainability. By refactoring the logic in this function into two separate functions, we've improved this function's readability and maintainability. For example, if the code is not updating the correct charges, then the user knows where to go to fix which charges are being fetched from the database. Additionally, since the logic for calculating the updated charges are in their respective functions, the user knows where he needs to go when the updated charges are incorrect.

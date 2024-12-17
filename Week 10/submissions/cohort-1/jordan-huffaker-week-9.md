# **Week 9: SOLID Principles**

## **Table of Contents**

- **[Single Responsibility Principle](#single-responsibility-principle)**
- **[Open Closed Principle](#open-closed-principle)**

## **Single Responsibility Principle**

**Before:**

```cs
public class MedicalInventoryActionService : CrudBaseService<MedicalInventoryAction>, IMedicalInventoryActionService {
    // Includes a bunch of classes for basic crud operations

    public async Task<List<MedicalLot>> GetMedicalItemLots(List<int> medicalItemIds) {
        // Calculates medical lots based on medical inventory actions adn returns a list
    }

}
```

**After:**

```cs
public class MedicalInventoryActionService : CrudBaseService<MedicalInventoryAction>, IMedicalInventoryActionService {
    // Includes a bunch of classes for basic crud operations
}

public class MedicalLotService : IMedicalLotService {

    public async Task<List<MedicalLot>> GetMedicalItemLots(List<int> medicalItemIds) {
        // Calculates medical lots based on medical inventory actions adn returns a list
    }
}
```

## **Open Closed Principle**

**Before:**

```cs
private async Task<List<TModel>> GetHealthChargesForLotsWithoutInvoices<TModel>(string include, Expression<Func<TModel, bool>> predicate)
    where TModel : HealthCharge
{
    .
    .
    .

    Dictionary<int, DateTime> latestInvoiceGeneratedDates = await _invoicesRepository.GetAllLatestGeneratedDates(lotIds);

    List<TModel> chargesToUpdate = charges.Where(charge =>
    {
        var invoiceAlreadyGeneratedForLot = false;

        if (charge is ProcessingWorksetCharge processingWorksetCharge)
        {
            invoiceAlreadyGeneratedForLot = latestInvoiceGeneratedDates.ContainsKey(processingWorksetCharge.ProcessingWorkset.LotId) ? processingWorksetCharge.ProcessingWorkset.ProcessedDate > latestInvoiceGeneratedDates[processingWorksetCharge.ProcessingWorkset.LotId] : true;
        }
        else if (charge is CattleTreatmentCharge cattleTreatmentCharge)
        {
            invoiceAlreadyGeneratedForLot = latestInvoiceGeneratedDates.ContainsKey(cattleTreatmentCharge.CattleTreatment.LotId) ? cattleTreatmentCharge.CattleTreatment.Date > latestInvoiceGeneratedDates[cattleTreatmentCharge.CattleTreatment.LotId] : true;
        }

        return invoiceAlreadyGeneratedForLot;

    }).ToList();

    return chargesToUpdate;
}
```

**After:**

```cs
public interface ICharge {
    bool CheckForGeneratedInvoice();
}

public class ProcessingWorksetCharge : ICharge {
    public ProcessingWorkset ProcessingWorkset { get; set; }

    public bool CheckForGeneratedInvoice(Dictionary<int, DateTime> latestInvoiceGeneratedDates) {
        // Check if invoice has been generated for this charge
    }
}

public class CattleTreatmentCharge : ICharge {
    public CattleTreatment CattleTreatment { get; set; }

    public bool CheckForGeneratedInvoice(Dictionary<int, DateTime> latestInvoiceGeneratedDates) {
        // Check if invoice has been generated for this charge
    }
}

private async Task<List<TModel>> GetHealthChargesForLotsWithoutInvoices<TModel>(string include, Expression<Func<TModel, bool>> predicate)
    where TModel : HealthCharge
{
    .
    .
    .

    Dictionary<int, DateTime> latestInvoiceGeneratedDates = await _invoicesRepository.GetAllLatestGeneratedDates(lotIds);

    List<TModel> chargesToUpdate = charges.Where(charge =>
    {
        var invoiceAlreadyGeneratedForLot = charge.CheckForGeneratedInvoice(latestInvoiceGeneratedDates);

        return invoiceAlreadyGeneratedForLot;

    }).ToList();

    return chargesToUpdate;
}
```

## **SOLID Principles: Explanation of Examples**

### **Single Responsibility Principle (SRP)**

- **Before**: In this example, **`MedicalInventoryActionService`** handles crud functionality for medical inventory actions and also calculates medical lots, thus having more than one reponsibility.

- **After**: The **`GetMedicalLots`** function has been moved to a new class called **`MedicalLotService`** to handle the calculation of medical lots. This design adheres to the SRP, as the **`MedicalInventoryActionService`** class now has only one responsibility.

### **Open/Closed Principle (OCP)**

- **Before**: The **`GetHealthChargesForLotsWithoutInvoices`** function returns health charges associated with lots that do not have invoices. The function checks if an invoice has been generated for each charge, but the logic for checking varies depending on the type of charge. This violates the OCP because the function is not closed for modification, as it must be modified to add new charge types.

- **After**: The **`ICharge`** interface is created and includes a **`CheckForGeneratedInvoice`** function. The **`ProcessingWorksetCharge`** and **`CattleTreatmentCharge`** classes implement this interface and override the **`CheckForGeneratedInvoice`** function to provide the logic for checking if an invoice has been generated for each charge types lot. The **`GetHealthChargesForLotsWithoutInvoices`** function is modified to call the **`CheckForGeneratedInvoice`** function for each charge type, thus adhering to the OCP.

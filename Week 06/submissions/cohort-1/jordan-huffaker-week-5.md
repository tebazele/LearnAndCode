# **Week 05: Classes & Systems**

## **Table of Contents**

- **[Example 1: Improving Class Organization](#example-1-improving-class-organization)**

## **Example 1: Improving Class Organization**

Before:

```cs
public class BillingService: IBillingService
{
    public async Task AddCattleTreatmentCharges(CreateCattleTreatmentModel cattleTreatmentModel, int cattleTreatmentId, List<MedicalItemModel> medicalItemsByActiveVersion)
    {
        //Adding cattle treatment charges logic
    }

    public async Task UpdateCattleTreatmentCharges(UpdateCattleTreatmentModel updateCattleTreatment, CattleTreatment currentCattleTreatment) {
        //Updating cattle treatment charges logic
    }

    public async Task AddProcessingWorksetCharge(int processingWorksetId, ProcessingWorksetModel processingWorksetModel, decimal lotAverageWeight)
    {
        //Adding processing workset charges logic
    }

    public async Task UpdateProcessingWorksetCharge(int processingWorksetId, ProcessingWorksetModel processingWorksetModel, decimal averageWeight)
    {
        //Updating processing workset charges logic
    }
    .
    .
    .
}

```

After refactoring:

```cs
public class BillingCattleTreatmentService : BillingCattleTreatmentService
{
    public async Task AddCattleTreatmentCharges(CreateCattleTreatmentModel cattleTreatmentModel, int cattleTreatmentId, List<MedicalItemModel> medicalItemsByActiveVersion)
    {
        //Adding cattle treatment charges logic
    }

    public async Task UpdateCattleTreatmentCharges(UpdateCattleTreatmentModel updateCattleTreatment, CattleTreatment currentCattleTreatment) {
        //Updating cattle treatment charges logic
    }
}

public class BillingProcessingWorksetService : IBillingProcessingWorksetService
{
    public async Task AddProcessingWorksetCharge(int processingWorksetId, ProcessingWorksetModel processingWorksetModel, decimal averageWeight)
    {
        //Adding processing workset charges logic
    }

    public async Task UpdateProcessingWorksetCharge(int processingWorksetId, ProcessingWorksetModel processingWorksetModel, decimal averageWeight)
    {
        //Updating processing workset charges logic
    }
}
```

**Explanation:**

In this example, the **`BillingService`** class has multiple resonsibillities across the application in regards to charges and billing functionality. Two of these responsibilities have to do with cattle treatment charges and processing workset charges. To adhere to the Single Responsibility Principle, two additional classes were created: the **`BillingCattleTreatmentService`** and the **`BillingProcessingWorksetService`**. These classes are now responsible for their respective charges and billing functionality.

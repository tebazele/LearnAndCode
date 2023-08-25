# **Week 6: Organizing Objects and Data Structures**

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[Changes Made](#changes-made)**
- **[Impact of Changes](#impact-of-changes)**

## **Before Refactoring**

```cs
namespace Shared.Proxies
{
    using System;
    using CCLLC.CDS.Sdk;
    using IRIS.EDPFramework.Plugins.Interfaces;
    using Microsoft.Xrm.Sdk;

    /// <summary>
    /// Extends the IrisEmployerAccountNumber proxy with interface implementations.
    /// </summary>
    public partial class IrisEmployerAccountNumber : IEmployerSearchParams, IChildRecordLinking
    {
        public Guid? EmployerId => IrisCompanyId?.Id;

        public Guid? CoverageId => null;

        public string EmployerName => null;

        public string UINumber => null;

        public string FEIN => null;

        public string PhoneNumber => null;

        public string StreetAddress => null;

        public string City => null;

        public string State => null;

        public string ZipCode => null;

        public string DOLBusinessId => IrisBusinessID;

        public OptionSetValue LegalStatus => null;

        public void AppendToTarget(IOrganizationService orgService, Entity targetRecord)
        {
            switch (targetRecord.LogicalName)
            {
                case Account.EntityLogicalName:
                    IrisCompanyId = targetRecord.ToEntityReference();
                    break;

                default:
                    throw new NotImplementedException($"Employer Account Number Record cannot be linked to target record of type {targetRecord.LogicalName}");
            }

            Update(orgService);
        }

        public void ConvertLegalStatusCode(ICDSExecutionContext excecutionContext)
        {
        }
    }
}

```

## **Changes Made**

- I would remove **`ConvertLegalStatusCode`** because it was clearly left over and is an empty method.
- I would pull out **`AppendToTarget`** into a separate object rather than having it combined with what appears to be a data structure ultimately.

## **Impact of Changes**

The changes made to the project have led to the following improvements:

- The **`IrisEmployerAccountNumber`** and whatever object I would have created for **`AppendToTarget`** classes would be focused on their data representation, adhering to the Single Responsibility Principle.
- Removing of **`ConvertLegalStatusCode`** would clean up the code.
- Separating **`AppendToTarget`** from **`IrisEmployerAccountNumber`** would clean things up and remove the hybrid data structure and object occurring and make them both more modular.

These changes have made the code more readable, maintainable, and adherent to best practices, showcasing the importance of organizing objects and data structures in ensuring high-quality software.

Following these improvements, future development tasks, such as adding new features or modifying existing ones, will be more straightforward. Additionally, these changes make the project more adaptable to potential updates in storage mechanisms, email providers, or other dependencies, as they can be easily replaced without impacting the core functionality of the application.

By organizing objects and data structures effectively, we have ensured that our code is modular, maintainable, and efficient, aligning with the Quality Manifesto's emphasis on technical excellence. In summary, the changes made to the project showcase the positive impact of organizing objects and data structures in software development.

# **Week 7: Error Handling**

## **Table of Contents**

- **[Before Error Handling Improvements](#before-error-handling-improvements)**
- **[Changes Made](#changes-made)**

## **Before Error Handling Improvements**

```cs
public static IList<IrisSuretyApprovalPeriod> GetOtherSuretyApprovalPeriodsWithStartDates(ICDSExecutionContext executionContext, EntityReference suretyId)
        {
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            string processName = $"{nameof(DataHelpers)}.{nameof(GetOtherSuretyApprovalPeriodsWithStartDates)}";
            executionContext.Trace($"Entered {processName}");

            _ = suretyId ?? throw new ArgumentNullException(nameof(suretyId));

            IList<IrisSuretyApprovalPeriod> suretyApprovalPeriods = executionContext.ElevatedOrganizationService.Query<IrisSuretyApprovalPeriod>()
                .Select(field => new
                {
                    field.IrisSuretyApprovalPeriodId,
                    field.IrisAuthorizationStartDate,
                    field.IrisAuthorizationEndDate
                })
                .WhereAll(suretyApproval => suretyApproval
                    .Attribute(suretyId != null, IrisSuretyApprovalPeriod.Fields.IrisSuretyCompanyId).IsEqualTo<Guid?>(suretyId.Id)
                    .Attribute(IrisSuretyApprovalPeriod.Fields.IrisAuthorizationStartDate).IsNotNull())
                .RetrieveAll();

            executionContext.Trace($"Exiting {processName} - Completed");

            return suretyApprovalPeriods;
        }

```

## **Changes Made**

Rather than changing this code I had questions about whether it needs changing or not. It doesn't resemble the error handling presented in chapter 7, however, it does represent some of the principles of error handling. There is error handling where the two critical parameters passed in the signature are null checked and will throw a null exception if they are indeed null with the name of the parameter that caused the exception. I don't know if it would make sense to wrap this in a try catch block considering I think it can only really fail based on those parameters being null since both are crucial to the operation taking place. The retrieve all if it fails to find any matching records will just return an empty object which throws no error and isn't strictly speaking an error with the code. The error handling also does not get in the way of the logic in the function in any way. There is tracing as well for further information in case something were to go wrong. I think the only thing I would change here is on line 29 it does another null check for the **`suretyId`** when on line 19 a null check is already done and an exception will be thrown if it is null. I would love to hear if a try catch block would be superior or if there is a pro versus con in approaches of try catch versus how the error handling is done here. 

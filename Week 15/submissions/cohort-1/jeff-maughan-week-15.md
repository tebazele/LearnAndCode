# **Week 15: Code Smells & Heuristics - Jeff Maughan**

This README showcases examples of common code smells and how to refactor them, demonstrating the importance of addressing these issues to maintain code quality and adhere to In Time Tec's commitment to continuous improvement and technical excellence.

## **Table of Contents**
1. **[Long Method & Incorrect Behavior at the Boundaries](#long-method-and-incorrect-behavior-at-the-boundaries)**
2. **[Commented Out Code](#commented-out-code)**
3. **[Encapsulate Boundary Conditions](#encapsulate-boundary-conditions)**

## **Long Method and Incorrect Behavior at the Boundaries**

### **Code Smells**  

This method is too long and includes too many levels of conditionals to easily follow or maintain. Also, because of the way it was implemented, there are edge cases that don't function as intended, which has impacted how the email/correspondence framework can be used. For example, if we need to insert data from more than one record of the same type, we are unable to do so in emails. 

Additionally, there is a lot of obscured intent due to the naming conventions of the parameters and variables throughout the method.

While this code "works" it is incredibly hard for new engineers to understand and troubleshoot when issues arise.

Refactoring this is a bigger task than I had time to take on this week, and I have it targeted as a high value refactor when we get additional funding for our project.

```cs
/// <summary>
/// Replace Dynamic values
/// </summary>
/// <param name="tEntity"></param>
/// <returns></returns>
public static List<KeyValuePair<string, string>> ApplyDynamicValues(IGrouping<string, KeyValuePair<string, string>> keyGrp, 
    List<KeyValuePair<string, string>> eGrp, string sourceRecordId, string sourceRecordLogicalName, ICDSExecutionContext context)
{
    if (string.IsNullOrEmpty(sourceRecordLogicalName))
        return eGrp;

    var entityMetadata = context.GetEntityMetadata(sourceRecordLogicalName, EntityFilters.Attributes, MetaDataCacheTimeout);
    List<AttributeMetadata> listMetadata = entityMetadata.Attributes.ToList();
    List<string> eFields = new List<string>();

    foreach (var keyValue in keyGrp)
    {
        var attribute = listMetadata.Where(r => r.LogicalName == keyValue.Value).SingleOrDefault();
        if (attribute != null)
        {
            eFields.Add(keyValue.Value);
        }
    }
    if (eFields.Count <= 0) return eGrp;

    var queryExp = new QueryExpression()
    {
        ColumnSet = new ColumnSet(eFields.ToArray()),
        EntityName = sourceRecordLogicalName,
        Criteria = { }
    };
    var con = new ConditionExpression
    {
        AttributeName = entityMetadata.PrimaryIdAttribute,
        Operator = ConditionOperator.Equal,
        Values = { new Guid(sourceRecordId) }
    };
    queryExp.Criteria.Conditions.Add(con);

    var results = context.OrganizationService.RetrieveMultiple(queryExp);
    if (results != null && results.Entities.Count > 0)
    {
        foreach (var keyValue in keyGrp)
        {
            foreach (var record in results.Entities)
            {
                if (record.Attributes.Contains(keyValue.Value))
                {
                    int removeCount = eGrp.RemoveAll(x => x.Key == keyValue.Key + ":" + keyValue.Value);
                    AttributeMetadata attributeResponse = listMetadata.Where(a => a.LogicalName == keyValue.Value).SingleOrDefault();
                    if (removeCount > 0)
                    {
                        switch (attributeResponse.AttributeType)
                        {
                            case AttributeTypeCode.String:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.GetAttributeValue<string>(keyValue.Value)));
                                break;
                            case AttributeTypeCode.Memo:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.Attributes[keyValue.Value].ToString()));
                                break;
                            case AttributeTypeCode.Lookup:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.GetAttributeValue<EntityReference>(keyValue.Value).Name));
                                break;
                            case AttributeTypeCode.Boolean:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.GetAttributeValue<bool>(keyValue.Value).ToString()));
                                break;
                            case AttributeTypeCode.Picklist:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.FormattedValues[keyValue.Value]));
                                break;
                            case AttributeTypeCode.Money:
                                string fieldValue = Math.Round(record.GetAttributeValue<Money>(keyValue.Value).Value, 2).ToString();
                                string concatValue = $"${fieldValue}";
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, concatValue));
                                break;
                            case AttributeTypeCode.DateTime:
                                DateTime dateTimeValue = record.GetAttributeValue<DateTime>(keyValue.Value);
                                var value = (((DateTimeAttributeMetadata)attributeResponse).Format == DateTimeFormat.DateOnly) ? dateTimeValue.ToShortDateString() : dateTimeValue.ToString();
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, value));
                                break;
                            case AttributeTypeCode.Decimal:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.FormattedValues[keyValue.Value].ToString()));
                                break;
                            case AttributeTypeCode.Integer:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.GetAttributeValue<int>(keyValue.Value).ToString()));
                                break;
                            case AttributeTypeCode.Uniqueidentifier:
                                eGrp.Add(new KeyValuePair<string, string>(keyValue.Key + ":" + keyValue.Value, record.GetAttributeValue<Guid>(keyValue.Value).ToString()));
                                break;
                        }
                    }
                }
            }
        }
    }
    return eGrp;
}

```

## **Commented Out Code**

### **Code Smell**

This is a simple one, but we not only commented out some code, but added another comment about why it was commented out rather than relying on the version control.  

```cs
private static void UpdateCoverage(ICDSPluginExecutionContext executionContext, Account surety, IrisSuretyApprovalPeriod approvalPeriod, bool isSubsidiary)
{
    IrisCoverage coverage = DataHelpers.GetCoverage(executionContext, surety.Id, fields => new
        {
            fields.IrisExpirationDate,
            fields.IrisCancellationDate
        });

    if (isSubsidiary)
    {
        coverage.IrisExpirationDate = approvalPeriod.IrisAuthorizationEndDate;
        executionContext.Trace($"Coverage expiration date updated to {coverage.IrisExpirationDate}");
    }
    else
    {
        coverage.IrisCancellationDate = approvalPeriod.IrisAuthorizationEndDate;

        // Leaving in for now in case we need to re-add this functionality
        //IList<IrisSuretyApprovalPeriod> subsidiaryApprovalPeriods = GetSubsidiaryApprovalPeriods(executionContext, surety);
        
        //foreach (IrisSuretyApprovalPeriod subsidiaryApprovalPeriod in subsidiaryApprovalPeriods)
        //{
        //    executionContext.Trace($"Surety {surety.Id} - Updating Subsidiary Approval Period {subsidiaryApprovalPeriod.Id}");
        //    subsidiaryApprovalPeriod.IrisAuthorizationEndDate = approvalPeriod.IrisAuthorizationEndDate;
        //    subsidiaryApprovalPeriod.Statecode = approvalPeriod.Statecode ?? IrisSuretyApprovalPeriod.eStatecode.Inactive;
        //    subsidiaryApprovalPeriod.Statuscode = approvalPeriod.Statuscode;

        //    subsidiaryApprovalPeriod.Update(executionContext.ElevatedOrganizationService);
        //}
    }

    coverage.Update(executionContext.ElevatedOrganizationService);
}

```

### **Refactored Code**

Removed the commented out code and additional comment documenting why it was left in.

```cs
private static void UpdateCoverage(ICDSPluginExecutionContext executionContext, Account surety, IrisSuretyApprovalPeriod approvalPeriod, bool isSubsidiary)
{
    IrisCoverage coverage = DataHelpers.GetCoverage(executionContext, surety.Id, fields => new
        {
            fields.IrisExpirationDate,
            fields.IrisCancellationDate
        });

    if (isSubsidiary)
    {
        coverage.IrisExpirationDate = approvalPeriod.IrisAuthorizationEndDate;
        executionContext.Trace($"Coverage expiration date updated to {coverage.IrisExpirationDate}");
    }
    else
    {
        coverage.IrisCancellationDate = approvalPeriod.IrisAuthorizationEndDate;
    }

    coverage.Update(executionContext.ElevatedOrganizationService);
}

```

## **Encapsulate Boundary Conditions**

### **Code Smell**

The CreateSubsidiaryCoverage method had a condition for setting the IrisJurisdictionEffectiveDate value that was hard to follow because of the length of it. 

```cs
private static IrisCoverage CreateSubsidiaryCoverage(IrisCoverage parentCoverage, Account subsidiary, IrisSuretyApprovalPeriod approvalPeriod)
{
    IrisCoverage coverage = new IrisCoverage()
    {
        IrisInsuredType = GlobalEnums.eIrisInsuredtype.AdditionalInsured,
        IrisEffectiveDate = parentCoverage.IrisEffectiveDate,
        IrisJurisdictionEffectiveDate = subsidiaryAuthStart.Value.CompareTo(parentCoverageEffective.Value) > 0 ? approvalPeriod.IrisAuthorizationStartDate : parentCoverage.IrisEffectiveDate,
        IrisExpirationDate = new DateTime(DateTime.Now.AddYears(1).Year, 1, 1),
        IrisPolicyNumber = parentCoverage.IrisPolicyNumber,
        IrisInsuredName = subsidiary.Name,
        IrisInsuredFein = subsidiary.IrisFEIN,
        IrisInsuredLegalStatus = subsidiary.IrisLegalStatusCode,
        IrisCoverageSource = GlobalEnums.eIrisCoveragesource.SelfInsured,
        IrisInsuredId = subsidiary,
        IrisParentCoverageId = parentCoverage
    };

    return coverage;
}

```

### **Refactored Code**

I encapsulated that logic in a new method called "GetJurisdictionEffectiveDate" along with another method returning a boolean for helping decide which date should be returned, making the intent of the function a lot more clear and easy to follow.

```cs
        private static IrisCoverage CreateSubsidiaryCoverage(IrisCoverage parentCoverage, Account subsidiary, IrisSuretyApprovalPeriod approvalPeriod)
        {
            IrisCoverage coverage = new IrisCoverage()
            {
                IrisInsuredType = GlobalEnums.eIrisInsuredtype.AdditionalInsured,
                IrisEffectiveDate = parentCoverage.IrisEffectiveDate,
                IrisJurisdictionEffectiveDate = GetJurisdictionEffectiveDate(approvalPeriod.IrisAuthorizationStartDate, parentCoverage.IrisEffectiveDate),
                IrisExpirationDate = new DateTime(DateTime.Now.AddYears(1).Year, 1, 1),
                IrisPolicyNumber = parentCoverage.IrisPolicyNumber,
                IrisInsuredName = subsidiary.Name,
                IrisInsuredFein = subsidiary.IrisFEIN,
                IrisInsuredLegalStatus = subsidiary.IrisLegalStatusCode,
                IrisCoverageSource = GlobalEnums.eIrisCoveragesource.SelfInsured,
                IrisInsuredId = subsidiary,
                IrisParentCoverageId = parentCoverage
            };

            return coverage;
        }

        private static DateTime? GetJurisdictionEffectiveDate(DateTime? subsidiaryAuthStart, DateTime? parentCoverageEffective)
        {
            DateTime? jurisdictionEffectiveDate = parentCoverageEffective;
            if (IsSubsidiaryAuthStartAfterParentCoverageEffective(subsidiaryAuthStart, parentCoverageEffective))
            {
                jurisdictionEffectiveDate = subsidiaryAuthStart;
            }
            return jurisdictionEffectiveDate;
        }

        private static bool IsSubsidiaryAuthStartAfterParentCoverageEffective(DateTime? subsidiaryAuthStart, DateTime? parentCoverageEffective)
        {
            return subsidiaryAuthStart.Value.CompareTo(parentCoverageEffective.Value) > 0;
        }
```

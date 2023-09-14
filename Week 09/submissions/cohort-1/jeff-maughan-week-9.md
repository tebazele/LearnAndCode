# **Week 9: SOLID Principles - Jeff Maughan**

This README showcases examples of applying each of the SOLID principles to the IRIS codebase with a focus on improving code maintainability, extensibility, and testability. 

## **Table of Contents**

- **[Single Responsibility Principle](#single-responsibility-principle)**
- **[Open Closed Principle](#open-closed-principle)**
- **[Liskov Substitution Principle](#liskov-substitution-principle)**
- **[Interface Segregation Principle](#interface-segregation-principle)**
- **[Dependency Inversion Principle](#dependency-inversion-principle)**
- **[SOLID Principles Explanation of Examples](#solid-principles-explanation-of-examples)**

## **Single Responsibility Principle**

**Example:**

```cs
public class SuretyApprovalPeriodDateCheck : PluginBase
{
    public SuretyApprovalPeriodDateCheck(string unsecureConfig, string secureConfig) : base(unsecureConfig, secureConfig)
    {
        RegisterCreateHandler<IrisSuretyApprovalPeriod>(ePluginStage.PreOperation, OnSuretyApprovalPeriodCreation);
        RegisterUpdateHandler<IrisSuretyApprovalPeriod>(ePluginStage.PreOperation, OnSuretyApprovalPeriodUpdate);
    }

    private void OnSuretyApprovalPeriodCreation(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target, EntityReference createdId)
    {
        DateTime? startDate = target.IrisAuthorizationStartDate;

        if (startDate == null)
        {
            return;
        }

        if (HasOverlappingApprovalPeriods(executionContext, target))
        {
            throw new InvalidPluginExecutionException(ExceptionConstants.OverlappingSuretyApprovalPeriods);
        }
    }

    private void OnSuretyApprovalPeriodUpdate(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target)
    {
        IrisSuretyApprovalPeriod preMergedTarget = executionContext.PreMergedTarget.ToEntity<IrisSuretyApprovalPeriod>();

        DateTime? startDate = preMergedTarget.IrisAuthorizationStartDate;

        if (startDate == null)
        {
            return;
        }

        if (HasOverlappingApprovalPeriods(executionContext, preMergedTarget))
        {   
            throw new InvalidPluginExecutionException(ExceptionConstants.OverlappingSuretyApprovalPeriods);
        }
    }

    private bool HasOverlappingApprovalPeriods(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target)
    {
        IList<IrisSuretyApprovalPeriod> approvalPeriodsForSurety = DataHelpers.GetOtherSuretyApprovalPeriodsWithStartDates(executionContext, target.IrisSuretyCompanyId);

        foreach (IrisSuretyApprovalPeriod period in approvalPeriodsForSurety)
        {
            if (IsOverlappingExistingPeriod(period, target))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsOverlappingExistingPeriod(IrisSuretyApprovalPeriod period, IrisSuretyApprovalPeriod target)
    {
        if (period.IrisSuretyApprovalPeriodId != target.IrisSuretyApprovalPeriodId)
        {
            DateTime? periodStartDate = period.IrisAuthorizationStartDate;
            DateTime? periodEndDate = period.IrisAuthorizationEndDate;
            DateTime? targetStartDate = target.IrisAuthorizationStartDate;
            DateTime? targetEndDate = target.IrisAuthorizationEndDate;

            if (periodEndDate == null && targetEndDate == null)
            {
                return true;
            }

            if (periodEndDate == null && periodStartDate < targetEndDate)
            {
                return true;
            }

            if (targetEndDate == null && targetStartDate < periodEndDate)
            {
                return true;
            }

            if (periodStartDate > targetStartDate)
            {
                if (targetEndDate > periodStartDate)
                {
                    return true;
                }
            }
            else
            {
                if (periodEndDate > targetStartDate)
                {
                    return true;
                }
            }
        }

        return false;
    }
}

```

## **Open Closed Principle**

**Example:**

```cs
public interface IFieldValidationTest
{
    bool IsApplicableTest(OptionSetValue errorCode, string fieldDN);

    bool IsSpecificForDNField(string fieldDN);

    ValidationError Test(ICDSExecutionContext executionContext, IrisIAIABCTransaction transaction, string fieldName);
}

public abstract class FieldTestBase : IFieldValidationTest
{
    private string ErrorNumber { get; }

    private string DefaultErrorText { get; }

    private int TargetErrorCode { get; }

    private string[] TargetDNFields { get; }

    public FieldTestBase(GlobalEnums.eIrisNccifielderrorcodes targetCode, string errorNumber, string defaultErrorText, params string[] targetDNFields)
    {
        TargetErrorCode = (int)targetCode;
        ErrorNumber = errorNumber;
        DefaultErrorText = defaultErrorText;
        TargetDNFields = targetDNFields;
    }

    public FieldTestBase(GlobalEnums.eIrisNccifielderrorcodes targetCode, string errorNumber, params string[] targetDNFields)
        : this(targetCode, errorNumber, null, targetDNFields)
    {
    }

    public bool IsApplicableTest(OptionSetValue errorCode, string fieldDN)
    {
        return errorCode?.Value == TargetErrorCode
            && (TargetDNFields.Length == 0
                || TargetDNFields.Contains(fieldDN));
    }

    public bool IsSpecificForDNField(string fieldDN)
    {
        return TargetDNFields?.Contains(fieldDN) == true;
    }

    public abstract ValidationError Test(IrisIAIABCTransaction transaction, string fieldName);

    protected ValidationError CreateAcknowledgementErrorRecord(string fieldName, IrisDNFieldValue dnFieldValue)
    {
        var errorText = dnFieldValue?.IrisErrorText
            ?? DefaultErrorText
            ?? "Invalid value.";

        return CreateAcknowledgementErrorRecord(fieldName, errorText);
    }

    protected ValidationError CreateAcknowledgementErrorRecord(string fieldName, string errorText = null)
    {
        string dnnumberOfTheField = fieldName?.Substring(2, 4);
        errorText = errorText
            ?? DefaultErrorText
            ?? "Invalid value";

        ValidationError errorRecord = new ValidationError
        {
            ElementNumber = dnnumberOfTheField,
            ErrorNumber = ErrorNumber,
            ErrorText = errorText
        };
        return errorRecord;
    }
}

public class ExpectedFieldTest : FieldTestBase
{
    public ExpectedFieldTest()
        : base(GlobalEnums.eIrisNccifielderrorcodes._108ExpectedField, "108", "Expected field.")
    { }

    public override ValidationError Test(IrisIAIABCTransaction transaction, string fieldName)
    {
        string fieldValue = transaction.GetPropertyValue<string>(fieldName);

        if (string.IsNullOrEmpty(fieldValue))
        {
            ValidationError errorRecord = CreateAcknowledgementErrorRecord(fieldName);
            return errorRecord;
        }

        return null;
    }
}

```

## **Liskov Substitution Principle**

**Example:**

```cs
public abstract class FieldTestBase : IFieldValidationTest
{
    private string ErrorNumber { get; }

    private string DefaultErrorText { get; }

    private int TargetErrorCode { get; }

    private string[] TargetDNFields { get; }

    public FieldTestBase(GlobalEnums.eIrisNccifielderrorcodes targetCode, string errorNumber, string defaultErrorText, params string[] targetDNFields)
    {
        TargetErrorCode = (int)targetCode;
        ErrorNumber = errorNumber;
        DefaultErrorText = defaultErrorText;
        TargetDNFields = targetDNFields;
    }

    public FieldTestBase(GlobalEnums.eIrisNccifielderrorcodes targetCode, string errorNumber, params string[] targetDNFields)
        : this(targetCode, errorNumber, null, targetDNFields)
    {
    }

    public bool IsApplicableTest(OptionSetValue errorCode, string fieldDN)
    {
        return errorCode?.Value == TargetErrorCode
            && (TargetDNFields.Length == 0
                || TargetDNFields.Contains(fieldDN));
    }

    public bool IsSpecificForDNField(string fieldDN)
    {
        return TargetDNFields?.Contains(fieldDN) == true;
    }

    public abstract ValidationError Test(IrisIAIABCTransaction transaction, string fieldName);

    protected ValidationError CreateAcknowledgementErrorRecord(string fieldName, IrisDNFieldValue dnFieldValue)
    {
        var errorText = dnFieldValue?.IrisErrorText
            ?? DefaultErrorText
            ?? "Invalid value.";

        return CreateAcknowledgementErrorRecord(fieldName, errorText);
    }

    protected ValidationError CreateAcknowledgementErrorRecord(string fieldName, string errorText = null)
    {
        string dnnumberOfTheField = fieldName?.Substring(2, 4);
        errorText = errorText
            ?? DefaultErrorText
            ?? "Invalid value";

        ValidationError errorRecord = new ValidationError
        {
            ElementNumber = dnnumberOfTheField,
            ErrorNumber = ErrorNumber,
            ErrorText = errorText
        };
        return errorRecord;
    }
}

public class DifferingDigitsTest : FieldTestBase
{
    public DifferingDigitsTest()
        : base(GlobalEnums.eIrisNccifielderrorcodes._040DifferingDigits, "040", "Must have differing digits.")
    {
    }

    public override ValidationError Test(IrisIAIABCTransaction transaction, string fieldName)
    {
        string fieldValue = transaction.GetPropertyValue<string>(fieldName);

        if (IsMonoDigit(fieldValue))
        {
            ValidationError errorRecord = CreateAcknowledgementErrorRecord(fieldName);
            return errorRecord;
        }

        return null;
    }

    private static bool IsMonoDigit(string fieldValue)
    {
        if (fieldValue != null)
        {
            Regex regexItem = new Regex("^([0-9])\\1*$");
            if (regexItem.IsMatch(fieldValue))
            {
                return true;
            }

            return false;
        }

        return false;
    }
}
```

## **Interface Segregation Principle**

**Before:**

```cs
public interface IWorker
{
    void Work();
    void Eat();
    void Sleep();
}

public class HumanWorker : IWorker
{
    public void Work()
    {
        // Human work behavior
    }

    public void Eat()
    {
        // Human eat behavior
    }

    public void Sleep()
    {
        // Human sleep behavior
    }
}

public class RobotWorker : IWorker
{
    public void Work()
    {
        // Robot work behavior
    }

    public void Eat()
    {
        // Robots don't eat
        throw new NotSupportedException("Robots don't eat.");
    }

    public void Sleep()
    {
        // Robots don't sleep
        throw new NotSupportedException("Robots don't sleep.");
    }
}

```

**After:**

```cs
public interface IWorker
{
    void Work();
}

public interface IEater
{
    void Eat();
}

public interface ISleeper
{
    void Sleep();
}

public class HumanWorker : IWorker, IEater, ISleeper
{
    public void Work()
    {
        // Human work behavior
    }

    public void Eat()
    {
        // Human eat behavior
    }

    public void Sleep()
    {
        // Human sleep behavior
    }
}

public class RobotWorker : IWorker
{
    public void Work()
    {
        // Robot work behavior
    }

    // No Eat() and Sleep() methods since robots don't eat or sleep
}

```

## **Dependency Inversion Principle**

**Before:**

```cs
public class FileLogger
{
    public void Log(string message)
    {
        // Log message to a file
    }
}

public class OrderProcessor
{
    private readonly FileLogger _logger;

    public OrderProcessor()
    {
        _logger = new FileLogger();
    }

    public void ProcessOrder(Order order)
    {
        // Process order logic
        _logger.Log("Order processed.");
    }
}

```

**After:**

```cs
public interface ILogger
{
    void Log(string message);
}

public class FileLogger : ILogger
{
    public void Log(string message)
    {
        // Log message to a file
    }
}

public class OrderProcessor
{
    private readonly ILogger _logger;

    public OrderProcessor(ILogger logger)
    {
        _logger = logger;
    }

    public void ProcessOrder(Order order)
    {
        // Process order logic
        _logger.Log("Order processed.");
    }
}

```

## **SOLID Principles: Explanation of Examples**

Below is an explanation of each example in the context of the corresponding SOLID principle.

### **Single Responsibility Principle (SRP)**

- **Example**: SRP is being followed throughout our project. Was not able to find an opportunity to refactor any code. This example demonstrates that the **`SuretyApprovalPeriodDateCheck`** class has a single responsibility of validating that an approval period record that is being added or updated does not overlap with another approval period linked to the same surety.

### **Open/Closed Principle (OCP)**

- **Example**: Also was unable to identify a violation of OCP in our project, so including an example of adherence to it instead. The **`IFieldValidationTest`** interface outlines the required attributes and methods for a field validation test in IRIS. It is closed for modification, but open for extension as shown in the **`FieldTestBase`** and the **`ExpectedFieldTest`** classes. The  **`FieldTestBase`** class implements the more generic supporting methods for individual field tests, and leaves the specific implementation for each individual test to the sub-classes, as seen in the **`ExpectedFieldTest`**.

### **Liskov Substitution Principle (LSP)**

- **Example**: An example of LSP in the IRIS project is also demonstrated in our EDP Framework field validation tests. Using a different sub-class of the **`FieldTestBase`** class from the previous example, the **`DifferingDigitsTest`** class inherits from the **`FieldTestBase`** class and overrides the **`Test`** method to perform the necessary field validation specific to that test, and to create an appropriate acknowledgment error if required. This adheres to LSP because any of the child field tests can be substituted for the parent **`FieldTestBase`** class.

### **Interface Segregation Principle (ISP)**

- **Before**: The **`IWorker`** interface contains methods for working, eating, and sleeping. This design forces the **`RobotWorker`** class to implement methods that it doesn't support (eating and sleeping), violating the ISP.

- **After**: The **`IWorker`** interface is refactored to include only the **`Work`** method. Two new interfaces, **`IEater`** and **`ISleeper`**, are introduced for handling eating and sleeping behavior. The **`HumanWorker`** class implements all three interfaces, while the **`RobotWorker`** class implements only the **`IWorker`** interface. This design adheres to the ISP, as classes are no longer forced to implement methods they don't support.

### **Dependency Inversion Principle (DIP)**

- **Before**: The **`OrderProcessor`** class has a direct dependency on the **`FileLogger`** class for logging messages. This design violates the DIP because the **`OrderProcessor`** class is tightly coupled to the specific implementation of the **`FileLogger`**.

- **After**: The **`ILogger`** interface is introduced, and the **`FileLogger`** class implements the interface. The **`OrderProcessor`** class is refactored to depend on the **`ILogger`** interface rather than the **`FileLogger`** class directly. This design adheres to the DIP, as it allows for greater flexibility and easier substitution of logging mechanisms without modifying the **`OrderProcessor`** class.

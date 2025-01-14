# **Week 11: Design Patterns - Jeff Maughan**

This README showcases examples of implementing design patterns in software development projects to improve code quality and maintainability. The purpose of this example is to demonstrate the positive impact of design patterns and their alignment with the Quality Manifesto's focus on well-structured code.

## **Table of Contents**

- **[Builder Pattern](#builder-pattern)**
- **[Proxy Pattern](#proxy-pattern)**
- **[Provider Pattern](#provider-pattern)**

## **Builder Pattern**

The Builder pattern allows you to simplify the process for building objects that can vary without having to pass all of the parameters into the constructor at the time the object is first created. Instead, you can add on to the object in a step-by-step fashion and return the modified object after each modifying step. 

In our project, we use builders heavily in our unit tests to create the mocked data with all the required attributes and relationships in a very easy to follow way. I'm including an example of one of the builders that we have created for this purpose.

### **Unit Test - InitializeTestData**

```cs
protected override void InitializeTestData(IOrganizationService service)
{
    new CrmEnvironmentBuilder()
        .WithBuilder<AccountBuilder>(Ids.SuretyAccountId, b => b
            .WithAccountClass(GlobalEnums.eIrisAccountclasstypes.Carrier))

        .WithBuilder<IrisSuretyApprovalPeriodBuilder>(Ids.FirstSuretyApprovalPeriodId, b => b
            .WithSurety(Ids.SuretyAccountId)
            .WithStartDate(TestData.firstStartDate)
            .WithEndDate(TestData.secondStartDate)
            .WithStatus(IrisSuretyApprovalPeriod.eStatecode.Inactive)
            .WithStatusReason(TestData.firstApprovalPeriodStatusReason))

        .WithBuilder<IrisSuretyApprovalPeriodBuilder>(Ids.SecondSuretyApprovalPeriodId, b => b
            .WithSurety(Ids.SuretyAccountId)
            .WithStartDate(TestData.secondStartDate)
            .WithStatus(IrisSuretyApprovalPeriod.eStatecode.Active)
            .WithStatusReason(TestData.secondApprovalPeriodStatusReason))

        .WithEntities<Ids>()
        .Create(service);
}

```

### **Builder**

```cs
public class IrisSuretyApprovalPeriodBuilder : EntityBuilder<IrisSuretyApprovalPeriod>
{
    public IrisSuretyApprovalPeriodBuilder(Id id) : base(id) { }

    public IrisSuretyApprovalPeriodBuilder WithSurety(Id value)
    {
        Record.IrisSuretyCompanyId = value;
        return this;
    }

    public IrisSuretyApprovalPeriodBuilder WithStartDate(DateTime value)
    {
        Record.IrisAuthorizationStartDate = value;
        return this;
    }

    public IrisSuretyApprovalPeriodBuilder WithEndDate(DateTime value)
    {
        Record.IrisAuthorizationEndDate = value;
        return this;
    }
    public IrisSuretyApprovalPeriodBuilder WithStatus(IrisSuretyApprovalPeriod.eStatecode value)
    {
        Record.Statecode = value;
        return this;
    }

    public IrisSuretyApprovalPeriodBuilder WithStatusReason(IrisSuretyApprovalPeriod.eStatuscode value)
    {
        Record.Statuscode = value;
        return this;
    }
}

```

## **Proxy Pattern**

The Proxy pattern allows you to interact with the objects in a way that affords control over the experience without having to alter the target object itself. One of the areas that we have used proxies in the IRIS project is with regard to custom plugin development and the early bound entities. In particular, it makes plugin development faster because it makes the entities and their attributes available to the developer in the IDE, so it helps to make sure you are not mistyping a field name in the code.

### **Before**

```cs
[EntityLogicalName("iris_ic36reportingperiod")]
public partial class IrisIC36ReportingPeriod : CCLLC.CDS.Sdk.EarlyBound.EntityProxy
{
	public const string EntityLogicalName = "iris_ic36reportingperiod";
	public const string PrimaryIdAttribute = "iris_ic36reportingperiodid";
	public const string PrimaryNameAttribute = "iris_name";

	public IrisIC36ReportingPeriod()
		: base("iris_ic36reportingperiod") {}

	#region Local OptionSet Enumerations

	#pragma warning disable IDE1006 // Naming Styles
	public enum eStatecode { Active=0,  Inactive=1, }
	public enum eStatuscode { Active=1,  Inactive=2, }
	#pragma warning restore IDE1006 // Naming Styles

	#endregion Local OptionSet Enumerations

	#region Late Bound Field Constants

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1034:Nested types should not be visible", Justification = "<Pending>")]
	public static class Fields
	{			
		public const string Id = "iris_ic36reportingperiodid";
		public const string CreatedBy = "createdby";
		public const string IrisIC36ReportingPeriodId = "iris_ic36reportingperiodid";
		public const string IrisIncompleteReportsCount = "iris_incompletereportscount";
		public const string IrisIncompleteReportsCountDate = "iris_incompletereportscount_date";
		public const string IrisIncompleteReportsCountState = "iris_incompletereportscount_state";
		public const string IrisName = "iris_name";
		public const string IrisQuarterEndDate = "iris_quarterenddate";
		public const string Statecode = "statecode";
		public const string StatecodeName = "statecodename";
		public const string Statuscode = "statuscode";
		public const string StatuscodeName = "statuscodename";
	}

	#endregion Late Bound Field Constants

	[AttributeLogicalName("iris_ic36reportingperiodid")]
	public override Guid Id
	{
		get => base.Id; 
		set 
		{
			IrisIC36ReportingPeriodId = value;
			base.Id = value;
		}
	}

	[AttributeLogicalName("createdby")]
	public virtual EntityReference CreatedBy
	{
		get => GetPropertyValue<EntityReference>("createdby"); 
	}

	[AttributeLogicalName("iris_ic36reportingperiodid")]
	public virtual Guid IrisIC36ReportingPeriodId
	{
		get => GetPropertyValue<Guid>("iris_ic36reportingperiodid"); 
		set => SetPropertyValue("iris_ic36reportingperiodid", value); 
	}

	[AttributeLogicalName("iris_incompletereportscount")]
	public virtual int? IrisIncompleteReportsCount
	{
		get => GetPropertyValue<int?>("iris_incompletereportscount"); 
	}

	[AttributeLogicalName("iris_incompletereportscount_date")]
	public virtual DateTime? IrisIncompleteReportsCountDate
	{
		get => GetPropertyValue<DateTime?>("iris_incompletereportscount_date"); 
	}

	[AttributeLogicalName("iris_incompletereportscount_state")]
	public virtual int? IrisIncompleteReportsCountState
	{
		get => GetPropertyValue<int?>("iris_incompletereportscount_state"); 
	}

	[AttributeLogicalName("iris_name")]
	public virtual string IrisName
	{
		get => GetPropertyValue<string>("iris_name"); 
		set => SetPropertyValue("iris_name", value); 
	}

	[AttributeLogicalName("iris_quarterenddate")]
	public virtual DateTime? IrisQuarterEndDate
	{
		get => GetPropertyValue<DateTime?>("iris_quarterenddate"); 
		set => SetPropertyValue("iris_quarterenddate", value); 
	}

	[AttributeLogicalName("statecode")]
	public virtual eStatecode? Statecode
	{
		get => (eStatecode?)GetPropertyValue<OptionSetValue>("statecode")?.Value;
		set => SetPropertyValue("statecode", value is null ? null : new OptionSetValue((int)value)); 
	}

	[AttributeLogicalName("statecodename")]
	public virtual string StatecodeName
	{
		get => GetPropertyValue<string>("statecodename"); 
	}

	[AttributeLogicalName("statuscode")]
	public virtual eStatuscode? Statuscode
	{
		get => (eStatuscode?)GetPropertyValue<OptionSetValue>("statuscode")?.Value;
		set => SetPropertyValue("statuscode", value is null ? null : new OptionSetValue((int)value)); 
	}

	[AttributeLogicalName("statuscodename")]
	public virtual string StatuscodeName
	{
		get => GetPropertyValue<string>("statuscodename"); 
	}


	[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "<Pending>")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:Naming Styles", Justification = "<Pending>")]
    [AttributeLogicalName("createdby")]
    [RelationshipSchemaName("lk_iris_ic36reportingperiod_createdby")]
    public SystemUser lk_iris_ic36reportingperiod_createdby
    {
        get { return this.GetRelatedEntity<SystemUser>("lk_iris_ic36reportingperiod_createdby",null); }
    }
}

```

## **Provider Pattern**

The Provider pattern interests me because I have dealth with prop drilling in previous projects and it makes it very difficult to track how far down the chain props have been passed/where they came from. Using a Provider to just skip to the component that needs access to the data and providing it there without having to pass it all the way down from the top is a great pattern to follow. I don't have an example of this to share, but will take more time exploring the available options for using a provider when working on new projects.

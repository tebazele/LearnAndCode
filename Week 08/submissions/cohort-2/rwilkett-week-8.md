My example comes from the project I am working on from Netacent, an example of composition as it applies to SQL.

Migrating data from a legacy system, there are several sources from which to create a single table of system Users.

1. Pulling Audit User ID's from the first table where the Username does not currently exist in the User IDMap table:
```sql
SELECT DISTINCT s.[AUDIT_USER_ID],
	'dbo.L1P_A_TABLE.TABLE.AUDIT_USER_ID'
FROM [ConversionCleansed].[dbo].[L1P_A_TABLE] s
LEFT JOIN [IDMap].[UserIDMap] m ON
	 m.[UserName] = s.[AUDIT_USER_ID]
WHERE m.[UserName] IS NULL AND
	s.[AUDIT_USER_ID] IS NOT NULL;

3. Pull users from other tables:

SELECT DISTINCT s.[AUDIT_USER_ID],
	'dbo.L1P_A_PAYMENT.AUDIT_USER_ID'
FROM [ConversionCleansed].[dbo].[L1P_A_PAYMENT] s
LEFT JOIN [IDMap].[UserIDMap] m ON
	m.[UserName] = s.[AUDIT_USER_ID]
WHERE m.[UserName] IS NULL AND
	s.[AUDIT_USER_ID] IS NOT NULL;
```

2. Insert User information into a Transform Table:

```sql
INSERT INTO [Transform].[Central_Application_User]
(
	[USERNAME],
	[NAME],
	[LOCAL_OFFICE],
	[USER_GROUPS],
	[GROUP],
	[AUDIT_USER_ID],
	[AUDIT_DATE],
	[AUDIT_TIME]
)
SELECT upt.[TAB_SEARCH_ARGUMENT] as [USERNAME],
	upt.[NAME],
	upt.[LOCAL_OFFICE],
	upt.[USER_GROUPS],
	upt.[GROUP],
	upt.[AUDIT_USER_ID],
	upt.[AUDIT_DATE],
	upt.[AUDIT_TIME]
FROM [ConversionCleansed].[dbo].[L1P_A_TABLE__UPT] upt
```

3. Pull from the Transform table and IDMap table to create the data for the Migrated User data
```sql
INSERT INTO [Export].[Central_Application_User] (
	[UserID],
	[Username],
	[Name],
	[TimeZoneID],
	[CreatedBy],
	[CreatedDate],
	[ModifiedBy],
	[ModifiedDate],
	[ConversionDisabled],
	[ConversionDisabledReason]
	)
SELECT um.[UserID],
	ISNULL(um.[UserName], 'Default User') AS [UserName],
	ISNULL(cau.[NAME], '') AS [Name],
	@hawaiiTimeZoneID AS [TimeZoneID],
	um2.[UserID] AS [CreatedBy],
	CONVERT(datetime2(2), FORMAT(CONVERT(date,RIGHT('0' + CONVERT(VARCHAR(6), cau.[AUDIT_DATE]),6),12), 'yyyy-MM-dd') + ' ' +
	STUFF(STUFF(RIGHT('0' + CONVERT(VARCHAR(6), cau.[AUDIT_TIME]), 6),3,0,':'), 6, 0, ':'),120) as [CreatedDate],
	um2.[UserID] AS [ModifiedBy],
	CONVERT(datetime2(2), FORMAT(CONVERT(date,RIGHT('0' + CONVERT(VARCHAR(6), cau.AUDIT_DATE),6),12), 'yyyy-MM-dd') + ' ' +
	STUFF(STUFF(RIGHT('0' + CONVERT(VARCHAR(6), cau.[AUDIT_TIME]), 6),3,0,':'), 6, 0, ':'),120) AS [ModifiedDate],
	0 as [ConversionDisabled],
	NULL as [ConversionDisabledReason]
FROM [ConversionTransform].[Transform].[Central_Application_User] cau
LEFT JOIN [DC].[IDMap].[UserIDMap] um ON
	um.[UserName] = cau.[USERNAME]
LEFT JOIN [DC].[IDMap].[UserIDMap] um2 ON
	um2.[UserName] = cau.AUDIT_USER_ID
```

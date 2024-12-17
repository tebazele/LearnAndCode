# **Quinnton Perri - Week 2: Meaningful Names**

## **Table of Contents**

- **[Introduction](#introduction)**
- **[Changes Made](#changes-made)**
- **[Reflection](#reflection)**

## **Introduction**

This week, we read about the importance of meaningful names for clean code principles. I made changes to an NGAT page that I made, improving variable names to make the code more readable and maintainable. I had some variables which were misleading to their purpose and usage.

## **Changes Made**

Here are some changes I made:

1. **Before**:
    
    ```cs
      const [billingLotsNoInvoices, setBillingLotsNoInvoices] = useState<
        number[]
    >([]);
    
    ```
    
    **After**:
    
    ```cs
    const [NoInvoiceLotIds, setNoInvoiceLotIds] = useState<
        number[]
    >([]);
    ```
    
    **Reason**: Changed the name **`billingLotsNoInvoices`** to **`NoInvoiceLotIds`** because this isn't the actual lots data. It's just the ids of the lots w/ no invoices.
    
2. **Before**:
    
    ```cs
        handleUpdatePastInvoices(invoicesToMigrate, allPastInvoices);
    
    ```
    
    **After**:
    
    ```cs
        handleAppendPastInvoices(invoicesToMigrate, allPastInvoices);
    
    ```
    
    **Reason**: I changed the name from update to append because I'm not making any changes to the invoices themselves, and I'm just adding more invoices in place for those I'm about to generate. 
    
3. **Before**:
    
    ```cs
    handleCheckBillingInvoices(
                    formatDate(startDate),
                    formatDate(endDate),
                    feedlotId,
                    isPreview,
                ),
    
    ```
    
    **After**:
    
    ```cs
    checkAreInvoicesGenerated(
                    formatDate(startDate),
                    formatDate(endDate),
                    feedlotId,
                    isPreview,
                ),
    ```
    
    **Reason**: Renamed **`handleCheckBillingInvoices`** to **`checkAreInvoicesGenerated`** for a clearer understanding of the function's purpose. What exactly am I checking for in this function for billing period invoices.
    

## **Reflection**

Changes to my NGAT page to have more meaningful names has made a significant difference in the code's readability from my own understanding. These changes allow better understanding of variables/functions, and their purposes to others without having to step into the code seeing what it checks for. I didn't have an dicussion regarding Quality Manifesto.

I notice that these changes will help other developers whom have had issues in the past understanding my code, and how I'm implementing this Page. 

# Learn & Code Week 2 - Erin Shiffler

## **Before Refactoring**

```cs
private void ERBtn_Click(object sender, EventArgs e)
{
    if (ErCount > 0)
    {
        PrintOrders ER_ImportOrders = new PrintOrders();
        try
        {
            if (FulfillmentConfiguration.IsMDIApplication.Trim().ToLower().Equals("true"))
            {
                ER_ImportOrders.orderType = "E";
                ER_ImportOrders.MdiParent = this;
                ER_ImportOrders.StartPosition = FormStartPosition.CenterScreen;
                ER_ImportOrders.Show();

            }
            else
            {
                ER_ImportOrders.StartPosition = FormStartPosition.CenterParent;
                ER_ImportOrders.orderType = "E";
                ER_ImportOrders.ShowDialog();
                ER_ImportOrders.Dispose();
                ER_ImportOrders = null;
            }
            ErCount = 0;

        }
        catch (Exception ex)
        {
            FulFillmentMessageBox.DisplayErrorMessage(this, ex.ToString());
            FulFillmentMessageBox.DisplayStackTrace(this, ex.StackTrace);
            if (ER_ImportOrders != null)
            {
                ER_ImportOrders.Dispose();
            }

        }
    }

    IsERPrinted = true;

    Check_Orders(null, null);
}

```

## **After Refactoring**

```cs
private void EmergencyBtn_Click(object sender, EventArgs emergency)
{
    if (EmergencyOrderCount > 0)
    {
        PrintOrders ImportEmergencyOrders = new PrintOrders();
        try
        {
            if (FulfillmentConfiguration.IsMDIApplication.Trim().ToLower().Equals("true"))
            {
                //Order type "E" = emergency
                ImportEmergencyOrders.orderType = "E";
                ImportEmergencyOrders.MdiParent = this;
                ImportEmergencyOrders.StartPosition = FormStartPosition.CenterScreen;
                ImportEmergencyOrders.Show();

            }
            else
            {
                ImportEmergencyOrders.StartPosition = FormStartPosition.CenterParent;
                ImportEmergencyOrders.orderType = "E";
                ImportEmergencyOrders.ShowDialog();
                ImportEmergencyOrders.Dispose();
                ImportEmergencyOrders = null;
            }
            EmergencyOrderCount = 0;

        }
        catch (Exception ex)
        {
            FulFillmentMessageBox.DisplayErrorMessage(this, ex.ToString());
            FulFillmentMessageBox.DisplayStackTrace(this, ex.StackTrace);
            if (ImportEmergencyOrders != null)
            {
                ImportEmergencyOrders.Dispose();
            }
        }
    }

    IsEmergencyOrdersPrinted = true;

    Check_Orders(null, null);
}
```

## **Refactoring Explanation**

In this refactoring example, we made the following changes to improve the meaningful names in the code:

1. Renamed the function **`ERBtn_Click()`** to **`EmergencyBtn_Click()`**. The new name provides a clearer description of the function's purpose.
2. Renamed the parameter **`e`** to **`emergency`**. This makes it easier to understand the purpose without having to read the entire function.
3. Changed global variables **`ErCount`** and **`IsERPrinted`** to **`EmergencyOrderCount`** and **`IsEmergencyOrdersPrinted`** respectively for easier understanding throughout the project. This helps readers understand what processes the variable is related to.
4. Changed classe name from **`ER_ImportOrders`** to **`ImportEmergencyOrders`**. This makes it easier to understand the type of PrintOrder that is being used throughout this method.
5. Added comment **`Order type "E" = emergency`** above where it is used to explain what E stands for in the database.

These changes make the code more readable and maintainable by providing clearer context and reducing ambiguity.
# **Week 12: Emergent Design**

This assignment showcases an example made in the AddOrUpdateRealizerRelatedCharges function where we are reducing duplicate code.

## **Table of Contents**

- **[No Duplication](#no-duplication)**

## **No Duplication**

Before:

```cs
public async Task AddOrUpdateRealizerRelatedCharges(RealizerShipment realizerShipment)
{
    List<BaseCharge> chargesToDelete = new();
    List<BaseCharge> chargesToUpdate = new();
    List<BaseCharge> chargesToAdd = new();

    .
    .
    .

    foreach (var realizer in realizerShipment.Realizers)
    {
        if (brandCharge != null)
        {
            if (brandChargePerHeadInCents == 0)
            {
                chargesToDelete.Add(brandCharge);
            }
            else
            {
                brandCharge.ChargeInCents = brandChargePerHeadInCents;
                brandCharge.Date = realizerShipment.Date;
                brandCharge.LotId = realizer.LotId;
                brandCharge.FeedLotId = realizerShipment.FeedLotId;

                chargesToUpdate.Add(brandCharge);
            }
        }
        else
        {
            if (brandChargePerHeadInCents != 0)
            {
                chargesToAdd.Add(new BrandRealizerCharge(realizerShipment, realizer, brandChargePerHeadInCents));
            }
        }

        if (revenueCharge != null)
        {
            if (realizer.CattleRevenue == null)
            {
                chargesToDelete.Add(revenueCharge);
            } else
            {
                revenueCharge.ChargeInCents = cattleRevenuePerHeadInCents;
                revenueCharge.Date = realizerShipment.Date;
                revenueCharge.LotId = realizer.LotId;
                revenueCharge.FeedLotId = realizerShipment.FeedLotId;

                chargesToUpdate.Add(revenueCharge);
            }
        }
        else
        {
            if (realizer.CattleRevenue != null)
            {
                chargesToAdd.Add(new RealizerRevenueCharge(realizerShipment, realizer));
            }
        }
    }

    await AddUpdateDeleteRange(chargesToAdd, chargesToUpdate, chargesToDelete);

}


```

After:

```cs
public async Task AddOrUpdateRealizerRelatedCharges(RealizerShipment realizerShipment)
{
    Dictionary<string, List<BaseCharge>> charges = new()
    {
        { "toAdd", new() },
        { "toUpdate", new() },
        { "toDelete", new() },
    };

    .
    .
    .

    foreach (var realizer in realizerShipment.Realizers)
    {
        charges = CalculateRealizerCharges<RealizerRevenueCharge>(realizer, existingCharges, cattleRevenuePerHeadInCents, realizerShipment, charges);
        charges = CalculateRealizerCharges<BrandRealizerCharge>(realizer, existingCharges, brandChargePerHeadInCents, realizerShipment, charges);
    }

    await AddUpdateDeleteRange(charges["toAdd"], charges["toUpdate"], charges["toDelete"]);
}

.
.
.

private Dictionary<string, List<BaseCharge>> CalculateRealizerCharges<TModel>(Realizer realizer, List<RealizerCharge> existingCharges, int chargeInCents, RealizerShipment realizerShipment, Dictionary<string, List<BaseCharge>> charges)
    where TModel : RealizerCharge
{
    TModel charge = (TModel)existingCharges.Where(charge => charge.RealizerId == realizer.RealizerId && charge.Discriminator == nameof(TModel)).FirstOrDefault();

    if (charge != null)
    {
        if (chargeInCents == 0)
        {
            charges["toDelete"].Add(charge);
        }
        else
        {
            charge.ChargeInCents = chargeInCents;
            charge.Date = realizerShipment.Date;
            charge.LotId = realizer.LotId;
            charge.FeedLotId = realizerShipment.FeedLotId;

            charges["toUpdate"].Add(charge);
        }
    }
    else
    {
        if (chargeInCents != 0)
        {
            if (typeof(TModel) == typeof(BrandRealizerCharge))
            {
                charges["toAdd"].Add(new BrandRealizerCharge(realizerShipment, realizer, chargeInCents));
            }
            else if (typeof(TModel) == typeof(RealizerRevenueCharge))
            {
                charges["toDelete"].Add(new RealizerRevenueCharge(realizerShipment, realizer));
            }
        }
    }

    return charges;
}
```

**Explanation:**

This example is taken from a method responsible for calculating the charges based on the Realizer's cattle revenue and brand charges, and then adding, updating, or deleting the charges accordingly. Both the cattle revenue and brand charges are calculated in the same way, so the code is refactored to reduce duplication by extracting the calculation logic into a separate method. This makes the code more readable and maintainable, and aligns better with the DRY principle.

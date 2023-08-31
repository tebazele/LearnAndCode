# **Week 6: Organizing Objects and Data Structures**

I had a hard time locating a hybrid class to use for this assignment, but I think I found an adequate example. Any class that closely resembled a hybrid class were all attempting to override some basic functions that are part of these data structures, such as the `Equals` function and `GetHashCode` function. I'm not sure if this would still be considered a hybrid class because of that, but will use this example anyways.

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Changes Made](#changes-made)**
- **[Impact of Changes](#impact-of-changes)**

## **Before Refactoring**

```cs
namespace FeedlotManager.Models.LotSummary
{
    public class CurrentHeadCountModel
    {
        public long? Purchased { get; set; }
        public override bool Equals(object obj)
        {
            var cchd = obj as CurrentHeadCountModel;
            if (base.Equals(obj))
            {
                return true;
            }
            else
            {
                var result = cchd.Dead == this.Dead;
                result = result && cchd.PeriodDead == this.PeriodDead;
                result = result && cchd.Realizers == this.Realizers;
                result = result && cchd.Purchased == this.Purchased;
                result = result && cchd.Sold == this.Sold;
                result = result && cchd.Remaining == this.Remaining;
                return result;
            }

        }
        public long? Sold { get; set; }
        public long? Dead { get; set; }
        public long? PeriodDead { get; set; }
        public long? Realizers { get; set; }
        public long? Remaining { get; set; }
    }
}

```

## **After Refactoring**

```cs
namespace FeedlotManager.Models.LotSummary
{
    public class CurrentHeadCountModel
    {
        public long? Purchased { get; set; }
        public long? Sold { get; set; }
        public long? Dead { get; set; }
        public long? PeriodDead { get; set; }
        public long? Realizers { get; set; }
        public long? Remaining { get; set; }
    }

    public class CurrentHeadModelBehavior
    {
        public bool Equals(CurrentHeadCountModel firstCurrentHeadCount, CurrentHeadCountModel secondCurrentHeadCount)
        {
            if (firstCurrentHeadCount.Equals(secondCurrentHeadCount))
            {
                return true;
            }
            else
            {
                var result = firstCurrentHeadCount.Dead == secondCurrentHeadCount.Dead;
                result = result && firstCurrentHeadCount.PeriodDead == secondCurrentHeadCount.PeriodDead;
                result = result && firstCurrentHeadCount.Realizers == secondCurrentHeadCount.Realizers;
                result = result && firstCurrentHeadCount.Purchased == secondCurrentHeadCount.Purchased;
                result = result && firstCurrentHeadCount.Sold == secondCurrentHeadCount.Sold;
                result = result && firstCurrentHeadCount.Remaining == secondCurrentHeadCount.Remaining;
                return result;
            }
        }
    }
}
}

```

## **Changes Made**

- Rather than overriding the `Equals` function, I created a new class called `CurrentHeadModelBehavior` that contains a function called `Equals` that takes in two `CurrentHeadCountModel` objects and compares them.

## **Impact of Changes**

First off, I'm not even sure if it's necessary to override the `Equals` function in this case. All of these values being compared between the two instances of `CurrentHeadCountModel` are basic data types, but I'm assuming that the original developer saw a need to override the `Equals`.
In any case, by creating a new class that contains the `Equals` function, it allows for the `CurrentHeadCountModel` class to be more focused on the data it contains, rather than the behavior of the class.

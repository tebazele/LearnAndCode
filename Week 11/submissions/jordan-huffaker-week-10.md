# **Week 10: Unit Tests & Test-Driven Development**

This README provides unit tests I created for the test-driven development of a new method called GetLotPensWithHeadCounts. This method takes a list of LotPen objects and a lot ID as parameters and returns a list of strings containing the names of the pens and their head counts for the specified lot.

## **Table of Contents**

- **[Writing Unit Tests](#writing-unit-tests)**
- **[After Unit Tests & TDD](#after-unit-tests--tdd)**
- **[Impact of Unit Tests & TDD](#impact-of-unit-tests--tdd)**

## **Writing Unit Tests**

```cs
[TestMethod]
public void GetLotPenCountWithEmptyLotPenList()
{
    List<LotPen> lotPens = new();
    int lotId = 1;
    List<string> currentPenHeadCounts = (List<string>)_getLotPensWithHeadCounts.Invoke(_processingWorksetService, new object[] { lotPens, lotId });
    Assert.AreEqual(0, currentPenHeadCounts.Count);
}

[TestMethod]
public void GetLotPenCountWithNullLotPenList()
{
    List<LotPen> lotPens = null;
    int lotId = 1;
    List<string> currentPenHeadCounts = (List<string>)_getLotPensWithHeadCounts.Invoke(_processingWorksetService, new object[] { lotPens, lotId });
    Assert.AreEqual(0, currentPenHeadCounts.Count);
}

[TestMethod]
public void GetLotPenCountWithLotPensOfDifferentLotIds()
{
    List<LotPen> lotPensWithPens = new List<LotPen>()
    {
        new LotPen
        {
            LotPenId = 1,
            LotId = 1,
            HdCount = 1,
            PenId = 1,
            Pen = new Pen
            {
                Name = "Pen 1"
            }
        },
        new LotPen
        {
            LotPenId = 2,
            LotId = 2,
            HdCount = 2,
            PenId = 2,
            Pen = new Pen
            {
                Name = "Pen 2"
            }
        },
        new LotPen
        {
            LotPenId = 3,
            LotId = 3,
            HdCount = 3,
            PenId = 3,
            Pen = new Pen
            {
                Name = "Pen 3"
            }
        }
    };

    int lotId = 1;
    List<string> currentPenHeadCounts = (List<string>)_getLotPensWithHeadCounts.Invoke(_processingWorksetService, new object[] { lotPensWithPens, lotId });
    Assert.AreEqual(1, currentPenHeadCounts.Count);
}

[TestMethod]
public void GetAlphabetizedLotPenCount()
{
    List<LotPen> lotPensWithPens = new List<LotPen>()
    {
        new LotPen
        {
            LotPenId = 1,
            LotId = 1,
            HdCount = 1,
            PenId = 1,
            Pen = new Pen
            {
                Name = "B002"
            }
        },
        new LotPen
        {
            LotPenId = 3,
            LotId = 1,
            HdCount = 3,
            PenId = 3,
            Pen = new Pen
            {
                Name = "C001"
            }
        },
        new LotPen
        {
            LotPenId = 2,
            LotId = 1,
            HdCount = 2,
            PenId = 2,
            Pen = new Pen
            {
                Name = "A003"
            }
        }
    };
    int lotId = 1;
    List<string> currentPenHeadCounts = (List<string>)_getLotPensWithHeadCounts.Invoke(_processingWorksetService, new object[] { lotPensWithPens, lotId });
    Assert.AreEqual("A003-2", currentPenHeadCounts[0]);
    Assert.AreEqual("B002-1", currentPenHeadCounts[1]);
    Assert.AreEqual("C001-3", currentPenHeadCounts[2]);
}
```

## **After Unit Tests & TDD**

```cs
private List<string> GetLotPensWithHeadCounts(List<LotPen> lotPens, int lotId)
{
    List<string> currentPenHeadCounts = new();

    if (!Validations.IsListNullOrEmpty(lotPens))
    {
        List<LotPen> currentLotPensByLot = lotPens.Where(lotPen => lotPen.LotId == lotId).OrderBy(lotPen => lotPen.Pen.Name).ToList();

        currentLotPensByLot.ForEach(lotPen =>
        {
            currentPenHeadCounts.Add(lotPen.Pen.Name + "-" + lotPen.HdCount);
        });
    }

    return currentPenHeadCounts;
}
```

## **Impact of Unit Tests & TDD**

As I was writing the units tests, I was using TDD to incrementally development and improve the GetLotPensWithHeadCounts method. The units tests helped me consider additional edge cases and account for them, such as if the lotPens were null rather than empty. Additionally, I found using GitHub Co-Pilot to be very helpful in creating tests. For example, I was able to provide a description of what I wanted the list of lotPens being passed in to look like, and Co-Pilot would generate the code for me. In cases where numerous tests need to be written, this can be a huge time saver.

Overall, I found developing through testing to be more comforting. I feel more confident that my code is working as intended and that I have accounted for edge cases.

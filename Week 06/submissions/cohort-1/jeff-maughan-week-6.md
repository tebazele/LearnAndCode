# **Week 6: Organizing Objects and Data Structures - Jeff Maughan**

This README showcases examples of improving object and data structure organization within a project, with a focus on creating modular, maintainable code that aligns with the Quality Manifesto's emphasis on technical excellence.

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Changes Made](#changes-made)**
- **[Impact of Changes](#impact-of-changes)**

## **Before Refactoring**

```cs
public partial class Account : IEmployerSearchResult, IEqualityComparer<Account>
{
    private const int EmployerNameScore = 20;
    private const int FeinScore = 20;
    private const int UiNumberScore = 20;
    private const int LegalStatusCodeScore = 15;
    private const int StreetAddressScore = 10;
    private const int CityScore = 5;
    private const int PhoneNumberScore = 5;
    private const int ZipScore = 5;

    public int GetMatchScore(IEmployerSearchParams searchParams, string modifiedName = null)
    {
        int score = 0;

        score = MatchScoring.IncrementScoreIfMatched(searchParams.EmployerName, Name, score, EmployerNameScore, modifiedName);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.FEIN, IrisFEIN, score, FeinScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.UINumber, IrisUINumber, score, UiNumberScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.LegalStatus, IrisLegalStatusCode, score, LegalStatusCodeScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.StreetAddress, Address1Line1, score, StreetAddressScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.City, Address1City, score, CityScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.PhoneNumber, Telephone1, score, PhoneNumberScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.ZipCode, Address1PostalCode, score, ZipScore);

        return score;
    }

    public bool Equals(Account x, Account y)
    {
        // If both accounts are referencing the same object return true
        if (object.ReferenceEquals(x, y))
        {
            return true;
        }

        // If either object is null, return false
        if (object.ReferenceEquals(x, null) || object.ReferenceEquals(y, null))
        {
            return false;
        }

        return x.Id == y.Id;
    }

    public int GetHashCode(Account employer)
    {
        // Check whether employer is null
        if (object.ReferenceEquals(employer, null))
        {
            return 0;
        }

        // Get hash code for each field if they are not null
        int hashEmployerId = employer.Id == null ? 0 : employer.Id.GetHashCode();
        int hashEmployerName = employer.Name == null ? 0 : employer.Name.GetHashCode();
        int hashEmployerFEIN = employer.IrisFEIN == null ? 0 : employer.IrisFEIN.GetHashCode();
        int hashEmployerUINumber = employer.IrisUINumber == null ? 0 : employer.IrisUINumber.GetHashCode();
        int hashEmployerLegalStatus = employer.IrisLegalStatusCode == null ? 0 : employer.IrisLegalStatusCode.GetHashCode();
        int hashEmployerAddress1Line1 = employer.Address1Line1 == null ? 0 : employer.Address1Line1.GetHashCode();
        int hashEmployerAddress1City = employer.Address1City == null ? 0 : employer.Address1City.GetHashCode();
        int hashEmployerTelephone1 = employer.Telephone1 == null ? 0 : employer.Telephone1.GetHashCode();
        int hashEmployerZip = employer.Address1PostalCode == null ? 0 : employer.Address1PostalCode.GetHashCode();

        // Calculate the hash code for the employer
        return hashEmployerId ^ hashEmployerName ^ hashEmployerFEIN ^ hashEmployerUINumber ^ hashEmployerLegalStatus ^ hashEmployerAddress1Line1 ^ hashEmployerAddress1City ^ hashEmployerTelephone1 ^ hashEmployerZip;
    }
}
```

## **After Refactoring**

```cs
public partial class Account : IEmployerSearchResult
{
    private const int EmployerNameScore = 20;
    private const int FeinScore = 20;
    private const int UiNumberScore = 20;
    private const int LegalStatusCodeScore = 15;
    private const int StreetAddressScore = 10;
    private const int CityScore = 5;
    private const int PhoneNumberScore = 5;
    private const int ZipScore = 5;

    public int GetMatchScore(IEmployerSearchParams searchParams, string modifiedName = null)
    {
        int score = 0;

        score = MatchScoring.IncrementScoreIfMatched(searchParams.EmployerName, Name, score, EmployerNameScore, modifiedName);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.FEIN, IrisFEIN, score, FeinScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.UINumber, IrisUINumber, score, UiNumberScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.LegalStatus, IrisLegalStatusCode, score, LegalStatusCodeScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.StreetAddress, Address1Line1, score, StreetAddressScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.City, Address1City, score, CityScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.PhoneNumber, Telephone1, score, PhoneNumberScore);
        score = MatchScoring.IncrementScoreIfMatched(searchParams.ZipCode, Address1PostalCode, score, ZipScore);

        return score;
    }
}

public static class AccountEqualityComparer : IEqualityComparer<Account>
{
    public bool Equals(Account x, Account y)
    {
        // If both accounts are referencing the same object return true
        if (object.ReferenceEquals(x, y))
        {
            return true;
        }

        // If either object is null, return false
        if (object.ReferenceEquals(x, null) || object.ReferenceEquals(y, null))
        {
            return false;
        }

        return x.Id == y.Id;
    }

    public int GetHashCode(Account account)
    {
        if (object.ReferenceEquals(account, null))
        {
            return 0;
        }

        int hashAccountId = account.Id == null ? 0 : account.Id.GetHashCode();

        return hashAccountId;
    }
}
```

## **Changes Made**

- Separated data storage and business logic by introducing AccountEqualityComparer class.
- Refactored the GetHashCode method of the AccountEqualityComparer class to make it work for

This is a small adjustment from the recommended changes from my previous weeks submission, as it also provided a good example of separating data from behavior.

## **Impact of Changes**

The changes made to the project have led to the following improvements:

- The **`Account`** Data Structure is now focused on its data representation, and the **`AccountEqualityComparer`** object is focused on the behavior of comparing accounts, adhering to the Single Responsibility Principle.
- The **`AccountEqualityComparer`** class is now unaware of the inner structure of the Account data structure, adhering more closely to the Law of Demeter. 

These changes align more closely with best practices, avoiding Hybrid structures and making the code easier to maintain and extend over time.
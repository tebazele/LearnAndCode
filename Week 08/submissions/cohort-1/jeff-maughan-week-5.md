# **Week 05: Classes & Systems - Jeff Maughan**

## **Table of Contents**

- **[Example: Improving Class Organization](#example-1-improving-class-organization)**

## **Example: Improving Class Organization**

Before:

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

After refactoring:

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

**Explanation:**

In the initial example, the **`Account`** adapter/partial class adds multiple responsibilities to the Account class, including an object equality comparer. After refactoring, the responsibilities for comparing whether an object is equal to another object of that type are split out into a separate class with a single responsibility.


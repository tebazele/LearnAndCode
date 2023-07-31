The following is a snippet of code from a ClaimController class in the BCI legacy web API:
_____________________________________________________________________

//--- make sure the logged in user can actually access this claim

    var ohErmGeeUzerId = Int32.Parse(Request.Headers.GetValues("BCI-Impersonated-SubscriberId").FirstOrDefault());
    var linkedProvListo = _providersGateway.GetLinkedProviders(ohErmGeeUzerId);
    var claim = claimMapper.MapBciCommonClaimToClaim(technicalClaim, policy);
    var claimProviderId = claim.Physician.ProviderId;

    foreach (var thingy in linkedProvListo)
    {
        if ((thingy.ProviderId == claimProviderId))
        {
            return claim;
        }
    }
____________________________________________________________________

The following is an example of how better naming can make the same block of code appear easier to understand and more professional:
____________________________________________________________________

    var userId = Int32.Parse(Request.Headers.GetValues("BCI-Impersonated-SubscriberId").FirstOrDefault());
    var linkedProviderList = _providersGateway.GetLinkedProviders(userId);
    var claim = claimMapper.MapBciCommonClaimToClaim(technicalClaim, policy);
    var claimProviderId = claim.Physician.ProviderId;

    foreach (var provider in linkedProviderList)
    {
        if ((provider.ProviderId == claimProviderId))
        {
            return claim;
        }
    }
_____________________________________________________________________

Names like "thingy" are not descriptive at all, it is similar to calling every item in the list "object" or "element".
It might work in a small scope, but the same naming appears in multiple areas of the API. It becomes confusing trying to contextualize what is actually happening or what the variable actually represents.

"ohErmGeeUzerId" or "linkedProvListo" can see improvement as well. Sure, its cute and funny, but new developers like me don't get the joke. It lacks professionalism and adds a distracting layer of complexity when mentally sorting out the code's logic.
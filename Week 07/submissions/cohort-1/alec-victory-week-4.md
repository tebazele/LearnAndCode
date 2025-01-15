# **Week 4: Code Review - Alec Victory: ApiKey Security Filter Refactor Logic**

## **Table of Contents**

- **[Before Code Review](#before-code-review)**
- **[Feedback from Code Review](#feedback-from-code-review)**
- **[After Implementing Feedback](#after-implementing-feedback)**
- **[Code Review Impact](#code-review-impact)**

## **Before Code Review**

```cs
// Sample code before code review my work was refactoring lines 25/26 & 33-44
public class ApiKeyAuthenticationFilter extends OncePerRequestFilter {

protected void processAuthentication(Optional optionalToken, HttpServletRequest request) {
        Authentication authentication = authenticationManager.authenticate(new PreAuthenticatedAuthenticationToken(optionalToken, null));
        if (authentication == null || !authentication.isAuthenticated()) {
            throw new InternalAuthenticationServiceException("Unable to authenticate User for provided credentials");
        }
        AlpineAuthenticationToken newAuthenticationToken;
        SimpleGrantedAuthority simpleGrantedAuthority = new SimpleGrantedAuthority(AlpineRoles.API_KEY.name());
        UUID userUuid = getUuidFromHeader(request, ApiKeyAuthService.USER_UUID);
        UUID accountUuid = getUuidFromHeader(request, ApiKeyAuthService.ACCOUNT_UUID);

        if (SecurityContextHolder.getContext().getAuthentication() != null && SecurityContextHolder.getContext().getAuthentication().isAuthenticated()) {
            AlpineAuthenticationToken authenticationToken = (AlpineAuthenticationToken) SecurityContextHolder.getContext().getAuthentication();
            List grantedAuthorities = new ArrayList<>(SecurityContextHolder.getContext().getAuthentication().getAuthorities());
            grantedAuthorities.add(simpleGrantedAuthority);
            newAuthenticationToken = new AlpineAuthenticationToken(authenticationToken.getPrincipal(), null, grantedAuthorities);
        } else if (userUuid != null) {
            if (accountUuid != null){
                AlpineUser alpineUser = new AlpineUser(String.valueOf(optionalToken), userUuid, accountUuidValue);
                List grantedAuthorities = new ArrayList<>();
                grantedAuthorities.add(simpleGrantedAuthority);
                newAuthenticationToken = new AlpineAuthenticationToken(alpineUser, null, grantedAuthorities);
            } else {
                AlpineUser alpineUser = new AlpineUser(String.valueOf(optionalToken), userUuid);
                List grantedAuthorities = new ArrayList<>();
                grantedAuthorities.add(simpleGrantedAuthority);
                newAuthenticationToken = new AlpineAuthenticationToken(alpineUser, null, grantedAuthorities);
            }
        } else {
            List grantedAuthorities = new ArrayList<>();
            grantedAuthorities.add(simpleGrantedAuthority);
            AlpineUser alpineUser = new AlpineUser(JWTUtils.INTERNAL_USER);
            newAuthenticationToken = new AlpineAuthenticationToken(alpineUser, null, grantedAuthorities);
        }

        SecurityContextHolder.getContext().setAuthentication(newAuthenticationToken);
    }

}

```

## **Feedback from Code Review**

1. I noticed in my conditionals on line starting on line 34 you dont necessarily want validations nested within each other but I was unsure of how to refactor so I reached out to my mentor and this was his feedback
2. abstract a helper method to handle that conditional logic to improve readability

## **After Implementing Feedback**

```cs
// Sample code after implementing feedback from code review

else if (userUuid != null) {
newAuthenticationToken = getAlpineAuthenticationToken(optionalToken, simpleGrantedAuthority, userUuid, accountUuid);
} else {
List grantedAuthorities = new ArrayList<>();
grantedAuthorities.add(simpleGrantedAuthority);
AlpineUser alpineUser = new AlpineUser(JWTUtils.INTERNAL_USER);
newAuthenticationToken = new AlpineAuthenticationToken(alpineUser, null, grantedAuthorities);
}

SecurityContextHolder.getContext().setAuthentication(newAuthenticationToken);

    private AlpineAuthenticationToken getAlpineAuthenticationToken(Optional optionalToken, SimpleGrantedAuthority simpleGrantedAuthority, UUID userUuid, UUID accountUuid) {
        AlpineAuthenticationToken newAuthenticationToken;
        if (accountUuid.isPresent()) {
            accountUuidValue = accountUuid.get();
            AlpineUser alpineUser = new AlpineUser(String.valueOf(optionalToken), userUuid, accountUuidValue);
            List grantedAuthorities = new ArrayList<>();
            grantedAuthorities.add(simpleGrantedAuthority);
            newAuthenticationToken = new AlpineAuthenticationToken(alpineUser, null, grantedAuthorities);
        } else {
            AlpineUser alpineUser = new AlpineUser(String.valueOf(optionalToken), userUuid);
            List grantedAuthorities = new ArrayList<>();
            grantedAuthorities.add(simpleGrantedAuthority);
            newAuthenticationToken = new AlpineAuthenticationToken(alpineUser, null, grantedAuthorities);
        }

        return newAuthenticationToken;
}


```

## **Code Review Impact**

The code review process and the subsequent implementation of feedback have led to the following improvements in the code:

1. The validation logic was abstracted into a helper method createAlpineToken() to help readability within the other function.
2. The method now returns the generated authentication token depending on the validation logic provided by the services using this filter

3. ultimately this didn't change much because it got rejected in code review by the partner's senior engineers. Due to other factors in the domain the accountId is optional so we wouldn't need to validate it's existence and use a separate constructor to generate a token based on it's presence. This simplified the validation which didn't require a helper method to improve it's readability.

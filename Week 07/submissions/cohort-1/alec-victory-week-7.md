# **Week 7: Error Handling - Example**

for this chapter I've decided to provide code that I had written a couple months ago that got hammered in code review. I distinctly remember comments about my exception handling and thought it would be good to bring up.

## **Code I wrote a couple months ago**

```cs
@Service
public class JwtUtils{

public void setSecurityContextFromInternalTokenIgnoringExpiration(String token) throws JWTVerificationException {

DecodedJWT claims;

UUID userId = null;

Algorithm algorithm = Algorithm(secret);

JWTVerifier verifier = JWT.require(algorithm).build();

try {

claims = parseJWT(token);

userId = UUID.fromString(claims.getSubject());

} catch (IllegalArgumentException e) {
logger.error("This token can not be refreshed - userId is null", e);

SecurityContextHolder.clearContext();

throw new JWTVerificationException("This token can not be refreshed - userId is null");

}

Claim roles = claims.getClaims().get(ROLE_CLAIM);

Claim accountId = claims.getClaims().get(ACCOUNT_ID_CLAIM);

try {

verifier.verify(token);

} catch (TokenExpiredException e) {
logger.info("Token expired at " + claims.getExpiresAt() + " - starting refresh token");

} catch (JWTVerificationException e) {
logger.error("This token can not be refreshed", e);

SecurityContextHolder.clearContext();

throw new JWTVerificationException("This token can not be refreshed");

}

Collection<SimpleGrantedAuthority> authorities = new ArrayList<>();

if (!roles.asList(String.class).contains(AlpineRoles.INTERNAL.name())) {
logger.error("This token cannot be refreshed: this token is not internal");

SecurityContextHolder.clearContext();

throw new JWTVerificationException("This token cannot be refreshed: this token is not internal");

}

for (String role : roles.asList(String.class)) {

SimpleGrantedAuthority simpleGrantedAuthority = new SimpleGrantedAuthority(role);

authorities.add(simpleGrantedAuthority);
}

AlpineUser alpineUser = new AlpineUser(userId);

if (accountId != null) {

try {

alpineUser.setUserAccountId(UUID.fromString(accountId.asString()));

} catch (IllegalArgumentException e) {
logger.error("This token can not be refreshed: invalid format", e);

SecurityContextHolder.clearContext();

throw new JWTVerificationException("This token can not be refreshed: invalid format");
}

}

Authentication auth = new AlpineAuthenticationToken(alpineUser, null, authorities);
SecurityContextHolder.getContext().setAuthentication(auth);

}
}

```

```

## **What I learned**

All of this exception handling is being handled by the Spring library

This is the version that made it through code review and into production. It was a great learning experience with error handling because at the time I didn't have much experience in it which led to the brutal code review. I learned that when I was catching specific subclass exceptions being thrown by the verify() method. It is common practice to throw the super exception, that way whoever is consuming the parent method only has to throw 1 exception instead of multiples. I also made the mistake of throwing specific errors which was commented on. This exposes our error handling and should be avoided, instead throw a meaningful message and log the specific error being passed. In the code review I learned that providing context in exception messages and proper logging helps diagnose problems and tracks down the root cause of the issue. This is completely aligned with chapter 7 where uncle bob emphasizes on the importance of throwing and logging exceptions and errors.
```

# **Week 10: Unit Tests & Test-Driven Development**

This week's learning was nice because there were few new concepts for me, Markmonitor's seniors prioritize extensive unit testing and are very picky with how they want the tests written.

Markmonitor's code base for the most part has extensive unit testing. So there are very few instances where there is a method implemented in a utils or service class that doesn't have extensive testing. Instead I will show you some unit tests that I've written. In the tests you will see that they follow the anatomy of a test (3 phases) you will also see a success and expected failure testing done. I have provided an example of each even though the method that I had refactored required me to write 8 unit tests.

## **Table of Contents**

- **[Unit tests](#unit-tests)**

## **unit-tests**

```java

public class JWTUtilsTest extends TestFrameworkBase {

    @Test
    public void testCreateInternalTokenSuccess() {

        // **ARRANGE**
        UUID userId = UUID.randomUUID();
        UUID accountId = UUID.randomUUID();
        Collection<String> roles = new ArrayList<>();
        roles.add("INTERNAL");
        Collection<SimpleGrantedAuthority> authorities = new ArrayList<>();
        for (String role : roles) {
        SimpleGrantedAuthority simpleGrantedAuthority = new SimpleGrantedAuthority(role);
        authorities.add(simpleGrantedAuthority);
        }

        // **ACT**
        AlpineUser alpineUser = new AlpineUser(null, userId, accountId);
        Authentication auth = new AlpineAuthenticationToken(alpineUser, null, authorities);
        SecurityContextHolder.getContext().setAuthentication(auth);
        String generatedInternalToken = jwtUtils.generateInternalRoleToken();
        DecodedJWT parsed = JWT.decode(generatedInternalToken);

        // **ASSERT**
        Assert.assertNotNull(parsed);
        Assert.assertEquals(parsed.getSubject(), userId.toString());
        Collection claims = parsed.getClaims().get("roles").asList(String.class);
        Assert.assertEquals(claims.iterator().next(), "INTERNAL");
    }

    @Test
    public void testSetSecurityContextFromTokenIgnoringExpirationInvalidRoleFail() {

        // **ARRANGE**
        UUID userId = UUID.randomUUID();
        UUID accountId = UUID.randomUUID();
        Collection<String> roles = new ArrayList<>();
        roles.add("USER");

        // **ACT**
        // I created a helper class that handled generating a token with invalid data to have extensive failure tests written against which is why the "act" area looks thin compared to above
        String internalRoleToken = jwtUtilsTestHelper.generateExpiredTestToken(userId, accountId, roles);

        // **ASSERT**
        Assert.assertThrows(JWTVerificationException.class, () -> {
        jwtUtils.setSecurityContextFromInternalTokenIgnoringExpiration(internalRoleToken);
        });
        Assert.assertNull(SecurityContextUtils.getAuthenticatedUserId());
        Assert.assertNull(SecurityContextUtils.getAuthenticatedUserAccountId());
    }
}

```

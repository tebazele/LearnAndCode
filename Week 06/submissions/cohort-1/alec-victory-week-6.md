# **Week 6: Organizing Objects and Data Structures - Example**

I had trouble grasping this week's learning in context with my project. I spent a couple hours looking for an issue with data structure vs Objects and had trouble finding one, so I'm going to submit one that I believe works and should get feedback if it's incorrect. I havent had the time to go over this example with my mentor yet but I will submit my thoughts so I can get some feedback. From what I gathered from the learning in java, data structure is state and Object acts like a service and adds behavior.

in the example below I have the AlpineUser class that is setup as a data structure and passes data for authentication. The AlpineUser is passed the userId which is then validated in security context. An authentication token is then created based off the user's credentials (Id) and authorities (role). This looks good to me but I would appreciate feedback if there should be an interface between the alpine user and the authentication

```cs

public class AlpineUser {

private UUID userId;
private UUID userAccountId;
private String token;

public AlpineUser(String token) {
this.token = token;
}

public AlpineUser(UUID userId) {
this.userId = userId;
}

public AlpineUser(String token, UUID userId, UUID userAccountId) {
this(token);
this.userId = userId;
this.userAccountId = userAccountId;
}

public UUID getUserId() {
return userId;
}

public void setUserId(UUID userId) {
this.userId = userId;
}

public UUID getUserAccountId() {
return userAccountId;
}

public void setToken(String token) {
this.token = token;
}

public void setUserAccountId(UUID userAccountId) {
this.userAccountId = userAccountId;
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



```

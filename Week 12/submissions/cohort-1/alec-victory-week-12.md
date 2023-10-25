# **Week 12: Emergent Design**

In this week's writeup I will be coving refactoring and simplifying code.

## **Example: Refactoring and Simplifying Code**

Before:

```java
private boolean checkUserPermission(User user, List<String> permissions) {
    if (user != null) {
        if (user.getPermission() != null) {
            for (String permission : user.getPermissions()) {
                if (permission != null) {
                    if (permission.equals("CSM") && permissions.contains("CSM")) {
                        return true;
                    } else if (permission.equals("customer") && permissions.contains("customer")) {
                        return true;
                    } else if (permission.equals("internal") && permissions.contains("internal")) {
                        return true;
                    }
                }
            }
        }
    }
    return false;
}

```

After:

```java
private boolean checkUserPermission(User user, List<String> allowedPermissions) {
    if (user == null || user.getPermissions() == null) {
        return false;
    }

    for (String permission : user.getPermissions()) {
        if (allowedPermissions.contains(permission)) {
            return true;
        }
    }

    return false;
}
```

**Explanation:**

While writing unit tests I noticed there was duplicate code so I figured I could help remove that duplicate code by creating a helper method in the test class. When looking over the duplicate code I had realized this could be refactored and simplified to improve cleanliness and maintainability.

In this refactored version I've simplified the code by removing unnecessary nested conditional statements and reducing duplication. I also validated the user before iterating over the possible permissions checking if they exist.

# **Week 9: SOLID Principles**

## **Single Responsibility Principle**

**Before:**

```cs
public class AlpineCertUtils
{
    public static String getAlpineBasePath(){
        "logic in place to pull in a value from the system properties that is the baseURL"
    }

    //about 10 more get methods setting endpoints and basepaths

    public static AlpineCertContact getContactFromJson(){
        "instantiates the contact object and uses a java utils library method to parse the json value to the object type"
    }

    // about 10 more methods converting json to an object type

    public static HttpSendResponse createOrganization(AlpineCertOrganization org){
        "sends a post request to the organization endpoint passing in the org object with the api key for authentication"
    }

}
```

**After:**

```cs
public class AlpineOrganizationUtils
{
    public static HttpSendResponse createOrganization(AlpineCertOrganization org){
        "sends a post request to the organization endpoint passing in the org object with the api key for authentication"
    }
}

public class AlpineJsonConverter
{
   public static AlpineCertContact getContactFromJson(){
        "instantiates the contact object and uses a java utils library method to parse the json value to the object type"
    }
}

public class AlpineConfig
{
    public static String getAlpineBasePath(){
        "logic in place to pull in a value from the system properties that is the baseURL"
    }
}
```

## **Open Closed Principle**

**Before:**

```cs
class RegisteredUser {
    private String username;

    public RegisteredUser(String username) {
        this.username = username;
    }

    public void displayProfile() {
        System.out.println("Displaying profile of Registered User: " + username);
    }
}

class PremiumUser {
    private String premiumUsername;

    public PremiumUser(String premiumUsername) {
        this.premiumUsername = premiumUsername;
    }

    public void displayProfile() {
        System.out.println("Displaying profile of Premium User: " + premiumUsername);
    }
}

class Portal {
    void showUserProfile(Object user) {
        if (user instanceof RegisteredUser) {
            ((RegisteredUser) user).displayProfile();
        } else if (user instanceof PremiumUser) {
            ((PremiumUser) user).displayProfile();
        } else {
            throw new IllegalArgumentException("Unsupported user type");
        }
    }
}

public class Main {
    public static void main(String[] args) {
        Portal portal = new Portal();

        RegisteredUser registeredUser = new RegisteredUser("Alice");
        PremiumUser premiumUser = new PremiumUser("Bob");

        portal.showUserProfile(registeredUser);
        portal.showUserProfile(premiumUser);
    }
}

```

**After:**

```cs
interface PortalUser {
    void displayProfile();
}

class RegisteredUser implements PortalUser {
    private String username;

    public RegisteredUser(String username) {
        this.username = username;
    }

    @Override
    public void displayProfile() {
        System.out.println("Displaying profile of Registered User: " + username);
    }
}

class PremiumUser implements PortalUser {
    private String premiumUsername;

    public PremiumUser(String premiumUsername) {
        this.premiumUsername = premiumUsername;
    }

    @Override
    public void displayProfile() {
        System.out.println("Displaying profile of Premium User: " + premiumUsername);
    }
}

class Portal {
    void showUserProfile(PortalUser user) {
        user.displayProfile();
    }
}

public class Main {
    public static void main(String[] args) {
        Portal portal = new Portal();

        PortalUser registeredUser = new RegisteredUser("Alice");
        PortalUser premiumUser = new PremiumUser("Bob");

        portal.showUserProfile(registeredUser);
        portal.showUserProfile(premiumUser);
    }
}

```

## **Liskov Substitution Principle**

I had some issues finding LSP in the code base so I created my own.

**Before:**

```cs
class PortalUser {
    void login() {
        System.out.println("Portal user is logging in");
    }
}

class RegisteredUser extends PortalUser {
    void browseContent() {
        System.out.println("Registered user is browsing content");
    }

    @Override
    void login() {
        System.out.println("Registered user is logging in, but needs authenticated.");
    }
}

```

**After:**

```cs
class PortalUser {
    void login() {
        System.out.println("Portal user is logging in");
    }
}

class RegisteredUser extends PortalUser {
    void browseContent() {
        System.out.println("Registered user is browsing content");
    }
}

```

## **Interface Segregation Principle**

**Before:**

```cs
interface OrderProcess {
    void placeOrder();
    void cancelOrder();
}

class OnlineOrderProcess implements OrderProcess {
    @Override
    public void placeOrder() {
        System.out.println("Online order placed successfully.");
    }

    @Override
    public void cancelOrder() {
        System.out.println("Online order canceled successfully.");
    }
}

public class Main {
    public static void main(String[] args) {
        OrderProcess onlineOrderProcess = new OnlineOrderProcess();
        onlineOrderProcess.placeOrder();
        onlineOrderProcess.cancelOrder();
    }
}

```

**After:**

```cs
interface Order {
    void placeOrder();
}

interface CancellableOrder extends Order {
    void cancelOrder();
}

class OnlineOrderProcess implements CancellableOrder {
    @Override
    public void placeOrder() {
        System.out.println("Online order placed successfully.");
    }

    @Override
    public void cancelOrder() {
        System.out.println("Online order canceled successfully.");
    }
}

class InPersonOrderProcess implements Order {
    @Override
    public void placeOrder() {
        System.out.println("In-person order placed successfully.");
    }
}

public class Main {
    public static void main(String[] args) {
        CancellableOrder onlineOrderProcess = new OnlineOrderProcess();
        Order inPersonOrderProcess = new InPersonOrderProcess();
        onlineOrderProcess.placeOrder();
        onlineOrderProcess.cancelOrder();
        inPersonOrderProcess.placeOrder();
    }
}

```

## **Dependency Inversion Principle**

I could not find an instance or think of a psuedo example of this project where dependency inversion is violated. maybe we can cover this topic more in depth during the discussion.

## **SOLID Principles: Explanation of Examples**

### **Single Responsibility Principle (SRP)**

In the initial example, the **`AlpineCertUtils`** class has many responsibilities. After refactoring, I have separated a few of the responsibilities into three classes: **`AlpineOrganizationUtils`**, **`AlpineJsonConverter`**, and **`AlpineConfig`**. This refactoring follows the single responsibility principle and should improve the class' maintainability and readability.

### **Open/Closed Principle (OCP)**

in the PortalUser interface. The displayProfile method is directly implemented in each user class. The Portal class uses Object as the argument type and checks the user type using instanceof to call the appropriate displayProfile method. After the changes you can now add new user types by creating new classes that implement the PortalUser interface without modifying the existing code, adhering to the Open-Closed Principle.

### **Liskov Substitution Principle (LSP)**

In the example provided the registered user is overriding the super class login by adding an extra step. it behaves differently than expected from a PortalUser. by removing Override annotated methods we avoid causing modifications and we get the same login functionality expected in both the PortalUser and RegisteredUser

### **Interface Segregation Principle (ISP)**

The OrderProcess interface defines two methods: placeOrder() and cancelOrder(). the OnlineOrderProcess class implements this interface. this violates the Interface Segregation Principle because not all classes that implement OrderProcess may need both methods. By segregating the interfaces and implementing only the relevant one for each class. classes are now not forced to implement methods they don't use

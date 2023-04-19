# **Week 12: Emergent Design - Examples**

This README showcases examples related to the concept of emergent design, focusing on applying principles learned from Clean Code and other resources that can result in improvements to your codebase through continuous, iterative enhancements.

## **Table of Contents**

- **[Example 1: Refactoring and Simplifying Code](#example-1-refactoring-and-simplifying-code)**
- **[Example 2: Enhancing Code Maintainability through Iterations](#example-2-enhancing-code-maintainability-through-iterations)**
- **[Example 3: Continuous Improvement in System Design](#example-3-continuous-improvement-in-system-design)**

## **Example 1: Refactoring and Simplifying Code**

Before:

```cs
public class OrderProcessor
{
    public void ProcessOrders(List<Order> orders)
    {
        decimal totalPrice = 0;
        foreach (Order order in orders)
        {
            if (order.Status != OrderStatus.Canceled)
            {
                totalPrice += order.Price * order.Quantity;
            }
        }
        Console.WriteLine($"Total price: {totalPrice}");
    }
}

```

After:

```cs
public class OrderProcessor
{
    public void ProcessOrders(List<Order> orders)
    {
        decimal totalPrice = CalculateTotalPrice(orders);
        Console.WriteLine($"Total price: {totalPrice}");
    }

    private decimal CalculateTotalPrice(IEnumerable<Order> orders)
    {
        return orders
            .Where(order => order.Status != OrderStatus.Canceled)
            .Sum(order => order.Price * order.Quantity);
    }
}

```

**Explanation:**

In the initial example, the **`ProcessOrders`** method is responsible for both calculating the total price and displaying the result. After refactoring, the method is simplified by extracting the calculation logic into a separate **`CalculateTotalPrice`** method. This makes the code more readable and maintainable, and aligns better with the Single Responsibility Principle.

## **Example 2: Enhancing Code Maintainability through Iterations**

Before:

```cs
public class UserService
{
    public List<User> GetAllUsers()
    {
        // Retrieving all users from the database
    }

    public User GetUserById(int userId)
    {
        // Retrieving user by ID from the database
    }
}

```

After:

```cs
public interface IUserRepository
{
    List<User> GetAllUsers();
    User GetUserById(int userId);
}

public class UserRepository : IUserRepository
{
    public List<User> GetAllUsers()
    {
        // Retrieving all users from the database
    }

    public User GetUserById(int userId)
    {
        // Retrieving user by ID from the database
    }
}

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<User> GetAllUsers()
    {
        return _userRepository.GetAllUsers();
    }

    public User GetUserById(int userId)
    {
        return _userRepository.GetUserById(userId);
    }
}

```

**Explanation:**

In the initial example, the **`UserService`** class is responsible for both retrieving and processing user data. After refactoring, the responsibilities are separated into the **`UserService`** and **`UserRepository`** classes. The **`IUserRepository`** interface is introduced to decouple the components, allowing for easier testing and substitution of different repository implementations. This enhances the maintainability and extensibility of the code through iterative improvements.

## **Example 3: Continuous Improvement in System Design**

Before:

```lua
|---------------------|
|   Monolithic App    |
|---------------------|

```

After first refactoring iteration:

```lua
|------------------|    |------------------|    |------------------|
|  Web Application |<-->|  Business Logic  |<-->|  Data Access     |
|------------------|    |------------------|    |------------------|

```

After second refactoring iteration:

```lua
|------------------|    |------------------|    |------------------|    |-------------------|
|  Web Application |<-->|  Business Logic  |<-->|  Data Access     |<-->|  External Services|
|------------------|    |------------------|    |------------------|    |-------------------|

```

After third refactoring iteration:

```lua
|------------------|    |------------------|    |------------------|    |-------------------|    |------------------|
|  Web Application |<-->|  Business Logic  |<-->|  Data Access     |<-->|  External Services|<-->|  Message Queue   |
|------------------|    |------------------|    |------------------|    |-------------------|    |------------------|

```

**Explanation:**

In the initial example, the application is a monolithic app with all components bundled together. This design makes it harder to maintain and scale the system.

After the first refactoring iteration, the system is divided into three separate layers: the web application (presentation layer), the business logic (business layer), and the data access layer. This separation of concerns leads to better modularity, making it easier to maintain and evolve the system.

In the second refactoring iteration, the system is further enhanced by introducing an external services layer to handle third-party integrations. This improves the maintainability and scalability of the system, as the external services can be updated or replaced independently of the other components.

In the third refactoring iteration, a message queue is introduced to improve the system's responsiveness and resilience. This allows the components to communicate asynchronously, reducing the impact of slow or failing external services on the overall performance of the system.

These continuous improvements in system design showcase the benefits of emergent design, as the architecture evolves iteratively to address new requirements and challenges. This approach leads to a more maintainable, scalable, and resilient system.

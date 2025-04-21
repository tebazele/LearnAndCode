I pulled this example from Perplexity. I think that it demonstrates the concepts of classes violating the SRP and getting too large. 

```ts
class UserManager {
  private users: { id: number; name: string; email: string }[] = [];
  private logs: string[] = [];

  addUser(name: string, email: string): void {
    const id = this.users.length + 1;
    this.users.push({ id, name, email });
    this.log(`User added: ${name}`);
    this.sendWelcomeEmail(email);
  }

  removeUser(id: number): void {
    const index = this.users.findIndex((user) => user.id === id);
    if (index !== -1) {
      const removedUser = this.users.splice(index, 1)[0];
      this.log(`User removed: ${removedUser.name}`);
    } else {
      this.log(`Failed to remove user with ID: ${id}`);
    }
  }

  listUsers(): void {
    console.log("User List:");
    this.users.forEach((user) => console.log(`${user.id}: ${user.name} (${user.email})`));
  }

  getLogs(): void {
    console.log("Log History:");
    this.logs.forEach((log) => console.log(log));
  }

  authenticate(email: string): boolean {
    const userExists = this.users.some((user) => user.email === email);
    if (userExists) {
      this.log(`Authentication successful for email: ${email}`);
      return true;
    } else {
      this.log(`Authentication failed for email: ${email}`);
      return false;
    }
  }

  private sendWelcomeEmail(email: string): void {
    console.log(`Sending welcome email to ${email}...`);
    this.log(`Welcome email sent to ${email}`);
  }
}
``` 
The changes that I would make go as follows: 

```ts
interface Users {
    id: name;
    name: string;
    email: string
}

class AddUser {
  users: Users[];

  addUser(name: string, email: string): void {
    const id = this.users.length + 1;
    this.users.push({ id, name, email });
    this.log(`User added: ${name}`);
    this.sendWelcomeEmail(email);
  }
} 

class RemoveUsers {
    users: Users[];

    removeUser(id: number): void {
        const index = this.users.findIndex((user) => user.id === id);
        if (index !== -1) {
        const removedUser = this.users.splice(index, 1)[0];
        this.log(`User removed: ${removedUser.name}`);
        } else {
        this.log(`Failed to remove user with ID: ${id}`);
        }
    }
}

class ListUsers {
    users: Users[];

    listUsers(): void {
        console.log("User List:");
        this.users.forEach((user) => console.log(`${user.id}: ${user.name} (${user.email})`));
    }
}
  
class GetLogs {
    logs: string[];

    getLogs(): void {
        console.log("Log History:");
        this.logs.forEach((log) => console.log(log));
    }
}

class Authenticate {
    user: User[];

    authenticate(email: string): boolean {
        const userExists = this.users.some((user) => user.email === email);
        if (userExists) {
        this.log(`Authentication successful for email: ${email}`);
        return true;
        } else {
        this.log(`Authentication failed for email: ${email}`);
        return false;
        }
    }
}

class SendWelcomeEmail {
  private sendWelcomeEmail(email: string): void {
    console.log(`Sending welcome email to ${email}...`);
    this.log(`Welcome email sent to ${email}`);
  }
}
```

I think the biggest challenge for me was re-learning the syntax of classes. It has been a while since I last used one. React has switched over to functional programming for Typescript, so I haven't used a class in a while. 

In a learning group I am in with my team, we talk about system organization and something I have taken away from it is that if we choose to ignore the rules of cleaning it up and breaking it down, you end up with "god classes" that do everything. This results in really hard code to debug and change without breaking everything. 

In Time Tec has inspired me to have technical excellence in the point that I don't create something that is too large and unmaintainable. 


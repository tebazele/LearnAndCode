class UserList {
  #users = {};

  set(name, age, email) {
    // NOTE: This should be a User object if it grows beyond these three parameters.
    this.#users[name] = { name: name, age: age, email: email };
  }

  remove(name) {
    delete this.#users[name];
  }

  find(name) {
    return this.#users[name] || null;
  }

  // Allow us to iterate through the list of users with for...of
  *[Symbol.iterator]() {
    for(const value of Object.values(this.#users)) {
      yield value;
    }
  }
}

const users = new UserList();

users.set('John', 30, 'john@doe.com');
users.set('Jane', 25, 'jane@doe.com');
users.set('Bob', 35, 'bob@doe.com');

// Print data
for (const user of users) {
    console.log('Name: ' + user.name + ', Age: ' + user.age + ', Email: ' + user.email);
}

// Find a user
const jane = users.find('Jane');
if (jane != null) {
    console.log('Found user: ' + jane.name + ', Age: ' + jane.age + ', Email: ' + jane.email);
}

// Update a user
users.set('John', 31, 'john@doe.com');

class UserManager {

    users = [];

    addUser(name, age, email) {
        const user = {
            name,
            age,
            email
        };
        this.users.push(user);
    }

    findUserByName(name) {
        return this.users.find(user => user.name === name) || null;
    }

    updateUser(name, newAge, newEmail) {
        const user = this.findUserByName(name);
        if (user) {
            user.age = newAge;
            user.email = newEmail;
        }
    }

    deleteUser(name) {
        const userIndex = this.users.findIndex(user => user.name === name);
        if (userIndex !== -1) {
            this.users.splice(userIndex, 1);
        }
    }

    displayUsers() {
        this.users.forEach(user => {
            console.log(`Name: ${user.name}, Age: ${user.age}, Email: ${user.email}`);
        });
    }
}

const userManager = new UserManager();

userManager.addUser('Christian', 39, 'christianmcmullin@gmail.com');
userManager.addUser('Devon', 25, 'devonfaraday@gmail.com');
userManager.addUser('Lincoln', 35, 'lincolnquinn@gmail.com');

console.log('All users:');
userManager.displayUsers();

const foundUser = userManager.findUserByName('Devon');
if (foundUser) {
    console.log('\nFound user:', foundUser);
}

userManager.updateUser('Christian', 31, 'john@doe.com');

userManager.deleteUser("Lincoln");

console.log("\nUpdated users:");
userManager.displayUsers();

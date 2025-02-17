# Week 2 Assignment -- Meaningful names

### Analysis of Current Codebase
My current codebase doesn't have many naming issues as it was written following certain standards set by the CS department at my university. However, after reviewing it with Clean Code principles, I found a few areas where naming could be improved for better readability and maintainability.

### Changes made
1. Start Screen Boolean
Before:
`start_screen: bool`

After:
`is_start_screen_active: bool`

2. Player Death Boolean
Before:
`dead: bool`

After:
`is_player_dead: bool`

3. Enemy Vectors
Before:
```
// Enemy vectors for different maps
enemies1: Vec<Enemy>,
enemies2: Vec<Enemy>,
enemies3: Vec<Enemy>,
enemies4: Vec<Enemy>,
enemies5: Vec<Enemy>,
```

After:
`level_enemies: Vec<Vec<Enemy>>,  // A list of enemy lists, indexed by level`

### Impact of These Changes

1. Improved Readability: 
- The new names clearly express what each variable represents, making it easier for others (or future me) to understand the code at a glance.
- For example, `is_start_screen_active` explicitly states that it controls whether the start screen is currently displayed, instead of a vague start_screen boolean.
2. Better Maintainability:
- Using level_enemies instead of separate enemy lists (enemies1, enemies2, etc.) makes scaling the game easier.
- If additional levels are added, they can be dynamically managed within the single `Vec<Vec<Enemy>>` structure rather than requiring new variables for each level.
3. Consistent Naming Conventions:
- The new names follow a consistent pattern, such as using `is_` for boolean values (i.e. `is_player_dead`).
- This consistency helps make the codebase more intutive for myself and other future developers.
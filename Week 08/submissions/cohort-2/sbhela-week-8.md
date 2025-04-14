# Week 8 Assignment – Classes

### Changes Made
Consolidated Level State
Previously, each level had its own separate enemy vector (e.g. enemies1, enemies2...), and I was tracking levels with multiple booleans (level1, level2, etc). I’ve already started moving toward a more modular structure with a single enum for GameLevel.

This week, I took that a step further by grouping level-specific data into its own LevelState struct: Before:

```rust
enemies1: Vec<Enemy>,
enemies2: Vec<Enemy>,
enemies3: Vec<Enemy>,
enemies4: Vec<Enemy>,
enemies5: Vec<Enemy>,
```
After:

```rust
struct LevelState {
    enemies: Vec<Enemy>,
    stair_positions: Vec<(i32, i32)>,
    wall_positions: Vec<(i32, i32)>,
}

levels: Vec<LevelState>
```
Now, all level-specific state is contained in one object, which improves cohesion and makes future expansion easier.


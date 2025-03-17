# Week 4 Assignment – Function Naming & Optimization

## Key Refactoring Changes  

### 1. Improved Function Naming 
#### Before:
```rust
fn check_bounds(&self, pos: GridPosition) -> bool { ... }
```
#### After:
```rust
fn is_walkable_tile(&self, pos: GridPosition) -> bool { ... }
```
#### Reasoning:
The original name was vague. Now, it clearly states that it checks if a tile is walkable.


### 2. Refactored Level Transition Logic
#### Before:
```rust
fn check_stairs(&self, pos: GridPosition) -> bool { ... }
```
#### After:
```rust
fn is_on_stair_tile(&self, pos: GridPosition) -> bool { ... }
```
#### Reasoning:
Eliminated repetitive level checks, now dynamically checks the current level instead of hardcoding conditions.

## Summary:
The refactoring process significantly improved code readability, maintainability, and efficiency in my game. By renaming vague functions like check_bounds to is_walkable_tile and check_stairs to is_on_stair_tile, the code is now more self-explanatory.
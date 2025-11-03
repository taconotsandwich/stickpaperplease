# Touhou-Inspired Jet Fighter Game

A simple 2D shoot-em-up game featuring a jet fighter player battling a big monster boss.

## Game Overview

- **Player**: A jet fighter that shoots automatically and can be controlled with arrow keys or WASD
- **Boss**: A big monster that moves around and fires projectiles in burst patterns
- **Objective**: Defeat the boss without taking too much damage

## Scripts Overview

### Player
- **JetFighter.cs**: Controls the player character
  - Movement: Arrow keys or WASD to move in all directions
  - Auto-shooting: Fires bullets continuously upward
  - Health system: Takes damage from boss projectiles
  - Screen boundary: Constrained to game area

### Boss
- **BossMonster.cs**: Controls the boss enemy
  - Movement: Random movement pattern, changes direction every 3 seconds
  - Burst shooting: Fires projectiles in circular patterns
  - Health system: Takes damage from player bullets
  - Confined to upper portion of screen

### Projectiles
- **PlayerBullet.cs**: Player's projectiles
  - Deals damage to boss on collision
  - Auto-destroys after 10 seconds
  
- **BossProjectile.cs**: Boss's projectiles
  - Deals damage to player on collision
  - Auto-destroys after 10 seconds

### Managers
- **GameManager.cs**: Handles game state and win/lose conditions
- **UIManager.cs**: Displays player and boss health

## Setup Instructions

1. **Create Prefabs** for Player, Boss, Player Bullet, and Boss Projectile:
   - Use simple 2D shapes (sprites or circles)
   - Add Rigidbody2D (Body Type: Dynamic, Gravity Scale: 0)
   - Add BoxCollider2D (set as Trigger for projectiles)
   - Tag the player as "Player" and boss as "Boss"

2. **Configure the Scene**:
   - Create a 2D scene
   - Instantiate JetFighter, BossMonster in the scene
   - Create UI Canvas with TextMeshPro for health display
   - Create GameManager and UIManager GameObjects

3. **Set References**:
   - Assign bullet prefab to JetFighter's bulletPrefab field
   - Assign boss projectile prefab to BossMonster's bossProjectilePrefab field
   - Assign health text elements to UIManager

4. **Run the Game**:
   - Press Play to start
   - Use arrow keys to move and shoot
   - Destroy the boss to win!

## Controls

- **Arrow Keys** or **WASD**: Move the jet fighter
- **Automatic**: Firing happens continuously

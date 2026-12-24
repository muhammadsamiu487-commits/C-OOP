using System;
using System.Drawing;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Classes
{
    /// <summary>
    /// Represents an enemy spaceship that moves straight downward and fires fireballs.
    /// Inherits from GameObject and implements IDamageable.
    /// </summary>
    public class Enemy : GameObject, IDamageable
    {
        private int lives;
        private int screenWidth;
        private int screenHeight;
        private int topSpawnY;
        private int fireCooldownTicks;
        private readonly Random random;

        public int Lives
        {
            get { return lives; }
        }

        public bool IsAlive
        {
            get { return lives > 0; }
        }

        public Enemy(int startX, int startY, int width, int height, int speed,
                     int screenWidth, int screenHeight, int topSpawnY, Image sprite, Random random)
            : base(startX, startY, width, height, speed, sprite)
        {
            this.lives = 1;
            this.screenWidth = screenWidth;
            this.screenHeight = screenHeight;
            this.topSpawnY = topSpawnY;
            this.random = random;
            // Random initial delay before firing first fireball (40 to 120 ticks)
            this.fireCooldownTicks = random.Next(40, 120);
        }

        public void UpdateScreenBounds(int newWidth, int newHeight)
        {
            screenWidth = newWidth;
            screenHeight = newHeight;
        }

        /// <summary>
        /// Moves the enemy straight downward.
        /// If it passes the bottom of the screen without being destroyed,
        /// it re-enters from the top so the player can still destroy all enemies.
        /// </summary>
        public override void Update()
        {
            if (!IsActive)
            {
                return;
            }

            Y += Speed;

            if (Y > screenHeight)
            {
                Y = topSpawnY;
                int maxX = Math.Max(10, screenWidth - Width - 10);
                X = random.Next(10, maxX + 1);
            }

            if (fireCooldownTicks > 0)
            {
                fireCooldownTicks--;
            }
        }

        /// <summary>
        /// Returns true when the enemy is ready to fire a fireball, then resets its cooldown.
        /// </summary>
        public bool TryFire()
        {
            if (!IsActive || fireCooldownTicks > 0)
            {
                return false;
            }

            fireCooldownTicks = random.Next(75, 160);
            return true;
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || !IsAlive)
            {
                return;
            }

            lives -= amount;
            if (lives <= 0)
            {
                lives = 0;
                IsActive = false;
            }
        }
    }
}

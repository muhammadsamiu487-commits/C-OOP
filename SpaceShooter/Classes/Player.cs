using System.Drawing;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Classes
{
    /// <summary>
    /// Represents the player's spaceship.
    /// Inherits from GameObject and implements IDamageable.
    /// </summary>
    public class Player : GameObject, IDamageable
    {
        public const int MaxLives = 3;

        private int lives;
        private int screenWidth;
        private bool moveLeft;
        private bool moveRight;
        private int hitFlashTicks;

        public int Lives
        {
            get { return lives; }
        }

        public bool IsAlive
        {
            get { return lives > 0; }
        }

        public bool MoveLeft
        {
            get { return moveLeft; }
            set { moveLeft = value; }
        }

        public bool MoveRight
        {
            get { return moveRight; }
            set { moveRight = value; }
        }

        public Player(int startX, int startY, int width, int height, int speed, int screenWidth, Image sprite)
            : base(startX, startY, width, height, speed, sprite)
        {
            this.lives = MaxLives;
            this.screenWidth = screenWidth;
            this.moveLeft = false;
            this.moveRight = false;
            this.hitFlashTicks = 0;
        }

        public void UpdateScreenWidth(int newScreenWidth)
        {
            screenWidth = newScreenWidth;
            ClampToScreen();
        }

        /// <summary>
        /// Moves the player left or right while keeping the ship inside the window.
        /// </summary>
        public override void Update()
        {
            if (moveLeft)
            {
                X -= Speed;
            }

            if (moveRight)
            {
                X += Speed;
            }

            ClampToScreen();

            if (hitFlashTicks > 0)
            {
                hitFlashTicks--;
            }
        }

        private void ClampToScreen()
        {
            if (X < 0)
            {
                X = 0;
            }

            int maxRight = screenWidth - Width;
            if (maxRight >= 0 && X > maxRight)
            {
                X = maxRight;
            }
        }

        /// <summary>
        /// Reduces the player's lives safely without going below zero.
        /// </summary>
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
            else
            {
                // Brief visual flash when hit so the player notices damage
                hitFlashTicks = 10;
            }
        }

        public override void Draw(Graphics graphics)
        {
            // Blink briefly when recently hit
            if (hitFlashTicks > 0 && hitFlashTicks % 2 == 1)
            {
                return;
            }

            base.Draw(graphics);
        }
    }
}

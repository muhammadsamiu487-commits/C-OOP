using System.Drawing;

namespace SpaceShooter.Classes
{
    public enum BulletOwner
    {
        Player,
        Enemy
    }

    /// <summary>
    /// Represents both player bullets (moving upward) and enemy fireballs (moving downward).
    /// Demonstrates Polymorphism by overriding Update() for vertical projectile movement.
    /// </summary>
    public class Bullet : GameObject
    {
        private readonly BulletOwner owner;
        private int screenHeight;

        public BulletOwner Owner
        {
            get { return owner; }
        }

        public Bullet(int startX, int startY, int width, int height, int speed,
                      int screenHeight, BulletOwner owner, Image sprite)
            : base(startX, startY, width, height, speed, sprite)
        {
            this.owner = owner;
            this.screenHeight = screenHeight;
        }

        public void UpdateScreenHeight(int newScreenHeight)
        {
            screenHeight = newScreenHeight;
        }

        /// <summary>
        /// Player bullets travel straight upward; enemy fireballs travel straight downward.
        /// Deactivates the projectile once it leaves the screen.
        /// </summary>
        public override void Update()
        {
            if (!IsActive)
            {
                return;
            }

            if (owner == BulletOwner.Player)
            {
                Y -= Speed;
                if (Y + Height < 0)
                {
                    IsActive = false;
                }
            }
            else
            {
                Y += Speed;
                if (Y > screenHeight)
                {
                    IsActive = false;
                }
            }
        }
    }
}

using System.Drawing;

namespace SpaceShooter.Classes
{
    /// <summary>
    /// Abstract base class for all moving objects in the game (Player, Enemy, Bullet).
    /// Demonstrates Abstraction and Inheritance.
    /// </summary>
    public abstract class GameObject
    {
        // Encapsulated fields
        private int x;
        private int y;
        private int width;
        private int height;
        private int speed;
        private Image sprite;
        private bool isActive;

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        public int Width
        {
            get { return width; }
            protected set { width = value > 0 ? value : 1; }
        }

        public int Height
        {
            get { return height; }
            protected set { height = value > 0 ? value : 1; }
        }

        public int Speed
        {
            get { return speed; }
            protected set { speed = value; }
        }

        public Image Sprite
        {
            get { return sprite; }
            protected set { sprite = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }

        /// <summary>
        /// Collision rectangle used for hit detection.
        /// </summary>
        public Rectangle Bounds
        {
            get { return new Rectangle(x, y, width, height); }
        }

        protected GameObject(int x, int y, int width, int height, int speed, Image sprite)
        {
            this.x = x;
            this.y = y;
            this.width = width > 0 ? width : 1;
            this.height = height > 0 ? height : 1;
            this.speed = speed;
            this.sprite = sprite;
            this.isActive = true;
        }

        /// <summary>
        /// Updates the object's state each frame.
        /// Derived classes must implement their own movement behavior (Polymorphism).
        /// </summary>
        public abstract void Update();

        /// <summary>
        /// Draws the object sprite onto the screen.
        /// Can be overridden by derived classes if custom drawing is needed.
        /// </summary>
        public virtual void Draw(Graphics graphics)
        {
            if (isActive && sprite != null)
            {
                graphics.DrawImage(sprite, x, y, width, height);
            }
        }
    }
}

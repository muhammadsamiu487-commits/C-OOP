namespace SpaceShooter.Interfaces
{
    /// <summary>
    /// Represents any game object that can take damage and track remaining lives.
    /// Implemented by Player and Enemy.
    /// </summary>
    public interface IDamageable
    {
        int Lives { get; }
        bool IsAlive { get; }
        void TakeDamage(int amount);
    }
}

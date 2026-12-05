namespace CyberBotEscape.Core
{
    // Objects using this interface must have a method that takes damage
    public interface IDamageable
    {
        void TakeDamage(int amount);
    }
}

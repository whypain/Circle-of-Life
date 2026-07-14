using UnityEngine;

namespace Simulation
{
    public abstract class Creature : IHunger, IHealth
    {
    }

    public interface IHunger
    {
        public float FullHunger { get; }
        public float CurrHunger { get; }
        public void Eat(float amount);
        public void Starve(float amount);
    }

    public interface IHealth
    {
        public float MaxHealth { get; }
        public float CurrHealth { get; }
        public void TakeDamage(float amount);
        public void Heal(float amount);
    }
}
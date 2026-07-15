using UnityEngine;

namespace Simulation
{
    public abstract class Creature : IHunger, IHealth
    {
        public float FullHunger => throw new System.NotImplementedException();

        public float CurrHunger => throw new System.NotImplementedException();

        public float MaxHealth => throw new System.NotImplementedException();

        public float CurrHealth => throw new System.NotImplementedException();

        public void Eat(float amount)
        {
            throw new System.NotImplementedException();
        }

        public void Heal(float amount)
        {
            throw new System.NotImplementedException();
        }

        public void Starve(float amount)
        {
            throw new System.NotImplementedException();
        }

        public void TakeDamage(float amount)
        {
            throw new System.NotImplementedException();
        }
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
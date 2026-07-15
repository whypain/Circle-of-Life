using System;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

namespace Simulation
{
    public abstract class Creature : IHunger, IHealth
    {
        private Brain _brain;

        // Hunger
        public float FullHunger => _fullHunger;
        public float CurrHunger => _currHunger;
        private float _fullHunger;
        private float _currHunger;


        // Health
        public float MaxHealth => _maxHealth;
        public float CurrHealth => _currHealth;
        private float _maxHealth;
        private float _currHealth;
        

        protected virtual void OnInit() { }


        public Creature(float fullHunger, float maxHealth)
        {
            _fullHunger = fullHunger;
            _currHunger = fullHunger;

            _maxHealth = maxHealth;
            _currHealth = maxHealth;

            _brain = new Brain(this);

            OnInit();
        }

        public void Update()
        {
            Starve(Time.deltaTime);

            // Get current goal and plan
            Goal currentGoal = _brain.GetGoal();
            Plan currentPlan = _brain.GetPlan();

            // Execute the plan (not implemented in this example)
        }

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

    public class Brain
    {
        private Creature _creature;
        private Goal _currGoal;
        private Plan _currPlan;
        private CreatureUtilityAI _utilityAI;

        public Brain(Creature creature)
        {
            _creature = creature;
            _utilityAI = new CreatureUtilityAI(_creature);
        }

        public Goal GetGoal()
        {
            if (_currGoal == null || !_currGoal.Condition())
            {
                _currGoal = DetermineNewGoal();
            }
            return _currGoal;
        }

        public Plan GetPlan()
        {
            if (_currPlan == null)
            {
                _currPlan = DetermineNewPlan();
            }
            return _currPlan;
        }

        private Goal DetermineNewGoal()
        {
            return _utilityAI.GetGoal();
        }

        private Plan DetermineNewPlan()
        {
            // Implement logic to determine a new plan based on the current goal
            return new Plan();
        }
    }

    public class Goal
    {
        public Func<bool> Condition { get; private set; }

        public Goal(Func<bool> condition)
        {
            Condition = condition;
        }
    }

    public class Plan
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

    public class CreatureUtilityAI
    {
        private Creature _creature;

        public CreatureUtilityAI(Creature creature)
        {
            _creature = creature;
        }

        public Goal GetGoal()
        {
            if (_creature.CurrHunger < _creature.FullHunger * 0.5f)
            {
                return new Goal(() => _creature.CurrHunger < _creature.FullHunger * 0.5f); // Example: Eat goal
            }
            else if (_creature.CurrHealth < _creature.MaxHealth * 0.5f)
            {
                return new Goal(() => _creature.CurrHealth < _creature.MaxHealth * 0.5f); // Example: Heal goal
            }
            else
            {
                return new Goal(() => true); // Example: Wander goal
            }
        }
    }
}
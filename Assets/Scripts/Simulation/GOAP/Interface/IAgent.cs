using UnityEditor.Animations;
using UnityEngine;

namespace Simulation.GOAP
{
    public interface IAgent
    {
        Transform transform { get; }
        AnimatorController animControl { get; }
    }
}
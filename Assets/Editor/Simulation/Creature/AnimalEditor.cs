using UnityEditor;
using Simulation.Creature;
using UnityEngine;

namespace Editor.Simulation.Creature
{
    [CustomEditor(typeof(Animal))]
    public class AnimalEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("World States", EditorStyles.largeLabel);

            Animal animal = (Animal)target;
            if (animal.WorldStates == null)
            {
                EditorGUILayout.LabelField("WorldStates is null.");
                return;
            }

            if (animal.WorldStates.AllStates.Count == 0)
            {
                EditorGUILayout.LabelField("No WorldStates found.");
                return;
            }

            foreach (var state in animal.WorldStates.AllStates)
            {
                EditorGUILayout.LabelField($"{state.Name}: {state.Evaluate()}");
            }

            EditorGUILayout.Space();
            if (animal.CurrGoal != null)
            {
                EditorGUILayout.LabelField($"Current Goal: {animal.CurrGoal.Name}", EditorStyles.largeLabel);
                foreach (var action in animal.ActionPlan)
                {
                    if (action == animal.CurrAction)
                    {
                        EditorGUILayout.LabelField($"{action.Name} (Current Action)", EditorStyles.boldLabel);
                    }
                    else
                    {
                        EditorGUILayout.LabelField(action.Name);
                    }
                }
            }
            else
            {
                EditorGUILayout.LabelField("No current goal.", EditorStyles.largeLabel);
            }
        }
    }
}
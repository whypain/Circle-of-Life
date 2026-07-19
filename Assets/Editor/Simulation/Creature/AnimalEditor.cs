using UnityEditor;
using Simulation.Creature;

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
            if (animal.CurrGoal != null && animal.ActionPlan != null && animal.CurrAction != null)
            {
                EditorGUILayout.LabelField($"Current Goal: {animal.CurrGoal.Name} ({animal.ActionPlan.Count + 1} actions remaining)", EditorStyles.largeLabel);
                EditorGUILayout.LabelField($"{animal.CurrAction.Name} (Current Action)", EditorStyles.boldLabel);
                foreach (var action in animal.ActionPlan)
                {
                    EditorGUILayout.LabelField(action.Name);
                }
            }
            else
            {
                EditorGUILayout.LabelField("No current goal.", EditorStyles.largeLabel);
            }
        }
    }
}
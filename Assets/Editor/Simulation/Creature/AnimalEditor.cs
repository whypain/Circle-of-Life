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
            EditorGUILayout.LabelField("World States", EditorStyles.boldLabel);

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
        }
    }
}
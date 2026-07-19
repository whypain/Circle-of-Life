using UnityEditor;
using Simulation.Creature;

namespace Editor.Simulation.Creature
{
    [CustomEditor(typeof(SimulatorMono))]
    public class SimulatorEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            SimulatorMono simulatorMono = (SimulatorMono)target;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Last Update Duration: {simulatorMono.UpdateDurationMS:F2} ms", EditorStyles.largeLabel);
        }
    }
}
using UnityEditor;
using UnityEngine;

namespace BuildInfo.Editor
{
    [CustomEditor(typeof(BuildInfoData))]
    public class BuildInfoDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            GUI.enabled = false;
            DrawDefaultInspector();
            GUI.enabled = true;
        }
    }
}

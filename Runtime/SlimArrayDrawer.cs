#if UNITY_EDITOR && UNITY_6000_0_OR_NEWER
using UnityEditor;
#endif
using UnityEngine;

namespace MadCat.MadAttributes
{
    public class SlimArrayAttribute : PropertyAttribute
    {
        public bool removeLabel { get; }

        public SlimArrayAttribute(bool label = true)
#if UNITY_6000_0_OR_NEWER
            : base(true)
#endif
        {
            removeLabel = !label;
        }
    }

#if UNITY_EDITOR && UNITY_6000_0_OR_NEWER
    [CustomPropertyDrawer(typeof(SlimArrayAttribute))]
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public partial class SlimArrayDrawer : PropertyDrawer
    {
        static GUIStyle buttonStyle;

        static GUIStyle ButtonStyle
        {
            get
            {
                if (buttonStyle == null)
                {
                    buttonStyle = new GUIStyle(EditorStyles.miniButton)
                    {
                        fontSize = 8,
                        alignment = TextAnchor.MiddleCenter,
                        padding = new RectOffset(0, 0, 0, 0),
                        margin = new RectOffset(0, 0, 0, 0),
                        contentOffset = Vector2.zero
                    };
                }
                return buttonStyle;
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!IsSlim(property))
            {
                return EditorGUI.GetPropertyHeight(property, label, true);
            }
            if (property.arraySize <= 0)
            {
                return EditorGUIUtility.singleLineHeight;
            }
            return EditorGUI.GetPropertyHeight(property.GetArrayElementAtIndex(0), true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsSlim(property))
            {
                DrawSlim(position, property, label, ((SlimArrayAttribute)attribute).removeLabel);
                return;
            }
            EditorGUI.PropertyField(position, property, label, true);
        }

        static bool IsSlim(SerializedProperty property)
        {
            if (!property.isArray)
            {
                return false;
            }
            var targets = property.serializedObject.targetObjects;
            if (targets.Length <= 1)
            {
                return property.arraySize <= 1;
            }
            var path = property.propertyPath;
            for (var i = 0; i < targets.Length; i++)
            {
                if (targets[i] == null)
                {
                    continue;
                }
                var serializedObject = new SerializedObject(targets[i]);
                try
                {
                    var array = serializedObject.FindProperty(path);
                    if (array == null || array.arraySize > 1)
                    {
                        return false;
                    }
                }
                finally
                {
                    serializedObject.Dispose();
                }
            }
            return true;
        }

        static void DrawSlim(Rect position, SerializedProperty property, GUIContent label, bool removeLabel)
        {
            EditorGUI.BeginProperty(position, label, property);
            if (!removeLabel)
            {
                position = EditorGUI.PrefixLabel(position, label);
            }
            var indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            var buttonWidth = EditorGUIUtility.singleLineHeight;
            var spacing = EditorGUIUtility.standardVerticalSpacing;
            var removeRect = new Rect(position.xMax - buttonWidth, position.y, buttonWidth, EditorGUIUtility.singleLineHeight);
            var addRect = new Rect(removeRect.x - spacing - buttonWidth, position.y, buttonWidth, EditorGUIUtility.singleLineHeight);
            var fieldRect = new Rect(position.x, position.y, Mathf.Max(0f, addRect.x - spacing - position.x), position.height);
            if (GUI.Button(addRect, "+", ButtonStyle))
            {
                if (property.arraySize <= 0)
                {
                    property.arraySize = 1;
                }
                else
                {
                    property.arraySize = 2;
                    property.isExpanded = true;
                }
            }
            EditorGUI.BeginDisabledGroup(property.arraySize <= 0);
            if (GUI.Button(removeRect, "-", ButtonStyle) && property.arraySize > 0)
            {
                property.arraySize = 0;
            }
            EditorGUI.EndDisabledGroup();
            if (property.arraySize <= 0)
            {
                EditorGUI.LabelField(fieldRect, "<empty>");
            }
            else
            {
                EditorGUI.PropertyField(fieldRect, property.GetArrayElementAtIndex(0), GUIContent.none, true);
            }
            EditorGUI.indentLevel = indent;
            EditorGUI.EndProperty();
        }
    }
#endif
}

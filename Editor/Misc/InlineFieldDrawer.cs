using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameDevKit.Editor
{
    /// <summary>
    /// Base class for drawing a class as a single inlined field in the inspector.
    /// <br/>Register a drawer by deriving this class with a <see cref="CustomPropertyDrawer"/> attribute.
    /// <br/>Mark the field to inline with <see cref="InlineFieldAttribute"/>.
    /// </summary>
    public abstract class InlineFieldDrawer : PropertyDrawer
    {
        // Null until resolved, empty when no marked field exists.
        private string _fieldName;

        private static float HelpBoxHeight => EditorGUIUtility.singleLineHeight * 2f;

        private SerializedProperty GetFieldProperty(SerializedProperty property)
        {
            if (_fieldName == null)
            {
                _fieldName = string.Empty;

                var type = fieldInfo.FieldType;
                if (type.IsArray)
                {
                    type = type.GetElementType();
                }
                else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
                {
                    type = type.GetGenericArguments()[0];
                }

                // GetFields doesn't return private fields of base types, so each type in the hierarchy needs to be searched once.
                // DeclaredOnly ensures only fields declared at the current level are returned so that base type fields are not included multiple times.
                const BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                while (type != null && _fieldName.Length == 0)
                {
                    foreach (var field in type.GetFields(FieldFlags))
                    {
                        if (!field.IsDefined(typeof(InlineFieldAttribute), false)) { continue; }

                        _fieldName = field.Name;
                        break;
                    }

                    type = type.BaseType;
                }
            }

            return _fieldName.Length == 0 ? null : property.FindPropertyRelative(_fieldName);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var fieldProperty = GetFieldProperty(property);
            if (fieldProperty != null)
            {
                EditorGUI.PropertyField(position, fieldProperty, label);
                return;
            }

            // Drawing the property itself would call this drawer again, so the default foldout and children are drawn by hand.
            var rect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            property.isExpanded = EditorGUI.Foldout(rect, property.isExpanded, label, true);
            if (!property.isExpanded) { return; }

            EditorGUI.indentLevel++;
            rect.y = rect.yMax + EditorGUIUtility.standardVerticalSpacing;
            rect.height = HelpBoxHeight;
            EditorGUI.HelpBox(EditorGUI.IndentedRect(rect), GetMissingFieldMessage(), MessageType.Warning);

            var child = property.Copy();
            var end = property.GetEndProperty();
            var enterChildren = true;
            while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
            {
                enterChildren = false;
                rect.y = rect.yMax + EditorGUIUtility.standardVerticalSpacing;
                rect.height = EditorGUI.GetPropertyHeight(child, true);
                EditorGUI.PropertyField(rect, child, true);
            }

            EditorGUI.indentLevel--;
        }

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var fieldProperty = GetFieldProperty(property);
            var tooltip = fieldInfo.GetCustomAttribute<TooltipAttribute>()?.tooltip;
            if (fieldProperty == null)
            {
                // A PropertyField for the property itself would create this drawer again, so the default foldout and children are built by hand.
                var foldout = new Foldout { text = property.displayName, tooltip = tooltip };
                foldout.BindProperty(property);
                foldout.Add(new HelpBox(GetMissingFieldMessage(), HelpBoxMessageType.Warning));

                var child = property.Copy();
                var end = property.GetEndProperty();
                var enterChildren = true;
                while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
                {
                    enterChildren = false;
                    foldout.Add(new PropertyField(child));
                }

                return foldout;
            }

            return new PropertyField(fieldProperty, property.displayName) { tooltip = tooltip };
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var fieldProperty = GetFieldProperty(property);
            if (fieldProperty != null) { return EditorGUI.GetPropertyHeight(fieldProperty, label, true); }

            var height = EditorGUIUtility.singleLineHeight;
            if (!property.isExpanded) { return height; }

            height += EditorGUIUtility.standardVerticalSpacing + HelpBoxHeight;

            var child = property.Copy();
            var end = property.GetEndProperty();
            var enterChildren = true;
            while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
            {
                enterChildren = false;
                height += EditorGUIUtility.standardVerticalSpacing + EditorGUI.GetPropertyHeight(child, true);
            }

            return height;
        }

        private string GetMissingFieldMessage()
        {
            var drawerName = GetType().Name;
            var className = fieldInfo.FieldType.Name;
            var msg = $"{drawerName} (InlineFieldDrawer) is registered for {className}, but no field with {nameof(InlineFieldAttribute)} is found on {className}. Drawing the default inspector instead.";
            return msg;
        }
    }
}
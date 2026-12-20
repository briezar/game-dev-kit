using UnityEditor;

namespace GameDevKit.Editor
{
    [CustomPropertyDrawer(typeof(SerializableShaderProperty), true)]
    public class SerializableShaderPropertyDrawer : InlineFieldDrawer { }
}
using GameDevKit.Collections;
using UnityEditor;

namespace GameDevKit.Editor.Collections
{
    [CustomPropertyDrawer(typeof(LookupList<,>), true)]
    public class LookupListDrawer : InlineFieldDrawer { }
}
using UnityEditor;

namespace GameDevKit.Editor
{
    [CustomPropertyDrawer(typeof(ObservableInt))]
    [CustomPropertyDrawer(typeof(ObservableFloat))]
    public class ObservableNumberDrawer : InlineFieldDrawer { }
}
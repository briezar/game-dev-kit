using System;

namespace GameDevKit
{
    /// <summary> Marks the field for InlineFieldDrawer to draw in the inspector. A class must have exactly one marked field. </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class InlineFieldAttribute : Attribute { }
}
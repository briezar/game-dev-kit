using System;
using UnityEngine;
using GameDevKit.NewtonsoftJson.Converters;
using Newtonsoft.Json;

namespace GameDevKit
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public struct Pose3D : IEquatable<Pose3D>
    {
        [JsonProperty("position")]
        [JsonConverter(typeof(Vector3Converter))]
        public Vector3 position;

        [JsonProperty("rotation")]
        [JsonConverter(typeof(QuaternionConverter))]
        public Quaternion rotation;

        public static readonly Pose3D identity = new(Vector3.zero, Quaternion.identity);

        public Pose3D(GameObject gameObject) : this(gameObject.transform) { }
        public Pose3D(Transform transform) : this(transform.position, transform.rotation) { }
        public Pose3D(Vector3 position) : this(position, Quaternion.identity) { }
        public Pose3D(Vector3 position, Vector3 eulerAngles) : this(position, Quaternion.Euler(eulerAngles)) { }
        public Pose3D(Vector3 position, Quaternion rotation) => (this.position, this.rotation) = (position, rotation);

        public readonly void ApplyTo(GameObject gameObject) => ApplyTo(gameObject.transform);
        public readonly void ApplyTo(Transform transform) => transform.SetPositionAndRotation(position, rotation);

        public readonly void ApplyLocalTo(GameObject gameObject) => ApplyLocalTo(gameObject.transform);
        public readonly void ApplyLocalTo(Transform transform) => transform.SetLocalPositionAndRotation(position, rotation);

        public readonly bool Equals(Pose3D other) => position.Equals(other.position) && rotation.Equals(other.rotation);
        public override readonly bool Equals(object obj) => obj is Pose3D other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(position, rotation);
        public override readonly string ToString() => $"Position: {position}, Rotation: {rotation}";

        public static bool operator ==(Pose3D a, Pose3D b) => a.position == b.position && a.rotation.Equals(b.rotation); // copies UnityEngine.Pose equality behavior
        public static bool operator !=(Pose3D a, Pose3D b) => !(a == b);
    }
}
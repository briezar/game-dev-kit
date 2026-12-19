using System;
using Newtonsoft.Json;
using UnityEngine;

namespace GameDevKit.NewtonsoftJson.Converters
{
    public sealed class Vector2Converter : JsonConverter<Vector2>
    {
        public override void WriteJson(JsonWriter writer, Vector2 value, JsonSerializer serializer) => writer.WriteArray2(value.x, value.y);

        public override Vector2 ReadJson(JsonReader reader, Type objectType, Vector2 existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var (x, y) = reader.ReadArray2();
            return new Vector2(x, y);
        }
    }

    public sealed class Vector3Converter : JsonConverter<Vector3>
    {
        public override void WriteJson(JsonWriter writer, Vector3 value, JsonSerializer serializer) => writer.WriteArray3(value.x, value.y, value.z);

        public override Vector3 ReadJson(JsonReader reader, Type objectType, Vector3 existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var (x, y, z) = reader.ReadArray3();
            return new Vector3(x, y, z);
        }
    }

    public sealed class QuaternionConverter : JsonConverter<Quaternion>
    {
        public override void WriteJson(JsonWriter writer, Quaternion value, JsonSerializer serializer) => writer.WriteArray4(value.x, value.y, value.z, value.w);

        public override Quaternion ReadJson(JsonReader reader, Type objectType, Quaternion existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var (x, y, z, w) = reader.ReadArray4();
            return new Quaternion(x, y, z, w);
        }
    }
}
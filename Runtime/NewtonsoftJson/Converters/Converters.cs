using System;
using Newtonsoft.Json;
using UnityEngine;

namespace GameDevKit.NewtonsoftJson.Converters
{
    public sealed class Vector3Converter : JsonConverter<Vector3>
    {
        public override void WriteJson(JsonWriter writer, Vector3 value, JsonSerializer serializer)
        {
            writer.WriteStartArray();
            writer.WriteValue(value.x);
            writer.WriteValue(value.y);
            writer.WriteValue(value.z);
            writer.WriteEndArray();
        }

        public override Vector3 ReadJson(JsonReader reader, Type objectType, Vector3 existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var x = (float)reader.ReadAsDouble().Value;
            var y = (float)reader.ReadAsDouble().Value;
            var z = (float)reader.ReadAsDouble().Value;
            reader.Read(); // end array
            return new Vector3(x, y, z);
        }
    }
}
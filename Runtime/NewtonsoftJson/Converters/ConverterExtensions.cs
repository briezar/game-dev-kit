using Newtonsoft.Json;

namespace GameDevKit.NewtonsoftJson.Converters
{
    public static class ConverterExtensions
    {
        public static void WriteArray2(this JsonWriter writer, float v1, float v2)
        {
            writer.WriteStartArray();
            writer.WriteValue(v1);
            writer.WriteValue(v2);
            writer.WriteEndArray();
        }
        public static void WriteArray3(this JsonWriter writer, float v1, float v2, float v3)
        {
            writer.WriteStartArray();
            writer.WriteValue(v1);
            writer.WriteValue(v2);
            writer.WriteValue(v3);
            writer.WriteEndArray();
        }
        public static void WriteArray4(this JsonWriter writer, float v1, float v2, float v3, float v4)
        {
            writer.WriteStartArray();
            writer.WriteValue(v1);
            writer.WriteValue(v2);
            writer.WriteValue(v3);
            writer.WriteValue(v4);
            writer.WriteEndArray();
        }

        public static (float v1, float v2) ReadArray2(this JsonReader reader)
        {
            var value = (reader.ReadAsFloatValue(), reader.ReadAsFloatValue());
            reader.Read();
            return value;
        }
        public static (float v1, float v2, float v3) ReadArray3(this JsonReader reader)
        {
            var value = (reader.ReadAsFloatValue(), reader.ReadAsFloatValue(), reader.ReadAsFloatValue());
            reader.Read();
            return value;
        }
        public static (float v1, float v2, float v3, float v4) ReadArray4(this JsonReader reader)
        {
            var value = (reader.ReadAsFloatValue(), reader.ReadAsFloatValue(), reader.ReadAsFloatValue(), reader.ReadAsFloatValue());
            reader.Read();
            return value;
        }

        public static float? ReadAsFloat(this JsonReader reader) => (float?)reader.ReadAsDouble();
        public static float ReadAsFloatValue(this JsonReader reader) => (float)reader.ReadAsDouble().GetValueOrDefault();
    }
}
using GameDevKit.NewtonsoftJson;
using Newtonsoft.Json;

namespace GameDevKit.DataPersistence
{
    public class NewtonsoftSerializationStrategy : SerializationStrategy
    {
        private readonly LowAllocSerializer _serializer;

        public NewtonsoftSerializationStrategy(JsonSerializerSettings serializerSettings = null) => _serializer = serializerSettings == null ? LowAllocSerializer.Default : new(serializerSettings);
        public NewtonsoftSerializationStrategy(LowAllocSerializer serializer) => _serializer = serializer;

        public override string Serialize(object value) => _serializer.Serialize(value);
        public override T Deserialize<T>(string value) => _serializer.Deserialize<T>(value);
    }
}
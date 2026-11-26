using System;
using System.Buffers;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace GameDevKit.NewtonsoftJson
{
    /// <summary>
    /// Newtonsoft serializer that reuses its writer, builder and write buffers to reduce serialization allocations.
    /// <br/>Thread-safe if the supplied converters, resolvers, error handler and trace writer are thread-safe.
    /// </summary>
    public sealed class LowAllocSerializer
    {
        /// <summary>
        /// Shared instance with no custom settings unless replaced.
        /// Assign a configured instance once at startup, before other threads use it.
        /// </summary>
        public static LowAllocSerializer Default { get; set; } = new();

        private const int MaxStringBuilderCapacity = 1024 * 1024; // chars

        private sealed class CharArrayPool : IArrayPool<char>
        {
            public static readonly CharArrayPool Instance = new();

            public char[] Rent(int minimumLength) => ArrayPool<char>.Shared.Rent(minimumLength);
            public void Return(char[] array) => ArrayPool<char>.Shared.Return(array);
        }

        private sealed class WriterContext
        {
            public readonly StringBuilder Builder = new(1024);
            public readonly JsonTextWriter Writer;
            public bool InUse;

            public WriterContext()
            {
                Writer = new JsonTextWriter(new StringWriter(Builder, CultureInfo.InvariantCulture))
                {
                    CloseOutput = false,
                    ArrayPool = CharArrayPool.Instance
                };
            }
        }

        [ThreadStatic] private static WriterContext _writerContext;

        private readonly JsonSerializer _compactSerializer;
        private readonly JsonSerializer _indentedSerializer;
        private readonly Formatting _defaultFormatting;

        public LowAllocSerializer(JsonSerializerSettings serializerSettings = null)
        {
            // serializerSettings.Formatting returns None when unset, which can ignore JsonConvert.DefaultSettings.
            // This line merges the provided settings with the default settings to determine the default formatting.
            _defaultFormatting = JsonSerializer.CreateDefault(serializerSettings).Formatting;

            _compactSerializer = CreateSerializer(serializerSettings, Formatting.None);
            _indentedSerializer = CreateSerializer(serializerSettings, Formatting.Indented);
        }

        /// <summary> Serializes the value. A null <paramref name="formatting"/> uses the formatting from the instance's settings. </summary>
        public string Serialize(object value, Formatting? formatting = null)
        {
            var context = _writerContext ??= new WriterContext();
            var shared = !context.InUse;
            if (!shared)
            {
                context = new WriterContext();
            }

            context.InUse = true;

            try
            {
                var serializer = (formatting ?? _defaultFormatting) is Formatting.Indented ? _indentedSerializer : _compactSerializer;
                context.Builder.Clear();
                serializer.Serialize(context.Writer, value);
                return context.Builder.ToString();
            }
            catch
            {
                if (shared)
                {
                    _writerContext = null;
                }

                throw;
            }
            finally
            {
                context.InUse = false;
                if (shared && context.Builder.Capacity > MaxStringBuilderCapacity)
                {
                    _writerContext = null;
                }
            }
        }

        /// <summary> Deserializes the JSON string. A null string returns the default value. </summary>
        public T Deserialize<T>(string value)
        {
            if (value == null) { return default; }

            using var stringReader = new StringReader(value);
            using var reader = new JsonTextReader(stringReader) { ArrayPool = CharArrayPool.Instance };
            return _compactSerializer.Deserialize<T>(reader);
        }

        private static JsonSerializer CreateSerializer(JsonSerializerSettings settings, Formatting formatting)
        {
            var serializer = JsonSerializer.CreateDefault(settings);
            serializer.CheckAdditionalContent = true;
            serializer.Formatting = formatting;
            return serializer;
        }
    }
}
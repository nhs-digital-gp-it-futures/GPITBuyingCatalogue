using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace NHSD.GPIT.BuyingCatalogue.Framework.Serialization
{
    public static class JsonDeserializer
    {
        private static readonly JsonSerializerOptions DefaultOptions = new() { PropertyNameCaseInsensitive = true };
        private static readonly ConditionalWeakTable<ReferenceHandler, Lazy<JsonSerializerOptions>> OptionsByReferenceHandler = [];

        public static T Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, DefaultOptions);
        }

        public static T Deserialize<T>(string json, ReferenceHandler referenceHandler)
        {
            return JsonSerializer.Deserialize<T>(json, GetSerializerOptions(referenceHandler));
        }

        private static JsonSerializerOptions GetSerializerOptions(ReferenceHandler referenceHandler)
        {
            if (referenceHandler is null)
            {
                return DefaultOptions;
            }

            return OptionsByReferenceHandler.GetValue(
                referenceHandler,
                static handler => new Lazy<JsonSerializerOptions>(
                    () => new JsonSerializerOptions
                    {
                        ReferenceHandler = handler,
                        PropertyNameCaseInsensitive = true,
                    },
                    LazyThreadSafetyMode.ExecutionAndPublication)).Value;
        }
    }
}

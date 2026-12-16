using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using NHSD.GPIT.BuyingCatalogue.Framework.Serialization;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.Framework.UnitTests.Serialization
{
    public sealed class JsonDeserializerTests
    {
        [Fact]
        public void Deserialize_CaseInsensitivePropertyNames_DeserializesValues()
        {
            const string json = "{\"NAME\":\"A name\",\"count\":3}";

            var result = JsonDeserializer.Deserialize<ExampleModel>(json);

            result.Name.Should().Be("A name");
            result.Count.Should().Be(3);
        }

        [Fact]
        public void Deserialize_NestedJson_DeserializesNestedValues()
        {
            const string json = "{\"Name\":\"Parent\",\"Child\":{\"Name\":\"Child\"}}";

            var result = JsonDeserializer.Deserialize<ExampleModel>(json);

            result.Name.Should().Be("Parent");
            result.Child.Name.Should().Be("Child");
        }

        [Fact]
        public void Deserialize_NullJsonValue_ReturnsNull()
        {
            var result = JsonDeserializer.Deserialize<ExampleModel>("null");

            result.Should().BeNull();
        }

        [Fact]
        public void Deserialize_InvalidJson_ThrowsJsonException()
        {
            var act = () => JsonDeserializer.Deserialize<ExampleModel>("{invalid json}");

            act.Should().Throw<JsonException>();
        }

        [Fact]
        public void DeserializeWithReferenceHandler_CaseInsensitivePropertyNames_DeserializesValues()
        {
            const string json = "{\"NAME\":\"A name\",\"count\":3}";

            var result = JsonDeserializer.Deserialize<ExampleModel>(json, ReferenceHandler.Preserve);

            result.Name.Should().Be("A name");
            result.Count.Should().Be(3);
        }

        [Fact]
        public void DeserializeWithReferenceHandler_NullHandler_DeserializesValues()
        {
            const string json = "{\"NAME\":\"A name\",\"count\":3}";

            var result = JsonDeserializer.Deserialize<ExampleModel>(json, null);

            result.Name.Should().Be("A name");
            result.Count.Should().Be(3);
        }

        [Fact]
        public void DeserializeWithReferenceHandler_PreservedReferences_ResolvesObjectReference()
        {
            const string json = "{\"$id\":\"1\",\"Name\":\"Parent\",\"Child\":{\"$id\":\"2\",\"Name\":\"Child\",\"Parent\":{\"$ref\":\"1\"}}}";

            var result = JsonDeserializer.Deserialize<ReferenceModel>(json, ReferenceHandler.Preserve);

            result.Name.Should().Be("Parent");
            result.Child.Name.Should().Be("Child");
            result.Child.Parent.Should().BeSameAs(result);
        }

        [Fact]
        public void DeserializeWithReferenceHandler_InvalidJson_ThrowsJsonException()
        {
            var act = () => JsonDeserializer.Deserialize<ExampleModel>("{invalid json}", ReferenceHandler.Preserve);

            act.Should().Throw<JsonException>();
        }

        public sealed class ExampleModel
        {
            public string Name { get; set; }

            public int Count { get; set; }

            public ExampleModel Child { get; set; }
        }

        public sealed class ReferenceModel
        {
            public string Name { get; set; }

            public ReferenceModel Child { get; set; }

            public ReferenceModel Parent { get; set; }
        }
    }
}

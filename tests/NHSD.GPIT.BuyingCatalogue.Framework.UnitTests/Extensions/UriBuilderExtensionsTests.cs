using System;
using FluentAssertions;
using NHSD.GPIT.BuyingCatalogue.Framework.Extensions;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.Framework.UnitTests.Extensions
{
    public sealed class UriBuilderExtensionsTests
    {
        [Fact]
        public void AppendQueryParameterToUrl_NullUri_ThrowsArgumentNullException()
        {
            UriBuilder uri = null;

            var act = () => uri.AppendQueryParameterToUrl("name", "value");

            act.Should().Throw<ArgumentNullException>()
                .WithParameterName("uri");
        }

        [Fact]
        public void AppendQueryParameterToUrl_ExistingQueryAndNewParameter_AppendsParameter()
        {
            var uri = new UriBuilder("https://example.com/path?existing=value");

            var result = uri.AppendQueryParameterToUrl("name", "value");

            result.Should().BeSameAs(uri);
            uri.Query.Should().Be("?existing=value&name=value");
        }
    }
}

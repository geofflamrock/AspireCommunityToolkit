using Aspire.Hosting;

namespace CommunityToolkit.Aspire.Hosting.OpenTelemetryCollector.Tests;

public class RoutingHelperTests
{
    [Theory]
    [InlineData("grpc", "grpc")]
    [InlineData("http/protobuf", "http")]
    [InlineData("unknown", "unknown")]
    public void GetEndpointNameFromOtlpProtocol_ReturnsExpectedEndpoint(string otlpProtocol, string expectedEndpointName)
    {
        var result = OpenTelemetryCollectorRoutingHelpers.GetEndpointNameFromOtlpProtocol(otlpProtocol);
        Assert.Equal(expectedEndpointName, result);
    }
}
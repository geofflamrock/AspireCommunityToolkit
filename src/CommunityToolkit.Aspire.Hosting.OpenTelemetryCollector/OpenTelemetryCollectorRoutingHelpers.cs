namespace Aspire.Hosting;

/// <summary>
/// Helper methods for OpenTelemetry Collector routing extensions
/// </summary>
public static class OpenTelemetryCollectorRoutingHelpers
{
    /// <summary>
    /// Gets the endpoint name for the OpenTelemetry Collector based on the OTLP protocol 
    /// </summary>
    /// <param name="otlpProtocol"></param>
    /// <returns></returns>
    public static string GetEndpointNameFromOtlpProtocol(string otlpProtocol)
    {
        return otlpProtocol.ToLower() switch
        {
            "grpc" => OpenTelemetryCollectorResource.GrpcEndpointName,
            "http/protobuf" => OpenTelemetryCollectorResource.HttpEndpointName,
            _ => otlpProtocol.ToLower()
        };
    }
}

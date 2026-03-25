namespace fitnessApp.YARP.Common;

using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Yarp.ReverseProxy.Configuration;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(ReverseProxyConfigs))] 
[JsonSerializable(typeof(RouteConfig))]
[JsonSerializable(typeof(ClusterConfig))]
[JsonSerializable(typeof(List<RouteConfig>))]
[JsonSerializable(typeof(List<ClusterConfig>))]
internal partial class YarpJsonContext : JsonSerializerContext
{
    
}

public class ReverseProxyConfigs
{
    public IReadOnlyList<RouteConfig> Routes { get; set; } = [];
    public IReadOnlyList<ClusterConfig> Clusters { get; set; } = [];
}
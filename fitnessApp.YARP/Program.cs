using System.Text.Json.Serialization;
using System.Text.Json.Serialization;
using fitnessApp.YARP.Common;
using Microsoft.Extensions.Configuration;
using Yarp.ReverseProxy.Configuration;

namespace fitnessApp.YARP;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateSlimBuilder(args);
        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.TypeInfoResolverChain.Insert(0, YarpJsonContext.Default);
        });
        
        var proxyBuilder = builder.Services.AddReverseProxy();
        proxyBuilder.LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
        
        var app = builder.Build();
        
        app.UseAuthentication();
        app.UseAuthorization();
        
        app.MapReverseProxy();
        
        app.Run();
    }
}

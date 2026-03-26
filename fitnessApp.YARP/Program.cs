using fitnessApp.YARP.Application.Middlewares;
using fitnessApp.YARP.Common;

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
        
        builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
        
        builder.Services.AddAuthentication();
        builder.Services.AddTransient<AuthMiddleware>();
        
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("authenticated", policy => policy.RequireAuthenticatedUser());
        });
        var proxyBuilder = builder.Services.AddReverseProxy();
        proxyBuilder.LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
        
        var app = builder.Build();
        
        app.UseMiddleware<AuthMiddleware>();
        app.MapReverseProxy();
        
        app.Run();
    }
}

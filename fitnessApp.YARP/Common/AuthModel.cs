using System.Text.Json.Serialization;

namespace fitnessApp.YARP.Common;

public record UserModel
{
    public Guid UserId { get; set; }
    public Guid TenantId  { get; set; }
    public string[]  Roles { get; set; } =  Array.Empty<string>();
    
}

[JsonSerializable(typeof(UserModel))]
internal partial class AppJsonContext : JsonSerializerContext { }
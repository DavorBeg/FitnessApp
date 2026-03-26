using System.Text.Json.Serialization;

namespace fitnessApp.YARP.Common;

public record JwtModel(string alg, string typ);
public record JwtPayload(string userId, string tenantId, string[] roles, long exp);

[JsonSourceGenerationOptions(WriteIndented = false)]
[JsonSerializable(typeof(JwtModel))]
[JsonSerializable(typeof(JwtPayload))]
internal partial class JwtJsonContext : JsonSerializerContext { }
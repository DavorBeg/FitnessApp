using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using fitnessApp.YARP.Common;

namespace fitnessApp.YARP.Helpers;

public static class JwtHelper
{
    public static bool ValidateToken(string token, string secret, out JwtPayload? payload)
    {
        payload = null;
        var parts = token.Split('.');
        if (parts.Length != 3) return false;
        
        var headerB64 = parts[0];
        var payloadB64 = parts[1];
        var signatureB64 = parts[2];
        
        Console.WriteLine($"Header B64: {headerB64}");
        Console.WriteLine($"Payload B64: {payloadB64}");
        
        var key = Encoding.UTF8.GetBytes(secret);
        using var hmac = new HMACSHA256(key);
        
        var dataToVerify = Encoding.UTF8.GetBytes($"{headerB64}.{payloadB64}");
        var computedSignature = hmac.ComputeHash(dataToVerify);
        
        var incomingSignature = Microsoft.AspNetCore.Authentication.Base64UrlTextEncoder.Decode(signatureB64);
        if (!CryptographicOperations.FixedTimeEquals(computedSignature, incomingSignature))
        {
            return false;
        }
        
        var payloadJson = Encoding.UTF8.GetString(Microsoft.AspNetCore.Authentication.Base64UrlTextEncoder.Decode(payloadB64));
        payload = JsonSerializer.Deserialize(payloadJson, JwtJsonContext.Default.JwtPayload);

        if (payload == null) return false;
        
        var expTime = DateTimeOffset.FromUnixTimeSeconds(payload.exp);
        if (expTime < DateTimeOffset.UtcNow)
        {
            return false;
        }

        return true;
    }
}
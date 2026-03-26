using System.Text.Json;
using System.Text.Json.Nodes;

namespace TrueHound.Core.Collectors;

public static class RawJsonSanitizer
{
    private static readonly HashSet<string> SensitiveProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "keyCredentials",
        "passwordCredentials",
        "secretText",
        "signingCertificate",
        "nextSigningCertificate",
        "tokenSigningCertificates"
    };

    public static JsonElement? SanitizeAndSerialize(object? obj)
    {
        if (obj is null) return null;

        var json = JsonSerializer.Serialize(obj);
        var node = JsonNode.Parse(json);

        if (node is JsonObject jsonObj)
            SanitizeRecursive(jsonObj);

        var result = node?.ToJsonString() ?? json;
        var element = JsonSerializer.Deserialize<JsonElement>(result);
        return element.ValueKind == JsonValueKind.Undefined ? null : element;
    }

    public static JsonElement? Serialize(object? obj)
    {
        if (obj is null) return null;
        var element = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(obj));
        return element.ValueKind == JsonValueKind.Undefined ? null : element;
    }

    private static void SanitizeRecursive(JsonObject obj)
    {
        var keysToRedact = obj
            .Where(kvp => SensitiveProperties.Contains(kvp.Key))
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in keysToRedact)
            obj[key] = JsonValue.Create("[REDACTED]");

        foreach (var kvp in obj.ToList())
        {
            if (kvp.Value is JsonObject nested)
                SanitizeRecursive(nested);
            else if (kvp.Value is JsonArray array)
            {
                foreach (var item in array)
                {
                    if (item is JsonObject nestedItem)
                        SanitizeRecursive(nestedItem);
                }
            }
        }
    }
}

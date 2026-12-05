using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace LLMTextGame
{
    public static class Json
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        // naming policy, converters, etc. all live here too
    };

    public static T Deserialize<T>(this string json) =>
        JsonSerializer.Deserialize<T>(json, Options)!;
}
}
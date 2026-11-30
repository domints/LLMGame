using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace LLMTextGame
{
    public static class Extensions
    {
        public static T? GetSection<T>(this IConfiguration config, string key)
         where T : class
        {
            return config.GetSection(key) as T;
        }

        public static T GetRequiredSection<T>(this IConfiguration config, string key)
         where T : class
        {
            var casted = config.GetSection(key) as T;
            if (casted == null)
                throw new InvalidDataException($"Missing or invalid configuration section: {key}");
            
            return casted;
        }
    }
}
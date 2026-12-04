using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace LLMTextGame
{
    public static class Extensions
    {
        public static T? GetSection<T>(this IConfiguration config, string key)
         where T : class
        {
            var section = config.GetSection(key);
            return section.Get<T>();
        }

        public static T GetRequiredSection<T>(this IConfiguration config, string key)
         where T : class
        {
            var section = config.GetSection(key);
            
            if (section == null)
                throw new InvalidDataException($"Missing or invalid configuration section: {key}");

            var casted = section.Get<T>((opt) =>
            {
                opt.ErrorOnUnknownConfiguration = true;
            });

            if (casted == null)
                throw new InvalidDataException($"Problem loading configuration section: {key}");

            return casted;
        }

        public static string RemoveDiacritics(this string strThis)
        {
            var sb = new StringBuilder();

            foreach (char c in strThis.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString();
        }

        public static string ToFileName(this string strThis)
        {
            var noDiacritics = strThis.RemoveDiacritics();
            var sb = new StringBuilder();

            bool lastWasAlpha = false;

            foreach (char c in noDiacritics)
            {
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    sb.Append(c);
                    lastWasAlpha = true;
                }
                else if (c >= 'A' && c <= 'Z')
                {
                    sb.Append((char)(c + 0x20));
                    lastWasAlpha = true;
                }
                else if (lastWasAlpha)
                {
                    sb.Append('-');
                    lastWasAlpha = false;
                }
            }

            if (sb.Length == 0)
                return string.Empty;

            return sb.ToString(0, lastWasAlpha ? sb.Length : sb.Length - 1);
        }
    }
}
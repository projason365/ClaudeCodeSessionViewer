using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeCodeSessionViewer.Services
{
    internal static class JsonUtil
    {
        /// <summary>
        /// 解析單行 JSON。關閉日期自動轉換：否則內容剛好是 ISO 日期字串的文字會被轉成 DateTime，
        /// 再輸出時格式就跟原文不同了。
        /// </summary>
        public static JObject ParseLine(string line)
        {
            using (var sr = new StringReader(line))
            using (var jr = new JsonTextReader(sr)
            {
                DateParseHandling = DateParseHandling.None,
                FloatParseHandling = FloatParseHandling.Decimal,
                MaxDepth = 512
            })
            {
                return JObject.Load(jr);
            }
        }

        /// <summary>安全取得字串值；型別不符（例如物件）時回傳 null 而非丟例外。</summary>
        public static string Str(JToken token)
        {
            var v = token as JValue;
            if (v == null || v.Value == null) return null;
            return Convert.ToString(v.Value, CultureInfo.InvariantCulture);
        }

        public static bool Bool(JToken token)
        {
            var v = token as JValue;
            return v != null && v.Type == JTokenType.Boolean && (bool)v.Value;
        }

        public static DateTimeOffset? Time(JToken token)
        {
            var s = Str(token);
            DateTimeOffset dto;
            if (s != null && DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dto))
                return dto;
            return null;
        }
    }
}

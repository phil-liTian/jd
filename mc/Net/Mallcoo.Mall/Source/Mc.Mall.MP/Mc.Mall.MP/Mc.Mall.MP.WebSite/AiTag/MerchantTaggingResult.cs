using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Mc.Mall.MP.WebSite.AiTag
{
    public sealed class MerchantTaggingOutcome
    {
        public List<string> Tags { get; set; }
        public string Error { get; set; }
    }

    public static class MerchantTaggingResult
    {
        public const string ToolName = "submit_merchant_tags";

        /// <summary>批量响应按请求商户 ID 对齐；缺失、重复及无效标签分别记录失败原因。</summary>
        public static Dictionary<string, MerchantTaggingOutcome> ParseBatch(
            ResultVO<BizResult<ResponseChoices>> response, IEnumerable<string> merchantIds)
        {
            if (merchantIds == null) throw new ArgumentNullException(nameof(merchantIds));
            var ids = new HashSet<string>(merchantIds, StringComparer.Ordinal);
            if (ids.Count == 0 || ids.Contains("")) throw new ArgumentException("商户ID不能为空", nameof(merchantIds));
            if (response == null || response.m != 1 || response.d == null || response.d.bizCode != 1 ||
                response.d.data?.choices == null || response.d.data.choices.Count == 0)
            {
                var reason = response?.d?.msg;
                if (string.IsNullOrWhiteSpace(reason)) reason = response?.e;
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(reason)
                    ? "AIGC 未返回成功结果" : "AIGC 未返回成功结果：" + reason);
            }

            var calls = response.d.data.choices.SelectMany(choice => choice?.message?.toolCalls ?? new List<ToolCallDto>())
                .Where(call => call?.function?.name == ToolName).ToList();
            if (calls.Count != 1 || string.IsNullOrWhiteSpace(calls[0].function.arguments))
                throw new InvalidOperationException("AIGC 未正确调用 submit_merchant_tags Tool");

            var json = JObject.Parse(calls[0].function.arguments);
            var merchants = json["merchants"] as JArray;
            if (json.Properties().Count() != 1 || merchants == null)
                throw new InvalidOperationException("AIGC 商户标签格式不符合要求");

            var results = ids.ToDictionary(id => id, id => new MerchantTaggingOutcome { Error = "AIGC 未返回该商户的标签" }, StringComparer.Ordinal);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var token in merchants)
            {
                var merchant = token as JObject;
                var idToken = merchant?["merchant_id"];
                if (idToken?.Type != JTokenType.String || !ids.Contains((string)idToken))
                    throw new InvalidOperationException("AIGC 返回了未知商户ID");
                var id = (string)idToken;
                if (!seen.Add(id))
                {
                    results[id] = new MerchantTaggingOutcome { Error = "AIGC 重复返回该商户" };
                    continue;
                }
                try
                {
                    var tags = merchant["tags"] as JArray;
                    if (tags == null || tags.Count > 7 || merchant.Properties().Count() != 2)
                        throw new InvalidOperationException("AIGC 标签格式不符合要求");
                    var values = new List<string>();
                    var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var item in tags)
                    {
                        if (item.Type != JTokenType.String) throw new InvalidOperationException("AIGC 标签格式不符合要求");
                        var tag = (string)item;
                        if (string.IsNullOrWhiteSpace(tag) || tag != tag.Trim() ||
                            new StringInfo(tag).LengthInTextElements > 5 ||
                            Regex.IsMatch(tag, @"[\s\p{P}\p{S}]") || !unique.Add(tag))
                            throw new InvalidOperationException("AIGC 标签格式不符合要求");
                        values.Add(tag);
                    }
                    results[id] = new MerchantTaggingOutcome { Tags = values };
                }
                catch (InvalidOperationException ex)
                {
                    results[id] = new MerchantTaggingOutcome { Error = ex.Message };
                }
            }
            return results;
        }

        public static List<string> Parse(ResultVO<BizResult<ResponseChoices>> response, string merchantId)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ArgumentException("商户ID不能为空", nameof(merchantId));
            if (response == null || response.m != 1 || response.d == null ||
                response.d.bizCode != 1 || response.d.data == null ||
                response.d.data.choices == null || response.d.data.choices.Count == 0)
            {
                throw new InvalidOperationException("AIGC 未返回成功结果");
            }

            var message = response.d.data.choices[0]?.message;
            if (message == null || message.toolCalls == null || message.toolCalls.Count != 1 ||
                message.toolCalls[0].function == null || message.toolCalls[0].function.name != ToolName)
            {
                throw new InvalidOperationException("AIGC 未调用 submit_merchant_tags Tool");
            }
            var arguments = message.toolCalls[0].function.arguments;
            if (string.IsNullOrWhiteSpace(arguments))
            {
                throw new InvalidOperationException("AIGC 未返回标签参数");
            }
            var json = JObject.Parse(arguments);
            var merchants = json["merchants"] as JArray;
            // 当前接口一次请求一个商户；返回的 merchant_id 必须与请求商户一致，
            // 避免将其他商户的标签填入当前页面。
            if (merchants == null || json.Properties().Count() != 1 || merchants.Count != 1 ||
                merchants[0].Type != JTokenType.Object)
            {
                throw new InvalidOperationException("AIGC 商户标签格式不符合要求");
            }
            var merchant = (JObject)merchants[0];
            var returnedId = merchant["merchant_id"];
            var array = merchant["tags"] as JArray;
            if (returnedId == null || returnedId.Type != JTokenType.String ||
                !string.Equals((string)returnedId, merchantId, StringComparison.Ordinal) ||
                array == null || array.Count > 7)
            {
                throw new InvalidOperationException("AIGC 商户标签格式不符合要求");
            }
            var tags = new List<string>();
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in array)
            {
                if (item.Type != JTokenType.String)
                {
                    throw new InvalidOperationException("AIGC 标签格式不符合要求");
                }
                var tag = (string)item;
                if (string.IsNullOrWhiteSpace(tag) || tag != tag.Trim() ||
                    new StringInfo(tag).LengthInTextElements > 5 ||
                    Regex.IsMatch(tag, @"[\s\p{P}\p{S}]") || !unique.Add(tag))
                {
                    throw new InvalidOperationException("AIGC 标签格式不符合要求");
                }
                tags.Add(tag);
            }
            return tags;
        }
    }
}

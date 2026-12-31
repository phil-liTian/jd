using Mc.ClientUser.Enum;
using Mc.ClientUser.Enum.OcrTemplate;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;

namespace Mc.ClientUser.MP.WebSite.Extensions
{
    public static partial class MPWebExtensions
    {
        public static bool IsAjaxRequest(this HttpRequest request)
        {
            return string.Equals(request.Query["X-Requested-With"], "XMLHttpRequest", StringComparison.Ordinal) ||
                string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.Ordinal) ||
                string.Equals(request.Headers["X-Requested-With"], "Fetch", StringComparison.Ordinal);
        }
        public static int GetInt32(this DataRow me, string columnName)
        {
            return int.TryParse(me[columnName].ToString(), out var result) ? result : 0;
        }
        public static decimal GetDecimal(this DataRow me, string columnName)
        {
            return decimal.TryParse(me[columnName].ToString(), out var result) ? result : 0.0M;
        }
        public static long GetInt64(this DataRow me, string columnName)
        {
            return long.TryParse(me[columnName].ToString(), out var result) ? result : 0;
        }

        public static string GetString(this DataRow me, string columnName)
        {
            return me[columnName]?.ToString() ?? string.Empty;
        }
        public static DateTime GetDatetime(this DataRow me, string columnName)
        {
            return DateTime.TryParse(me[columnName].ToString(), out var result) ? result : DateTime.Now;
        }
        public static DateTime? GetDatetimeOrNull(this DataRow me, string columnName)
        {
            return DateTime.TryParse(me[columnName].ToString(), out var result) ? result : (DateTime?) null;
        }
        public static double GetDouble(this DataRow me, string columnName)
        {
            return double.TryParse(me[columnName].ToString(), out var result) ? result : 0;
        }
        public static Status GetStatus(this DataRow me, string columnName)
        {
            var statusText = me.GetString(columnName);
            if (statusText == "启用")
            {
                return Status.Normal;
            }
            if (statusText == "禁用")
            {
                return Status.Freezed;
            }
            if (statusText == "删除")
            {
                return Status.Deleted;
            }
            return Status.Freezed;
        }
        public static int GetAuditType(this DataRow me, string columnName)
        {
            var statusText = me.GetString(columnName);
            if (statusText == "手动")
            {
                return 1;
            }
            if (statusText == "自动")
            {
                return 2;
            }
            return 0;
        }
        public static PosTicketBonusStatus GetAuditStatus(this DataRow me, string columnName)
        {
            var statusText = me.GetString(columnName);
            if (statusText == "待审核")
            {
                return PosTicketBonusStatus.WaitApprove;
            }
            if (statusText == "审核中")
            {
                return PosTicketBonusStatus.Approving;
            }
            if (statusText == "通过审核")
            {
                return PosTicketBonusStatus.Approved;
            }
            if (statusText == "驳回")
            {
                return PosTicketBonusStatus.Reject;
            }
            if (statusText == "失败")
            {
                return PosTicketBonusStatus.Fail;
            }
            return PosTicketBonusStatus.WaitApprove;
        }
        public static RVReplyMaxType GetRVReplyMaxType(this DataRow me, string columnName)
        {
            var statusText = me.GetString(columnName);
            if (statusText == "Ⅰ-不可积分票类型")
            {
                return RVReplyMaxType.MustNotBonusReceiptType;
            }
            if (statusText == "Ⅱ-非商场单据")
            {
                return RVReplyMaxType.NotMallReceipt;
            }
            if (statusText == "Ⅲ-拍摄问题")
            {
                return RVReplyMaxType.ShootingProblems;
            }
            if (statusText == "Ⅳ-业务规则")
            {
                return RVReplyMaxType.BusinessRule;
            }
            return RVReplyMaxType.MustNotBonusReceiptType;
        }
        public static ReVerifyStatus GetReVerifyStatus(this DataRow me, string columnName)
        {
            var statusText = me.GetString(columnName);
            if (statusText == "正确")
            {
                return ReVerifyStatus.Right;
            }
            if (statusText == "错误")
            {
                return ReVerifyStatus.Error;
            }
            return ReVerifyStatus.Unknown;
        }
        
        private static string FromJsonString(this string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return string.Empty;
            }

            if (!source.StartsWith("["))
            {
                source = "[" + source;
            }
            if (!source.EndsWith("]"))
            {
                source += "]";
            }
            var jsonArr = JsonConvert.DeserializeObject<string[]>(source.Replace("\"\"", "\"#\""));

            var jsonString = string.Join("|", jsonArr);
            return jsonString;
        }

        private static string FromTemplateDivideJsonString(this string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return string.Empty;
            }

            var jObject = JsonConvert.DeserializeObject<JObject>(source.Replace("\"\"", "\"#\""));

            var keyValuePairs = jObject.ToObject<Dictionary<string, object>>()
                .Select(kv =>
                {
                    var value = FromJsonString(JsonConvert.SerializeObject(kv.Value));
                    return new KeyValuePair<string, string>(kv.Key, value);
                });

            var jsonString = string.Join(";", keyValuePairs.Select(x => $"{x.Key}:{x.Value}"));

            return jsonString;
        }

        private static string ToJsonString(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return string.Empty;
            }

            var jsonString = JsonConvert.SerializeObject(source.Split('|'));
            return jsonString;
        }

        private static string ToTemplateDivideJsonString(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return string.Empty;
            }

            var keyValuePairs = source.Split(';')
                .Select(a =>
                {
                    var arr = a.Split(':');
                    var key = arr.FirstOrDefault();
                    var value = arr.LastOrDefault().Replace("#", string.Empty);
                    return new KeyValuePair<string, object>(key, value.Split('|'));
                }).ToDictionary(x => x.Key, x => x.Value);

            var jsonString = JsonConvert.SerializeObject(keyValuePairs);
            return jsonString;
        }

    }
}
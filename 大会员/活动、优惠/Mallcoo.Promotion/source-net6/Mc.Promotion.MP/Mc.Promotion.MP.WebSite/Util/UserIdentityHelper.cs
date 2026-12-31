using System.Collections.Generic;
using System.Linq;
using Mc.Promotion.ActivityEntity;

namespace Mc.Promotion.MP.WebSite.Util
{
    /// <summary>用户身份的商场显示范围和保存规则；未提交该字段的请求保留数据库原配置。</summary>
    public static class UserIdentityHelper
    {
        /// <summary>允许显示用户身份控件的商场。</summary>
        private static readonly HashSet<long> EnabledMallIDs = new HashSet<long> { 12789, 12788, 10008 };

        /// <summary>判断指定商场是否显示用户身份控件。</summary>
        public static bool IsEnabledMall(long mallID)
        {
            return EnabledMallIDs.Contains(mallID);
        }

        /// <summary>判断请求体是否包含用户身份字段。控件未显示或旧脚本不会提交该字段。</summary>
        public static bool IsSubmitted(string postData)
        {
            return Newtonsoft.Json.Linq.JObject.Parse(postData)
                .Property(nameof(ActivityEntity.Promotion.UserIdentityList), StringComparison.OrdinalIgnoreCase) != null;
        }

        /// <summary>
        /// 校验提交的用户身份。返回 null 表示通过，prepared 为最终写入的身份列表。
        /// </summary>
        /// <param name="submitted">请求中提交的身份列表</param>
        /// <param name="original">数据库中的身份列表</param>
        /// <param name="fieldSubmitted">请求是否包含该字段；未包含时保留原配置</param>
        /// <param name="prepared">最终写入的身份列表</param>
        public static string Prepare(List<string> submitted, List<string> original, bool fieldSubmitted, out List<string> prepared)
        {
            prepared = original?.ToList();
            if (!fieldSubmitted) return null;
            return Validate(submitted, out prepared);
        }

        /// <summary>
        /// 校验并规范化提交的用户身份，忽略空值和重复值，结果按固定顺序排列。
        /// 返回 null 表示通过，normalized 为最终写入的身份列表。
        /// </summary>
        public static string Validate(List<string> submitted, out List<string> normalized)
        {
            normalized = new List<string>();
            if (submitted == null) return null;
            foreach (var item in submitted)
            {
                if (string.IsNullOrWhiteSpace(item)) continue;
                if (!UserIdentity.IsAllowed(item))
                {
                    return "用户身份仅支持公寓、办公";
                }
                normalized.Add(item);
            }
            // 按固定顺序保存，避免提交顺序影响存储内容。
            normalized = UserIdentity.All.Where(normalized.Contains).ToList();
            return null;
        }
    }
}

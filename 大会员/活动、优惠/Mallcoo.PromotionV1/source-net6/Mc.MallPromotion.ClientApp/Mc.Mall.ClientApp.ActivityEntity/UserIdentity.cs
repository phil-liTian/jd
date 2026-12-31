using System;
using System.Collections.Generic;
using System.Linq;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    /// <summary>
    /// 活动、优惠的用户身份值，与管理端 Mc.Promotion.ActivityEntity.UserIdentity 保持一致。
    /// </summary>
    public static class UserIdentity
    {
        /// <summary>公寓</summary>
        public const string Apartment = "APARTMENT_RESIDENT";

        /// <summary>办公</summary>
        public const string Office = "OFFICE_STAFF";

        /// <summary>全部身份，按展示顺序排列。</summary>
        public static readonly IReadOnlyList<string> All = new[] { Apartment, Office };

        /// <summary>取身份的中文名称，未知值返回 null。</summary>
        public static string GetTitle(string value)
        {
            if (value == Apartment) return "公寓";
            if (value == Office) return "办公";
            return null;
        }

        /// <summary>由中文名称取身份值，不支持时返回 null。</summary>
        public static string GetCode(string title)
        {
            if (title == "公寓") return Apartment;
            if (title == "办公") return Office;
            return null;
        }

        /// <summary>按固定顺序返回身份的中文名称，忽略未知值；未配置时返回空列表。</summary>
        public static List<string> GetTitles(IEnumerable<string> values)
        {
            var codes = values?.Where(x => !string.IsNullOrWhiteSpace(x)).ToHashSet(StringComparer.Ordinal) ?? new HashSet<string>(StringComparer.Ordinal);
            return All.Where(codes.Contains).Select(GetTitle).ToList();
        }
    }
}

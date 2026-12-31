using System.Collections.Generic;
using System.Linq;

namespace Mc.Promotion.ActivityEntity
{
    /// <summary>活动、优惠的用户身份配置。可选值固定为公寓、办公，不沿用旧筛选标签的编号。</summary>
    public static class UserIdentity
    {
        /// <summary>公寓</summary>
        public const string Apartment = "APARTMENT_RESIDENT";

        /// <summary>办公</summary>
        public const string Office = "OFFICE_STAFF";

        /// <summary>全部可选身份，按展示顺序排列。</summary>
        public static readonly IReadOnlyList<string> All = new[] { Apartment, Office };

        /// <summary>判断是否为允许的身份值。</summary>
        public static bool IsAllowed(string value)
        {
            return All.Contains(value);
        }

        /// <summary>取身份的显示名称，未知值返回空字符串。</summary>
        public static string GetTitle(string value)
        {
            if (value == Apartment) return "公寓";
            if (value == Office) return "办公";
            return string.Empty;
        }
    }
}

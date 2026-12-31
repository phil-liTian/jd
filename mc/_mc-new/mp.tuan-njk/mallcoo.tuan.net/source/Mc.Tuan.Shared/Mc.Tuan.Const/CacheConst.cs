using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Const
{
    /// <summary>
    /// cache相关的值
    /// </summary>
    public class CacheConst
    {
        /// <summary>
        /// tuanoffer表,目前一般是缓存时间6s
        /// </summary>
        public const string TuanOfferCacheKey = "tuanoffer:{0}";

        /// <summary>
        /// 商场全局配置，5s
        /// </summary>
        public const string GlobalConfigCacheKey = "global:{0}";

        /// <summary>
        /// 团购详情
        /// </summary>
        public const string TuanDetailCacheKey = "tuanDetail:{0}";

        /// <summary>
        /// 分类列表
        /// </summary>
        public const string CategoriesCacheKey = "categories:{0}";

        /// <summary>
        /// 团购商品信息
        /// </summary>
        public const string GoodsInfoCacheKey = "goodsInfo:{0}";

        /// <summary>
        /// 团购列表
        /// </summary>
        public const string TuanListCacheKey = "tuanList_{0}_{}_{}_{}";

        /// <summary>
        /// 营销规则
        /// </summary>
        public const string ActivityRuleCacheKey = "acitivityRule:{0}_{1}";

        /// <summary>
        /// 营销活动
        /// </summary>
        public const string TuanActivityCacheKey = "tuanActivity:{0}_{1}";

        /// <summary>
        /// 团购限流数量
        /// </summary>
        public const string TuanLimitCacheKey = "tuanLimit:{0}";

        /// <summary>
        /// 付费会员等级，5s
        /// </summary>
        public const string PaidMembersCardLevelCacheKey = "paidMembersCardLevel:{0}";

        /// <summary>
        /// 会员卡等级，5s
        /// </summary>
        public const string MemberCardLevelCacheKey = "memberCardLevel:{0}";

        /// <summary>
        /// 商场过滤mallId
        /// </summary>
        public const string MutilMallIdFilter = "mutilMallFilter";
    }
}

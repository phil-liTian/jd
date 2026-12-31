using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Shop
{
    public class ShopDiscountConfigEditRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 规则生效时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 规则失效时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 各商户配置
        /// </summary>
        public List<ShopDiscountConfigItemModel> Items { get; set; }
        public List<long> ShopIDs { get; set; }
    }
    public class ShopDiscountConfigItemModel
    {
        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
        public double Discount { get; set; }
    }
    public class ShopDiscountConfigEditResponse
    {

    }
}
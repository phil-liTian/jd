using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Shop
{
    /// <summary>
    /// 获取商户折扣信息 - 指定卡级
    /// </summary>
    public class GetShopDiscountByMallCardTypeIDRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 会员卡等级ID
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }

    /// <summary>
    /// 商户折扣信息 - 指定卡级
    /// </summary>
    public class GetShopDiscountByMallCardTypeIDResponse : ResponseModel<ShopDiscountInfo>
    {

    }

    /// <summary>
    /// 商户折扣信息
    /// </summary>
    public class ShopDiscountInfo
    {
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleId { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        ///// <summary>
        ///// 状态
        ///// </summary>
        //public int Status { get; set; }
        ///// <summary>
        ///// 商户ID
        ///// </summary>
        //public long ShopID { get; set; }
        ///// <summary>
        ///// 商户名称
        ///// </summary>
        //public string ShopName { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
        public double Discount { get; set; }
    }


    /// <summary>
    /// 获取商户折扣信息
    /// </summary>
    public class GetShopDiscountsRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }

    /// <summary>
    /// 商户折扣信息
    /// </summary>
    public class GetShopDiscountsResponse : ResponseModel<List<ShopDiscountInfoWithMallCardType>>
    {

    }

    /// <summary>
    /// 会员卡级折扣信息
    /// </summary>
    public class ShopDiscountInfoWithMallCardType
    {
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleId { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
        public double Discount { get; set; }
        /// <summary>
        /// 会员卡级
        /// </summary>
        public string MallcardTitle { get; set; }
        /// <summary>
        /// 会员卡级ID
        /// </summary>
        public long MallcardTypeID { get; set; }
    }
}

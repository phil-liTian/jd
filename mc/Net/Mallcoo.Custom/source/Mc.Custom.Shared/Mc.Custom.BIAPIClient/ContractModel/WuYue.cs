using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 新城吾悦单商场项目
/// </summary>
namespace Mc.Custom.BIAPIClient.ContractModel.WuYue
{
    /// <summary>
    /// 月度账单-消费信息
    /// </summary>
    public class MonthlyBillConsumeInfoResponseItemModel
    {
        /// <summary>
        /// 会员卡号(扩展)
        /// </summary>
        public string _member_card_id_dim { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public string _tag_dim { get; set; }
        /// <summary>
        /// CRM会员消费的实付金额的总和
        /// </summary>
        public double payment_amount_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的积分的总和
        /// </summary>
        public double bonus_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的店铺名（扩展）的去重数
        /// </summary>
        public int shop_shopname_distinct_25001 { get; set; }
    }
    /// <summary>
    /// 月度账单-消费店铺
    /// </summary>
    public class MonthlyBillConsumeShopResponseItemModel
    {
        /// <summary>
        /// 会员卡号(扩展)
        /// </summary>
        public string _member_card_id_dim { get; set; }
        /// <summary>
        /// 店铺名
        /// </summary>
        public string shop_shopname_dim { get; set; }
        /// <summary>
        /// CRM会员消费的实付金额的总和
        /// </summary>
        public double payment_amount_sum_25001 { get; set; }
    }
    /// <summary>
    /// 月度账单-停车
    /// </summary>
    public class MonthlyBillConsumeParkingResponseItemModel
    {
        /// <summary>
        /// 会员卡号(扩展)
        /// </summary>
        public string _member_card_id_dim { get; set; }
        /// <summary>
        /// 缴纳停车费的总次数
        /// </summary>
        public int totalcount_18001 { get; set; }
        /// <summary>
        /// 停车优惠明细的优惠金额的总和
        /// </summary>
        public double total_free_amount_sum_18009 { get; set; }

    }
    /// <summary>
    /// 月度账单-无消费停车
    /// </summary>
    public class MonthlyBillNoConsumeParkingResponseItemModel
    {
        /// <summary>
        /// 会员卡号(扩展)
        /// </summary>
        public string _member_card_id_dim { get; set; }
        /// <summary>
        /// CRM会员消费的实付金额的总和
        /// </summary>
        public double payment_amount_sum_25001 { get; set; }
        /// <summary>
        /// 缴纳停车费的总次数
        /// </summary>
        public int totalcount_18001 { get; set; }
        /// <summary>
        /// 停车优惠明细的优惠金额的总和
        /// </summary>
        public double total_free_amount_sum_18009 { get; set; }
    }
}

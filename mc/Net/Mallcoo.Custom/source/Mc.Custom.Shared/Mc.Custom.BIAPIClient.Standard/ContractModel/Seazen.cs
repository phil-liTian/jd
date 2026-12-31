using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 新城集团
/// </summary>
namespace Mc.Custom.BIAPIClient.ContractModel.Seazen
{
    #region 会员封存表(外部触发更新模式)
    /// <summary>
    /// 指定时间新增会员
    /// </summary>
    public class MallNewMemberResponseItemModel
    {
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
        /// <summary>
        /// 会员开卡的总人数
        /// </summary>
        public int distinct_totalcount_25013 { get; set; }
    }
    /// <summary>
    /// 指定时间累积会员
    /// </summary>
    public class MallTotalMemberResponseItemModel
    {
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
        /// <summary>
        /// 会员开卡的总人数
        /// </summary>
        public int distinct_totalcount_25013 { get; set; }
    }
    /// <summary>
    /// 指定时间累积消费金额
    /// </summary>
    public class MallConsumeAmountResponseItemModel
    {

        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
        /// <summary>
        /// CRM会员消费的实付金额的总和
        /// </summary>
        public double payment_amount_sum_25001 { get; set; }
    }
    /// <summary>
    /// 指定时间累积消费金额（不含超市）
    /// </summary>
    public class MallConsumeAmountNotSuperMarketResponseItemModel : MallConsumeAmountResponseItemModel
    {

    }
    #endregion
}

using Mc.ClientUser.Enum;
using Mc.CouponCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class ReturnBonusViewModel
    {
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 退金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 扣除消费积分
        /// </summary>
        public double ComsumeBonus { get; set; }
        /// <summary>
        /// 实际扣除积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 积分差价
        /// </summary>
        public double BonusAmountDifference { get; set; }

        /// <summary>
        /// 券差价
        /// </summary>
        public double CouponDifference { get; set; }
        /// <summary>
        /// 奖励差价
        /// </summary>
        public double RewardDifference { get; set; }
        /// <summary>
        /// 奖励列表
        /// </summary>
        public List<ReturnConsumeRewardViewModel> RewardList { get; set; }
        /// <summary>
        /// 整单异步处理状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 单据异常提示
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 是否已补奖励差价
        /// </summary>
        public bool IsRewardDifference { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }

    /// <summary>
    /// 退货退奖励视图
    /// </summary>
    public class ReturnConsumeRewardViewModel
    {/// <summary>
     /// 编号
     /// </summary>
        public long ID { get; set; }

        #region 单据部分

        /// <summary>
        /// 消费积分表关联ID
        /// </summary>
        public long ConsBonusHistoryID { get; set; }
        /// <summary>
        /// 退货退积分表关联ID
        /// </summary>
        public long ReturnBonusHistoryID { get; set; }
        /// <summary>
        /// 当前退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        #endregion
        /// <summary>
        /// 奖励ID
        /// </summary>
        public int RewardID { get; set; }
        /// <summary>
        /// 奖励名称
        /// </summary>
        public string RewardName { get; set; }
        /// <summary>
        /// 退货渠道
        /// </summary>
        public ReturnChannelType ReturnChannel { get; set; }
        /// <summary>
        /// 奖励类型
        /// </summary>
        public ReturnRewardType RewardType { get; set; }
        /// <summary>
        /// 发放渠道
        /// </summary>
        public DistributionChannel DistributionChannel { get; set; }
        /// <summary>
        /// 退还结果
        /// </summary>
        public ReturnResult ReturnResult { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }

        #region 券部分
        /// <summary>
        /// 券表关联ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券三级渠道ID
        /// </summary>
        public string CouponBussinessID { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string CouponVCode { get; set; }

        #endregion

        #region 积分部分
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 关联积分唯一单号
        /// </summary>
        public string BonusRefID { get; set; }
        #endregion
    }
}

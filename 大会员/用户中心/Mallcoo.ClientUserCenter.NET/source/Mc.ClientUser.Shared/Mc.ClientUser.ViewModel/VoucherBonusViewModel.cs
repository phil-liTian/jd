using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    /// <summary>
    /// 签到奖品设置VM
    /// </summary>
    public class VoucherBonusViewModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 起始日期
        /// </summary>
        public int StartDay { get; set; }
        /// <summary>
        /// 截止日期
        /// </summary>
        public int EndDay { get; set; }
        /// <summary>
        /// 券名称/积分数
        /// </summary>
        public string RewardTitle { get; set; }

        #region 券奖励
        /// <summary>
        /// 券ID
        /// </summary>
        public long CardVoucherID { get; set; }
        /// <summary>
        /// 券种类名称
        /// </summary>
        public string CardVoucherTypeName { get; set; }
        /// <summary>
        /// 卡券类型ID
        /// </summary>
        public int CardVoucherTypeID { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string CardVoucherNo { get; set; }
        /// <summary>
        /// 券封面图片
        /// </summary>
        public string CardVoucherImg { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public long Inventory { get; set; }
        /// <summary>
        /// 可用
        /// </summary>
        public long Available { get; set; }
        /// <summary>
        /// 投放量
        /// </summary>
        public long UseNumber { get; set; }
        /// <summary>
        /// 剩余投放量
        /// </summary>
        public long BalanceUseNumber { get; set; }
        /// <summary>
        /// 每日剩余上限
        /// </summary>
        public long BalancePerDayLimite { get; set; }
        /// <summary>
        /// 每日上限
        /// </summary>
        public long PerDayLimite { get; set; }
        /// <summary>
        /// 每人至多领取量
        /// </summary>
        public long PerLimit { get; set; }
        /// <summary>
        /// 发放方
        /// </summary>
        public string Provide { get; set; }
        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public string IsSupportPassword { get; set; }
        /// <summary>
        /// 券状态
        /// </summary>
        public string CardVoucherStatus { get; set; }
        /// <summary>
        /// 发放方商户集合
        /// </summary>
        public List<string> ProvideShopList { get; set; }
        #endregion

        #region 积分奖励
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
       // public double? Points { get; set; }
        /// <summary>
        /// 每位用户领取限制
        /// </summary>
        public long GetLimit { get; set; }

        public int Count { get; set; }
        #endregion

        #region 抽奖
        public DateTime? LotteryTimeBegin { get; set; }
        public DateTime? LotteryTimeEnd { get; set; }
        
        /// <summary>
        /// 抽奖机会版本：2-新版2.0
        /// </summary>
        public int LotteryVersion { get; set; }
        /// <summary>
        /// 抽奖地址
        /// </summary>
        public string LotteryUrl { get; set; }
        #endregion

        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }
        /// <summary>
        ///卡券系统关联ID
        /// </summary>
        public long RefID { get; set; }

        public VoucherBonusViewModel()
        {
            ProvideShopList = new List<string>();
        }
    }
}

using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.Promotion
{
    public class PromotionNewModel

    {
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        public string Pact { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 图片用于列表(小图)
        /// </summary>
        public string PhotoForList { get; set; }

        /// <summary>
        /// 图片用于列表(中图)
        /// </summary>
        public string MidPhotoForList { get; set; }

        /// <summary>
        /// 活动详情（富文本框）
        /// </summary>
        public string Article { get; set; }
        /// <summary>
        /// 活动状态 1|进行中，2|即将开始，3|已结束
        /// </summary>
        public int State { get; set; }

        public Mc.Mall.Enum.PromotionUsedForType UsedForType { get; set; }

        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }

        /// <summary>
        ///报名开始时间
        /// </summary>
        public DateTime? SignStartTime { get; set; }

        /// <summary>
        ///报名结束时间
        /// </summary>
        public DateTime? SignEndTime { get; set; }

        /// <summary>
        /// 是否需要审核
        /// </summary>
        public bool IsAudit { get; set; }

        /// <summary>
        /// 是否需要绑定手机号
        /// </summary>
        public bool IsBindMobile { get; set; }

        /// <summary>
        /// 是否需要扣减积分
        /// </summary>
        public bool IsDeductionBonus { get; set; }

        /// <summary>
        /// 扣减的积分值，与IsDeductionBonus组合使用（正数）
        /// </summary>
        public double DeductionBonus { get; set; }

        /// <summary>
        /// 是否限制会员等级
        /// </summary>
        public bool IsNeedCardType { get; set; }

        /// <summary>
        /// 是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
        /// </summary>
        public bool IsAllCardType { get; set; }

        /// <summary>
        ///参与商场会员卡类型ID
        /// </summary>
        public List<long> MallCardTypeIDList { get; set; }

        /// <summary>
        ///参与商场会员卡类型名称,逗号分隔
        /// </summary>
        public string MallCardTypeName { get; set; }

        /// <summary>
        ///总人数限制
        /// </summary>
        public int? TotalCountLimit { get; set; }

        /// <summary>
        /// 奖励计划集合
        /// </summary>
        public List<PromotionRewardPlan> RewardPlanList { get; set; }

        /// <summary>
        /// 活动创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
    public class PromotionRewardPlan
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

        #region 券奖励
        /// <summary>
        /// 券ID
        /// </summary>
        public long CardVoucherID { get; set; }
        /// <summary>
        /// 卡券类型ID
        /// </summary>
        public int CardVoucherTypeID { get; set; }
        /// <summary>
        /// 投放量
        /// </summary>
        public long UseNumber { get; set; }
        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }
        /// <summary>
        /// 每日上限
        /// </summary>
        public long PerDayLimite { get; set; }
        /// <summary>
        /// 每日剩余上限
        /// </summary>
        public long BalancePerDayLimite { get; set; }
        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }
        /// <summary>
        /// 每人至多领取
        /// </summary>
        public long PerLimit { get; set; }
        #endregion

        #region 积分奖励
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        public double? Points { get; set; }
        /// <summary>
        /// 每位用户领取限制
        /// </summary>
        public long GetLimit { get; set; }
        #endregion
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }
        /// <summary>
        /// 卡券系统投放量ID
        /// </summary>
        public long RefID { get; set; }
    }

}

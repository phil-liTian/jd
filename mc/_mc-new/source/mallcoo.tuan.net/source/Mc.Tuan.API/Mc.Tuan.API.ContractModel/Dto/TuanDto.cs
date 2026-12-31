using Mc.Tuan.API.ContractModel.Markting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 团购传输对象
    /// </summary>
    public class TuanDto
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 类型
        /// 1   团购
        /// 2   拼团
        /// 3   秒杀
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public long BeginTime { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StrBeginTime { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public long EndTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string StrEndTime { get; set; }
        /// <summary>
        /// 大图
        /// </summary>
        public string BigImage { get; set; }
        /// <summary>
        /// 小图
        /// </summary>
        public string SmallImage { get; set; }
        /// <summary>
        /// 限购
        /// </summary>
        public int BuyLimit { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 团购价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 可退款
        /// </summary>
        public bool CanRefund { get; set; }

        /// <summary>
        /// 券过期自动退款
        /// </summary>
        public bool ExpireAutoRefund { get; set; }

        /// <summary>
        /// 是否开通付费会员专享
        /// </summary>
        public bool PaidMembersOnly { get; set; }

        /// <summary>
        /// 商场设置的付费会员名称
        /// </summary>
        public string PaidMembersName { get; set; }

        /// <summary>
        /// 已购买人数
        /// </summary>
        public int TotalSaled { get; set; }
        /// <summary>
        /// 特殊状态
        /// </summary>
        public List<Remark> Remarks { get; set; }
        /// <summary>
        /// 是否隐藏预设购买人数
        /// </summary>
        public bool IsHidePresetBuy { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }

        /// <summary>
        /// 拼主信息
        /// </summary>
        public List<string> GroupMasterInfos { get; set; }

        /// <summary>
        /// 拼团有效时间(秒数)
        /// </summary>
        public long ExpireSeconds { get; set; }

        /// <summary>
        /// 是否允许积分抵扣
        /// </summary>
        public bool IsAllowScoreDeduct { get; set; }

        /// <summary>
        /// 最高抵扣金额
        /// </summary>
        public decimal MaxDeductAmount { get; set; }

        /// <summary>
        /// 最多使用积分
        /// </summary>
        public long MaxDeductScore { get; set; }

        /// <summary>
        /// 最小抵现积分
        /// </summary>
        public long MinDeductScore { get; set; }
        /// <summary>
        /// 最小可抵扣金额(以分为单位)
        /// </summary>
        public decimal MinDeductAmount { get; set; }

        /// <summary>
        /// 成团人数
        /// </summary>
        public int GroupPeopleNumber { get; set; }

        #region 此字段为旧版的营销活动

        /// <summary>
        ///营销活动活动标签
        /// </summary>
        [Obsolete]
        public string ActivityTagName
        {
            get
            {
                if (ActivityInfo?.activityDetails?.Count() > 0)
                {
                    return ActivityInfo?.activityDetails?.First().ActivityTagName;
                }
                return null;
            }
        }

        /// <summary>
        /// 营销活动说明
        /// </summary>
        [Obsolete]
        public string ActivityDes
        {
            get
            {
                if (ActivityInfo?.activityDetails?.Count() > 0)
                {
                    return ActivityInfo?.activityDetails?.First().ActivityDes;
                }
                return null;
            }
        }

        /// <summary>
        /// 营销活动Id
        /// </summary>
        [Obsolete]
        public long? ActivityId
        {
            get
            {
                if (ActivityInfo?.activityDetails?.Count() > 0)
                {
                    //return ActivityInfo?.activityDetails?.First().ActivityId;
                    return 0;
                }
                return null;
            }
        }

        #endregion

        /// <summary>
        /// 拼主价
        /// </summary>
        public decimal GroupMasterPrice { get; set; }

        /// <summary>
        /// 团购价需支付金额
        /// </summary>
        public decimal TuanPayAmount { get; set; }
        /// <summary>
        /// 拼团价需支付金额
        /// </summary>
        public decimal GroupPayAmount { get; set; }
        /// <summary>
        /// 团购价需支付积分
        /// </summary>
        public long TuanPayScore { get; set; }
        /// <summary>
        /// 拼团价需支付积分
        /// </summary>
        public long GroupPayScore { get; set; }
        /// <summary>
        /// 是否支持动态抵扣积分
        /// </summary>
        public bool IsAllowDynamicDeduct { get; set; }
        /// <summary>
        /// 拼主价需支付金额
        /// </summary>

        public decimal GroupMasterPayAmount { get; set; }
        /// <summary>
        /// 拼主价需支付积分
        /// </summary>
        public long GroupMasterPayScore { get; set; }
        /// <summary>
        /// 是否兼容全积分支付，用于兼容老版本积分支付
        /// </summary>
        public bool IsCompatFullScore { get; set; }

        /// <summary>
        /// 限购参数
        /// </summary>
        public BuyLimitEntity BuyLimitParams { get; set; }

        public ActivityInfoEntity ActivityInfo { get; set; }


        /// <summary>
        /// 会员卡优惠参数
        /// </summary>
        public MemberCardDiscountEntity MemberCardDiscountParams { get; set; }

        /// <summary>
        /// 是否支持分账
        /// </summary>
        public bool EnableShareProfit { get; set; }

        /// <summary>
        /// 营销活动数据
        /// </summary>
        public class ActivityInfoEntity
        {
            public List<ActivityDetail> activityDetails { get; set; }

            public class ActivityDetail
            {
                /// <summary>
                ///营销活动活动标签
                /// </summary>
                public string ActivityTagName { get; set; }

                /// <summary>
                /// 营销活动说明
                /// </summary>
                public string ActivityDes { get; set; }
            }
        }

        /// <summary>
        /// 特殊状态
        /// </summary>
        public class Remark
        {
            /// <summary>
            /// 文字
            /// </summary>
            public string Text { get; set; }
            /// <summary>
            /// 顺序
            /// </summary>
            public int Order { get; set; }
            /// <summary>
            /// 颜色
            /// </summary>
            public string Color { get; set; }
        }
        /// <summary>
        /// 周期性限购参数
        /// </summary>
        public class BuyLimitEntity
        {
            /// <summary>
            /// 是否开启限购
            /// </summary>
            public bool IsOpenLimit { get; set; }
            /// <summary>
            /// 全局限购
            /// </summary>
            public int GeneralBuyLimit { get; set; }
            /// <summary>
            /// 每日限购
            /// </summary>
            public int DayBuyLimit { get; set; }
            /// <summary>
            /// 每周限购
            /// </summary>
            public int WeekBuyLimit { get; set; }
            /// <summary>
            /// 每月限购
            /// </summary>
            public int MonthBuyLimit { get; set; }

            /// <summary>
            /// 单次限购
            /// </summary>
            public int SingleBuyLimit { get; set; }
            /// <summary>
            /// 可购买数量
            /// </summary>
            public int BuyableQuantity { get; set; }
        }


        /// <summary>
        /// 会员等级优惠参数
        /// </summary>
        public class MemberCardDiscountEntity
        {
            /// <summary>
            /// 是否开启限购
            /// </summary>
            public bool IsOpenMemberLevelDiscount { get; set; }

            /// <summary>
            /// 付费会员优惠
            /// </summary>
            public List<MallCardDiscountEntity> PaidMemberCardDiscount { get; set; }

            /// <summary>
            /// 会员优惠
            /// </summary>
            public List<MallCardDiscountEntity> MallCardDiscount { get; set; }
        }



        public class MallCardDiscountEntity
        {
            /// <summary>
            /// 会员等级Id
            /// </summary>
            public long Id { get; set; }
            /// <summary>
            /// 会员等级名称
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// 市场价
            /// </summary>
            public decimal Price { get; set; }

            /// <summary>
            /// 需支付积分
            /// </summary>
            public long PayScore { get; set; }

            /// <summary>
            /// 需支付金额
            /// </summary>
            public decimal PayAmount { get; set; }
        }
    }
}

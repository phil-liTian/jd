using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.THGC
{
    /// <summary>
    /// 试用产品表
    /// </summary>
    public class OnTrialProduct:LBaseMPEntity
    {
        /// <summary>
        /// 0:即将开始
        /// 1:可兑换
        /// 2:已售罄
        /// -1:已结束
        /// </summary>
        [BsonIgnore]
        public int TrialStatus
        {
            get
            {
                if (SurplusStock <= 0)//库存没了
                {
                    return 2;
                }
                if (Condition.ExchangeBeginTime > DateTime.Now&& DateTime.Now> Begin)//上架，未开始兑换
                {
                    return 0;
                }
                if(Condition.ExchangeBeginTime < DateTime.Now&& Condition.ExchangeEndTime > DateTime.Now)//当前时间出于兑换期间内
                {
                    return 1;
                }
                return -1;
            }
        }
        [BsonIgnore]
        public string txtTrialStatus
        {
            get
            {
                switch (TrialStatus)
                {
                    case 0:
                        return "即将开始";
                    case 1:
                        return "可兑换";
                    case 2:
                        return "已售罄";
                    default:
                        return "";
                }
            }
        }

        /// <summary>
        /// 当前数据状态（计算）
        /// 0：冻结
        /// 1：已启用
        /// 2：未上架
        /// 3：即将开始
        /// 4：可兑换
        /// 5：已售罄
        /// 6：已结束
        /// 7：已下架
        /// </summary>
        [BsonIgnore]
        public int Status
        {
            get
            {
                if (DataStatus == 0)
                {
                    return 0;
                }
                if (DateTime.Now < Begin)
                {
                    return 2;
                }
                else if(DateTime.Now >= Begin&&DateTime.Now <= End)
                {
                    switch (TrialStatus)
                    {
                        case 0:
                            return 3;
                        case 1:
                            return 4;
                        case 2:
                            return 5;
                        case -1:
                            return 6;
                    }
                }
                else
                {
                    if (DateTime.Now > End)
                    {
                        return 7;
                    }
                    return 6;
                }
                return DataStatus;

            }
        }
        /// <summary>
        /// 状态
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("状态", 2)]
        public string txtStatus
        {
            get
            {
                switch (Status)
                {
                    case 0:
                        return "冻结";
                    case 1:
                        return "已启用";
                    case 2:
                        return "未上架";
                    case 3:
                        return "即将开始";
                    case 4:
                        return "可兑换";
                    case 5:
                        return "已售罄";
                    case 6:
                        return "已结束";
                    case 7:
                        return "已下架";
                }
                return "";
            }
        }

        /// <summary>
        /// 当前数据状态
        /// 0：冻结
        /// 1：已启用
        /// </summary>
        public int DataStatus { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        [SubDisplayName("编号", 1)]
        public string OnTrialProductNo { get; set; }
        /// <summary>
        /// 试用品名称
        /// </summary>
        [SubDisplayName("试用品名称",0)]
        public string Name { get; set; }
        /// <summary>
        /// 总库存
        /// </summary>
        [SubDisplayName("总库存", 3)]
        public long Totaltock { get; set; }
        /// <summary>
        /// 剩余库存
        /// </summary>
        [SubDisplayName("剩余库存", 4)]
        public long SurplusStock { get; set; }
        /// <summary>
        /// 退货数
        /// </summary>
        [SubDisplayName("退货数", 5)]
        public long ReturnProductNum { get; set; }
        /// <summary>
        /// 发放数量
        /// </summary>
        [SubDisplayName("发放数量", 6)]
        public long GrantNum { get; set; }
        /// <summary>
        /// 试用报告数量
        /// </summary>
        [SubDisplayName("试用报告数量", 7)]
        public int ReportNum { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string Sketch { get; set; }
        /// <summary>
        /// 券信息
        /// </summary>
        public PutInCoupon PutIncoupon { get; set; }
        /// <summary>
        /// 申请条件
        /// </summary>
        public ApplyCondition Condition { get; set; } = new ApplyCondition();
        /// <summary>
        /// 试用报告配置
        /// </summary>
        public TrialReportConf TrialReport { get; set; } = new TrialReportConf();
        /// <summary>
        /// 是否超过报告提交截止时间
        /// </summary>
        [BsonIgnore]
        public bool isSubmitExpired
        {
            get
            {
                if(TrialReport != null && TrialReport.DeadlineTime.HasValue && DateTime.Now > TrialReport.DeadlineTime.Value)
                {
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 邀新入口
        /// </summary>
        public bool HasInvitationPortal { get; set; }
        /// <summary>
        /// 邀新展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? InvitationPortalBegin { get; set; }
        /// <summary>
        /// 邀新展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? InvitationPortalEnd { get; set; }
        /// <summary>
        /// 限购份数
        /// 只能购买一次，一次可以购买多份
        /// </summary>
        public int Limit { get; set; }
        /// <summary>
        /// 上架时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Begin { get; set; }
        /// <summary>
        /// 下架时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime End { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public int Weight { get; set; }
    }
    /// <summary>
    /// 申请条件
    /// </summary>
    public class ApplyCondition
    {
        /// <summary>
        /// 兑换开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExchangeBeginTime { get; set; }
        /// <summary>
        /// 兑换结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExchangeEndTime { get; set; }
        /// <summary>
        /// 必须是会员
        /// </summary>
        public bool NeedMember { get; set; }
        /// <summary>
        /// 符合兑换使用的会员等级条件
        /// </summary>
        public List<long> CardLevel { get; set; } = new List<long>();
        /// <summary>
        /// 必须有会员标签
        /// </summary>
        public bool NeedMemberTag { get; set; }
        /// <summary>
        /// 符合兑换条件的标签
        /// </summary>
        public List<Tag> MemberTags { get; set; } = new List<Tag>();
        /// <summary>
        /// 兑换试用需要的积分值
        /// </summary>
        public double Points { get; set; }

        /// <summary>
        /// 申请须知
        /// </summary>
        public string ApplyGuide { get; set; }

    }
    /// <summary>
    /// 使用报告配置
    /// </summary>
    public class TrialReportConf
    {
        /// <summary>
        /// 是否可以提交试用报告
        /// </summary>
        public bool NeedReport { get; set; }
        /// <summary>
        /// 试用报告说明
        /// </summary>
        public string TrialReportDescription { get; set; }
        /// <summary>
        /// 报告提交截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? DeadlineTime { get; set; }
        /// <summary>
        /// 提交报告是否有奖励
        /// </summary>
        public bool HasReward { get; set; }
        /// <summary>
        /// 全局奖励数
        /// </summary>
        public int RewardCount { get; set; }
        /// <summary>
        /// 奖励积分值
        /// </summary>
        public bool HasPoint { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public int Points { get; set; }
        /// <summary>
        /// 是否有券奖励
        /// </summary>
        public bool HasCoupon { get; set; }
        /// <summary>
        /// 券奖励
        /// </summary>
        public List<PutInCoupon> CouponsReward { get; set; }
        /// <summary>
        /// 奖励说明
        /// </summary>
        public string RewardDescription { get; set; }

    }

    public class Tag
    {
        public string TagID { get; set; }
        public string TagName { get; set; }
        public string TagTypeID { get; set; }
    }
}

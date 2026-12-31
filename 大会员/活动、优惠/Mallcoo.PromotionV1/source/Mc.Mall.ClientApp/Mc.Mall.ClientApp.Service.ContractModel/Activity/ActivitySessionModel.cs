using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 场次选择返回实体
    /// </summary>
    public class ActivitySessionResponseModel : ResponseModel<ActivitySessionModel> { }

    /// <summary>
    /// 日期选择
    /// </summary>
    public class ChoiceSessionDate
    {
        /// <summary>
        /// 场次日期
        /// </summary>
        public DateTime SessionDate { get; set; }

        /// <summary>
        /// 周几
        /// </summary>
        public string Week { get; set; }
    }

    /// <summary>
    /// 场次选择
    /// </summary>
    public class ChoiceSessionModel
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime SessionEndTime { get; set; }

        /// <summary>
        /// 场次日期
        /// </summary>
        public DateTime SessionDate { get; set; }

        /// <summary>
        /// 剩余|限制  多少人
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 剩余最多可报名名额
        /// </summary>
        public long StoreRemaindCount { get; set; }

        /// <summary>
        /// 是否还有剩余名额
        /// </summary>
        public bool IsHasRemainCount { get; set; }
        /// <summary>
        /// 当前用户报名状态
        /// </summary>
        public Status? UserSignStatus { get; set; }
        /// <summary>
        /// 当前用户报名审核状态
        /// </summary>
        public AuditStatus? AuditStatus { get; set; }

        /// <summary>
        /// 是否显示成功【1，显示已经成功报名】
        /// </summary>
        public int IsDisplaySuccess { get; set; }
    }

    /// <summary>
    /// 场次选择
    /// </summary>
    public class ActivitySessionModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 报名支付方式
        /// </summary>
        public PromotionPayType PayType { get; set; }

        /// <summary>
        /// 支付积分
        /// </summary>
        public double PayBonus { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 是否需要填写报名信息
        /// </summary>
        public bool IsWriteRI { get; set; }

        /// <summary>
        /// 是否需要审核（若为false则为剩余；否则限制）
        /// </summary>
        public bool IsAudit { get; set; }

        /// <summary>
        /// 场次日期
        /// </summary>
        public List<ChoiceSessionDate> ChoiceSessionDateList { get; set; }

        /// <summary>
        /// 选择场次
        /// </summary>
        public List<ChoiceSessionModel> ChoiceSessionModelList { get; set; }
        /// <summary>
        /// 用户已报名的场次数量
        /// </summary>
        public int SignedSessionCount { get; set; }
        /// <summary>
        /// 用户是否已达报名次数上限
        /// </summary>
        public bool IsUserSignLimit { get; set; }

        /// <summary>
        /// 是否隐藏活动名额
        /// </summary>
        public bool IsHideSignCount { get; set; }

        /// <summary>
        /// 用户最多可报名次数
        /// </summary>
        public int? SignLimitCount { get; set; }
    }

    /// <summary>
    /// 场次选择入参
    /// </summary>
    public class ActivitySessionRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 版本控制【Version=2 表示为当前版本】
        /// </summary>
        public int Version { get; set; } = 1;
    }


}

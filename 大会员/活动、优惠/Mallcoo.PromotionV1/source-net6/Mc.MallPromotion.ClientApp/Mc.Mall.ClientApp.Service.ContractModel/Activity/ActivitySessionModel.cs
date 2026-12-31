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
        /// <summary>
        /// 是否开启每日限制
        /// </summary>
        public bool IsDaySignLimit { get; set; } = false;
        /// <summary>
        /// 单日场次限制
        /// </summary>
        public int DayCycleSessionLimit { get; set; }
        /// <summary>
        /// 单日人次限制
        /// </summary>
        public int DayCyclePersionLimit { get; set; }
        /// <summary>
        /// 用户报名数量
        /// </summary>
        public int UserSignQuantity { get; set; }
        /// <summary>
        /// 用户已报名的场次
        /// </summary>
        public List<long> UserSingSessionIdList { get; set; }

        public ChoiceSessionDate()
        {
            IsDaySignLimit = false;
            DayCycleSessionLimit = 0;
            DayCyclePersionLimit = 0;
            UserSignQuantity = 0;
            UserSingSessionIdList = new List<long>();
        }
    }

    /// <summary>
    /// 场次选择
    /// </summary>
    public class ChoiceSessionModel
    {
        /// <summary>
        /// 场次名称
        /// </summary>
        public string Name { get; set; }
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
        /// <summary>
        /// 场次是否已报满
        /// </summary>
        public bool IsFullySession { get; set; } = false;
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

        /// <summary>
        /// 是否隐藏免费报名提示
        /// </summary>
        public bool IsHideFeeTip { get; set; }
        /// <summary>
        /// 是否展示已报满场次
        /// </summary>
        public bool IsShowFullySession { get; set; } = false;
        /// <summary>
        /// 是否开启次数限制 -- 周期限制
        /// </summary>
        public bool IsSignCycleLimit { get; set; } = false;
        /// <summary>
        /// 周期限制类型【1、每日；2、每周、4、每月】
        /// </summary>
        public int CycleLimitType { get; set; }
        /// <summary>
        /// 场次报名限制【最多可报名场次】
        /// </summary>
        public int CycleSessionLimitCount { get; set; }
        /// <summary>
        /// 人次报名限制【最多可报名人次】--剩余可报
        /// </summary>
        public int CyclePersionRemaining { get; set; }
        /// <summary>
        /// 已报名场次集合
        /// </summary>
        public List<long> SignSessionIdList { get; set; }

        /// <summary>
        /// 是否打开报名次数限制
        /// </summary>
        public bool IsOpenSingCountLimit { get; set; } = false;
        /// <summary>
        /// 用户最多可报名人次
        /// </summary>
        public int PersionSignQuantity { get; set; } = 0;
        /// <summary>
        /// 单个场次最多可报名人次
        /// </summary>
        public int PersionSessionSignQuantity { get; set; } = 0;
        //IsSignCycleLimit 是否开启次数限制 -- 周期限制
        //IsSignCycleLimit 周期限制类型【1、每日；2、每周、4、每月】 
        /// <summary>
        /// 周期限制报名场次
        /// </summary>
        public int CycleSignSessionQuantity { get; set; } = 0;
        /// <summary>
        /// 周期限制报名人次
        /// </summary>
        public int CyclePersionSignQuantity { get; set; } = 0;

        /// <summary>
        /// 是否开启
        /// </summary>
        public bool IsUseDaySeesionLimit { get; set; } = false;
        /// <summary>
        /// 单日场次限制
        /// </summary>
        public int DayCycleSessionLimit { get; set; }
        /// <summary>
        /// 单日人次限制
        /// </summary>
        public int DayCyclePersionLimit { get; set; }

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

        /// <summary>
        /// 会员等级卡类型ID
        /// </summary>
        public long MemberLevelCardTypeID { get; set; } = 0;
    }


    public class ActivitySimpleSessionRequest : RequestModel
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
        /// 场次日期
        /// </summary>
        public DateTime SessionDate { get; set; }
    }

    /// <summary>
    /// 获取场次数据
    /// </summary>
    public class SimpleDateSessionListResponse : ResponseModel<List<ChoiceSessionModel>>
    {
        /// <summary>
        /*/// 场次列表
        /// </summary>
        public List<ChoiceSessionModel> ChoiceSessionModelList { get; set; }*/
    }

    public class CheckSessionRequest : RequestModel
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
        /// 场次id集合
        /// </summary>
        public List<long> SessionIdList { get; set; }
    }

    public class CheckSessionResponse: ResponseModel<List<CheckSessionItem>>
    {

    }
    /// <summary>
    /// 场次
    /// </summary>
    public class CheckSessionItem
    {
        public long SessionID { get; set; }
        public int StoreCount { get; set; }
    }

}

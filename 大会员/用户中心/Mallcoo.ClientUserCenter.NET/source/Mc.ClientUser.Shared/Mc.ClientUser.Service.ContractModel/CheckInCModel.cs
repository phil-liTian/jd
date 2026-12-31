using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Service.ContractModel
{

    #region 签到详情
    /// <summary>
    /// 用户签到详情
    /// </summary>
    public class UserCheckinDetail
    {
        /// <summary>
        /// 签到开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 连续签到天数
        /// </summary>
        public int ContinueDay { get; set; }
        /// <summary>
        /// 签到获取的积分总和
        /// </summary>
        public double CheckinBonusSum { get; set; }
    }
    /// <summary>
    /// 用户签到详情 request
    /// </summary>
    public class UserCheckinDetailRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    /// <summary>
    ///  用户签到详情 response
    /// </summary>
    public class UserCheckinDetailResponse : ResponseModel<UserCheckinDetail>
    {

    }
    #endregion

    #region 签到规则
    /// <summary>
    /// 签到奖励规则
    /// </summary>
    public class CheckinRewardRule
    {
        /// <summary>
        /// 奖励规则title
        /// </summary>
        public string RewardTitle { get; set; }
        /// <summary>
        /// 奖励内容
        /// </summary>
        public string RewardContent { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string Num { get; set; }
        /// <summary>
        /// 是否每日签到
        /// </summary>
        public bool IsPerDay { get; set; }

    }

    public class CheckinRewardRuleCModel
    {
        /// <summary>
        /// 签到奖励规则
        /// </summary>
        public CheckinRewardRuleType CheckinRewardRuleType { get; set; }

        /// <summary>
        /// 签到规则描述(富文本)
        /// </summary>
        public string CheckinRuleDescribe { get; set; }
        /// <summary>
        /// 签到奖励规则集合
        /// </summary>
        public List<CheckinRewardRule> CheckinRewardRuleList { get; set; }
    }

    public class CheckinRewardRuleRequest
    {
        public long MallID { get; set; }
    }
    public class CheckinRewardRuleResponse : ResponseModel<CheckinRewardRuleCModel>
    {

    }

    #endregion

    #region { 签到奖励规则概要 }

    /// <summary>
    /// 签到奖励规则奖励概要
    /// </summary>
    public class CheckinRewardRuleSummary
    {
        /// <summary>
        /// 奖励规则title
        /// </summary>
        public string RewardTitle { get; set; }
        /// <summary>
        /// 奖励概要
        /// </summary>
        public string RewardSummary { get; set; }
        /// <summary>
        /// 奖励内容
        /// </summary>
        public string RewardContent { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string Num { get; set; }
        /// <summary>
        /// 起始天数
        /// </summary>
        public int StartDay { get; set; }
        /// <summary>
        /// 截止天数
        /// </summary>
        public int EndDay { get; set; }
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }
        /// <summary>
        /// 是否每日签到
        /// </summary>
        public bool IsPerDay { get; set; }
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long LotteryID{ get; set; }
        /// <summary>
        /// 抽奖机会版本：2-新版2.0
        /// </summary>
        public int LotteryVersion { get; set; }
        /// <summary>
        /// 抽奖地址
        /// </summary>
        public string LotteryUrl { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long RefID{ get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CardVoucherID{ get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public long CardVoucherTypeID{ get; set; }

    }
    /// <summary>
    /// 签到规则概要
    /// </summary>
    public class CheckinRewardRuleSummaryCModel
    {
        /// <summary>
        /// 签到规则名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        public DateTime EffectTime { get; set; }
        /// <summary>
        /// 生效结束时间
        /// </summary>
        public DateTime EffectEndTime { get; set; }
        
        /// <summary>
        /// 签到奖励规则
        /// </summary>
        public CheckinRewardRuleType CheckinRewardRuleType { get; set; }

        /// <summary>
        /// 是否开启商场定位限制(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForPosition { get; set; }

        /// <summary>
        /// 签到规则描述(富文本)
        /// </summary>
        public string CheckinRuleDescribe { get; set; }
        /// <summary>
        /// 签到奖励规则集合
        /// </summary>
        public List<CheckinRewardRuleSummary> RuleList { get; set; }
    }
    
    public class CheckinRewardRuleSummaryResponse : ResponseModel<CheckinRewardRuleSummaryCModel>
    {

    }
    #endregion

    #region CheckinRecordList
    /// <summary>
    /// 连续签到日期数据
    /// </summary>
    public class ContinueCheckinDaysCModel
    {
        /// <summary>
        /// 签到天数
        /// </summary>

        public int Day { get; set; }
        /// <summary>
        /// 图标
        /// </summary>

        public string Photo { get; set; }
        /// <summary>
        /// 连续签到
        /// </summary>

        public bool IsCheckin { get; set; }
    }

    /// <summary>
    /// 签到获取奖励数据
    /// </summary>
    public class CheckinMessageCModel
    {
        /// <summary>
        /// 签到日期
        /// </summary>

        public DateTime CheckinTime { get; set; }
        /// <summary>
        /// 签到消息
        /// </summary>

        public string CheckinMessage { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CheckinCModel
    {
        /// <summary>
        /// 连续签到日期数据列表
        /// </summary>       
        public List<ContinueCheckinDaysCModel> ContinueCheckinDaysList { get; set; }

        /// <summary>
        /// 签到获取奖励数据列表
        /// </summary>        
        public List<CheckinMessageCModel> CheckinMessageList { get; set; }

        /// <summary>
        /// 签到获取奖励数据总页数
        /// </summary>       
        public int CheckinMessagePageCount { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CheckinRecordListRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 页大小
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 起始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }

    }

    /// <summary>
    /// 
    /// </summary>
    public class CheckinRecordListResponse : ResponseModel<CheckinCModel>
    {

    }
    #endregion

    #region CheckIn

    /// <summary>
    /// 
    /// </summary>
    public class CheckInCModel
    {
        /// <summary>
        /// 用户头像
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 签到提示
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Notice { get; set; }
        /// <summary>
        /// 异常提示
        /// </summary>
        public string Msg { get; set; }
        /// <summary>
        /// 是否签到成功
        /// </summary>
        public bool IsCheckIn { get; set; }
        /// <summary>
        /// 奖励值
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 抽奖次数
        /// </summary>
        public int LotteryCount { get; set; }
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }
        /// <summary>
        /// 奖励类型（1：积分，2：券，3抽奖）
        /// </summary>
        public int RewardType { get; set; }
        /// <summary>
        /// 是否奖励成功
        /// </summary>
        public bool IsGiveSucess { get; set; }
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long LotteryID { get; set; }

        /// <summary>
        /// 抽奖机会版本：2-新版2.0
        /// </summary>
        public int LotteryVersion { get; set; }

        /// <summary>
        /// 抽奖地址
        /// </summary>        
        public string LotteryUrl { get; set; }

        /// <summary>
        /// 关联ID（触发发券业务的ID），此处为签到ID
        /// </summary>
        //public long RefID { get; set; }
        /// <summary>
        /// 业务单号
        /// </summary>
        public string TranID { get; set; }
        /// <summary>
        /// 签到描述
        /// </summary>
        public string Desc { get; set; }
    }

    ///
    public class CheckInRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 维度
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// 是否在商场内，1|在，0|否 2|后端经纬度判读
        /// </summary>
        public int InMall { get; set; }
        /// <summary>
        /// 室内坐标X
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// 室内坐标Y
        /// </summary>
        public double Y { get; set; }
        /// <summary>
        /// 手机来源，1|android，2|ios
        /// </summary>
        public DataSource Source { get; set; }
        /// <summary>
        /// ip地址
        /// </summary>
        public string Ip { get; set; }

        /// <summary>
        /// 当前城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 签到消息（例：签到成功！获赠5点会员积分。连续签到5天可获赠电影院观影券一张！）
        /// </summary>
        public string Message { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CheckInResponse : ResponseModel<CheckInCModel>
    {

    }

    #endregion

    #region { CheckInBefore }

    /// <summary>
    /// 
    /// </summary>
    public class CheckInBeforeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 是否参数异常
        /// </summary>
        /// <returns></returns>
        public bool IsParamsError() => this == null || UID == 0 || MallID == 0;

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否验证会员等级
        /// </summary>
        public bool IsCheckMemberCard { get; set; }

        /// <summary>
        /// ISearchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CheckInBefore
    {
        /// <summary>
        /// 是否本商场已签到
        /// </summary>
        public bool IsCheckIn { get; set; }
        /// <summary>
        /// 是否集团已签到（非本商场）
        /// </summary>
        public bool IsCheckInForGroup { get; set; }
        /// <summary>
        /// 是否开启签到开关(开启:true; 关闭:false;)
        /// </summary>
        public bool IsOpenCheckin { get; set; }
        /// <summary>
        /// 是否开启集团签到限制(开启:true; 关闭:false;默认false)
        /// </summary>
        public bool IsOpenCheckinForGroup { get; set; }
        /// <summary>
        /// 集团签到限制提醒文案：（5-30个汉字）
        /// </summary>
        public string GroupTips { get; set; }
        /// <summary>
        /// 集团已签到商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团已签到商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 是否开启会员卡限制
        /// </summary>
        public bool IsOpenMemberCard { get; set; }
        /// <summary>
        /// 会员卡样集合
        /// </summary>
        public List<MemberCardTypeObjModel> MemberCardList { get; set; }
        /// <summary>
        /// 付费会员等级集合
        /// </summary>
        public List<MemberCardTypeObjModel> MemberProCardLevelList { get; set; }
        /// <summary>
        /// 会员卡名称集合字符串(逗号隔开)
        /// </summary>
        public string MemberCardListStr { get; set; }

        /// <summary>
        /// 是否开启加企微签到(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForWecom { get; set; }

        /// <summary>
        /// 加企微签到配置
        /// </summary>
        public CheckInWecomConfigInfoVM WecomConfigInfo { get; set; } = new CheckInWecomConfigInfoVM();

        /// <summary>
        /// 当前用户是否已关注企微
        /// </summary>
        public bool IsFollowedUserForWecom { get; set; }
        
        /// <summary>
        /// 是否开启商场定位限制(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForPosition { get; set; }

        /// <summary>
        /// 用户距离商场地图坐标范围（单位：km，1位小数）
        /// </summary>
        public double PositionAreaLimit { get; set; }

    }

    /// <summary>
    /// 会员卡类型对象
    /// </summary>
    public class MemberCardTypeObjModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CheckInBeforeResponse : ResponseModel<CheckInBefore>
    {
    }
    #endregion

    #region ReCheckInReward
    public class ReCheckInRewardRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 签到记录ID
        /// </summary>
        public long CheckInRecordID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion



    #region GetCheckinType
    public class GetCheckinTypeCModel
    {
        /// <summary>
        /// 签到类型
        /// </summary>
        // public CheckinType CheckinType { get; set; }
        /// <summary>
        /// 签到活动ID
        /// </summary>
        public long CheckinActivityID { get; set; }
    }
    public class GetCheckinTypeRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class GetCheckinTypeResponse : ResponseModel<GetCheckinTypeCModel>
    {

    }
    #endregion

    #region IsOpenCheckIn
    public class IsOpenCheckInCModel
    {
        public bool IsOpenCheckIn { get; set; }
    }

    public class IsOpenCheckInRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class IsOpenCheckInResponse : ResponseModel<IsOpenCheckInCModel>
    {

    }
    #endregion

    public class UserCheckInListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    public class UserCheckInListResponse : ResponseModel<List<UserCheckInCModel>>
    {
        
    }

    public class UserCheckInCModel
    {
        public DateTime CheckInTime { get; set; }
    }

    #region { 签到基础信息 }

    public class GetCheckinRuleBasicInfoRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    public class GetCheckinRuleBasicInfoResponse : ResponseModel<GetCheckinRuleBasicInfo>
    {
        
    }

    public class GetCheckinRuleBasicInfo
    {
        /// <summary>
        /// 签到奖励规则
        /// </summary>
        public CheckinRewardRuleType CheckinRewardRuleType { get; set; }

        /// <summary>
        /// 是否开启商场定位限制(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForPosition { get; set; }

        /// <summary>
        /// 用户距离商场地图坐标范围（单位：km，1位小数）
        /// </summary>
        public double PositionAreaLimit { get; set; }

        /// <summary>
        /// 是否开启加企微签到(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForWecom { get; set; }

        /// <summary>
        /// 加企微签到配置
        /// </summary>
        public CheckInWecomConfigInfoVM WecomConfigInfo { get; set; } = new CheckInWecomConfigInfoVM();

    }

    /// <summary>
    /// 加企微签到配置
    /// </summary>
    public class CheckInWecomConfigInfoVM
    {
        /// <summary>
        /// 企微二维码配置ID
        /// </summary>
        public string ConfigID { get; set; }

        /// <summary>
        /// 企微二维码码ID
        /// </summary>
        public string QrCodeID { get; set; }

        /// <summary>
        /// 支持多次添加企微
        /// </summary>
        public bool SupportMulti { get; set; }

        /// <summary>
        /// 加企微主标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 加企微副标题
        /// </summary>
        public string SubTitle { get; set; }
    }
    #endregion

    #region { 关注企微 }

    /// <summary>
    /// 关注企微请求参数
    /// </summary>
    public class CheckInWecomFollowedRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 参数校验失败
        /// </summary>
        /// <returns></returns>
        public bool IsInvalid()
        {
            return UserID < 1 || MallID < 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

    }

    /// <summary>
    /// 关注企微响应结果
    /// </summary>
    public class CheckInWecomFollowedResponse : ResponseModel
    {
    }

    #endregion
}

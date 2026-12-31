using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Raven.Rpc.IContractModel;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 积分
    /// </summary>

    public class BonusCModel
    {
        /// <summary>
        /// 
        /// </summary>
        public double TotleBonus { get; set; }

        /// <summary>
        /// 支付是否需要密码（按商场走，不同商场配置不同）
        /// </summary>
        public bool IsNeedPwd { get; set; }
    }

    #region Get

    /// <summary>
    /// 
    /// </summary>
    public class BonusGetRequest : RequestModel, ISearchKey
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
    /// 
    /// </summary>
    public class BonusGetResponse : ResponseModel<BonusCModel>
    {

    }
    #endregion

    #region Post

    /// <summary>
    /// 
    /// </summary>
    public class BonusPostCModel
    {
        #region 积分
        /// <summary>
        ///历史总积分(异步加积分该值无效)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 当前可用积分(异步加积分该值无效)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 本次获取积分
        /// </summary>
        public double GetBonus { get; set; }
        /// <summary>
        /// 基础消费积分
        /// </summary>
        public double BasicConsumeBonus { get; set; }
        #endregion
        #region 券
        /// <summary>
        /// 券奖励内容
        /// </summary>
        public string CouponRewardTitle { get; set; }
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }
        #endregion
        #region 抽奖
        /// <summary>
        /// 抽奖奖励内容
        /// </summary>
        public string LotteryRewardTitle { get; set; }
        /// <summary>
        /// 抽奖奖励次数
        /// </summary>
        public int LotteryCount { get; set; }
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

        #endregion

        #region 免密支付
        //
        // 摘要:
        //     此次抵扣金额
        public double Park_Amount { get; set; }
        //
        // 摘要:
        //     此次抵扣积分
        public double Park_Bonus { get; set; }
        //
        // 摘要:
        //     当前积分（抵扣后剩余积分）
        public double Park_CurrentBonus { get; set; }
        //
        // 摘要:
        //     抵扣剩余金额
        public double Park_SurplusAmount { get; set; }

        #endregion
        /// <summary>
        /// 描述信息
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }
        /// <summary>
        /// 业务单号 
        /// </summary>
        public string TranID { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutInID { get; set; }
        /// <summary>
        /// 第三个CRM系统，是否拍照积分只使用审批功能
        /// </summary>
        public bool IsOnlyMark { get; set; }
        /// <summary>
        ///  是否第三个CRM系统
        /// </summary>
        public bool IsThirdCRM { get; set; }

        #region 升级提示
        /// <summary>
        /// 是否发生升级
        /// </summary>
        public bool IsUp { get; set; }
        /// <summary>
        /// 升级之前卡等级
        /// </summary>
        public string CardTypeBefore { get; set; }
        /// <summary>
        /// 升级之后卡等级
        /// </summary>
        public string CardTypeAfter { get; set; }
        /// <summary>
        /// 提示信息
        /// </summary>
        public string Message { get; set; }

        #endregion

        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 可用总积分
        /// </summary>
        //public double TotalBonus { get; set; }

        /// <summary>
        /// 是否走了异步任务
        /// </summary>
        public bool IsEventBusTask { get; set; } = false;
    }
    public class BonusAddBonusPostRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户中心token必传
        /// </summary>
        /// <param name="token"></param>
        public BonusAddBonusPostRequest()
        {

        }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方CRM关联ID
        /// </summary>
        public string RefID_get { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

 
        /// <summary>
        /// 关联唯一单号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 积分操作时间
        /// </summary>
        [JsonConverter(typeof(SimpleDateFormatConvertor))]
        public DateTime? BonusTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
  
        /// <summary>
        /// 积分清零时间
        /// </summary>
        public DateTime? BonusClearTime { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }


    /// <summary>
    /// 
    /// </summary>
    public class BonusPostRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户中心token必传
        /// </summary>
        /// <param name="token"></param>
        public BonusPostRequest()
        {

        }
        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string AppChannelID { get; set; }
        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public string AppChannelName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Cost { get; set; }
        /// <summary>
        /// 消费流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 关联唯一单号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分渠道(相应的动作的渠道枚举值)
        /// </summary>
        public int BonusChannel { get; set; }
        /// <summary>
        /// 积分渠道名称
        /// </summary>
        public string BonusChannelName { get; set; }
        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// 客服备注
        /// </summary>
        public string KfDesc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 第三方积分接口操作密码
        /// </summary>
        public string Pwd { get; set; }

        /// <summary>
        /// 积分操作时间
        /// </summary>
        [JsonConverter(typeof(SimpleDateFormatConvertor))]
        public DateTime? BonusTime { get; set; }
        /// <summary>
        /// 用户提交时间
        /// </summary>
        [JsonConverter(typeof(SimpleDateFormatConvertor))]
        public DateTime? SubmitTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 是否只计算
        /// </summary>
        public bool isOnlyCheck { get; set; }
        /// <summary>
        /// 订单单号
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public Mc.ClientUser.Enum.PayType PayType { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        //public string GetKey()
        //{
        //    return string.Format("{0}|{1}", this.MallID, this.UserID);
        //}
        /// <summary>
        /// 是否异步同步会员
        /// </summary>
        public bool IsAsynchronous { get; set; }
        /// <summary>
        /// 积分清零时间
        /// </summary>
        public DateTime? BonusClearTime { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class BonusPostResponse : ResponseModel<BonusPostCModel>
    {
        /// <summary>
        /// 
        /// </summary>
        public BonusPostResponse()
        {
            Data = new BonusPostCModel();
        }
    }
    #endregion

    #region ModifyVipBonusBatch
    public class ModifyVipBonusR
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 关联唯一单号
        /// </summary>
        public string RefID { get; set; }
        #region 处理状态
        /// <summary>
        /// 状态码
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 异常提示
        /// </summary>
        public string Msg { get; set; }
        #endregion

        #region 积分
        /// <summary>
        ///历史总积分(异步加积分该值无效)
        /// </summary>
        //public double TotalBonus { get; set; }
        /// <summary>
        /// 当前可用积分(异步加积分该值无效)
        /// </summary>
        //public double Bonus { get; set; }
        /// <summary>
        /// 本次获取积分
        /// </summary>
        //public double GetBonus { get; set; }
        #endregion
    }
    public class ModifyVipBonusRCModel
    {
        /// <summary>
        /// 返回集合
        /// </summary>
        public List<ModifyVipBonusR> ReturnList { get; set; }
    }
    public class ModifyVipBonusCModel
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
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 关联唯一单号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
        /// <summary>
        /// 积分操作时间
        /// </summary>
        public DateTime? BonusTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 积分清零时间
        /// </summary>
        public DateTime? BonusClearTime { get; set; }

    }
    public class ModifyVipBonusBatchRequest : RequestModel
    {
        /// <summary>
        /// 应用渠道ID（开放平台调用传）
        /// </summary>
        public string AppChannelID { get; set; }
        /// <summary>
        /// 应用渠道名称（开放平台调用传）
        /// </summary>
        public string AppChannelName { get; set; }
        /// <summary>
        /// 积分变更记录
        /// </summary>
        public List<ModifyVipBonusCModel> ModifyVipBonusList { get; set; }
    }
    public class ModifyVipBonusBatchResponse : ResponseModel<ModifyVipBonusRCModel>
    {

    }

    #endregion


    #region GetGainByBonusAction 获取

    /// <summary>
    /// 
    /// </summary>
    public class GetGainByBonusActionRquest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public BonusAction BonusAction { get; set; }

        /// <summary>
        /// 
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
    /// 
    /// </summary>
    public class GetGainByBonusActionResponse : ResponseModel<double>
    {

    }
    #endregion

    /// <summary>
    /// 
    /// </summary>
    public class PosTicketBonusCModel
    {
        /// <summary>
        /// 小票ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 积分结果
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 回复客户
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 备注
        /// 三十字以内，该字段可同步CRM，C端用户预计可见（驳回时仅后台可见）
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 操作备注
        /// 一百字以内，此字段仅做后端管理使用
        /// </summary>
        public string OpDesc { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态，0：待审核，1：已审核，-1：驳回
        /// </summary>
        public PosTicketBonusStatus Status { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? ApprovedTime { get; set; }
        /// <summary>
        /// 第三个CRM系统，是否拍照积分只使用审批功能
        /// </summary>
        public bool IsOnlyMark { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

    }

    public class PosTicketBonusCModelV2: PosTicketBonusCModel
    {

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 退货历史记录
        /// </summary>
        public List<ReturnBonusHistorySimpleModel> ReturnHistoryList { get; set; }
    }

    public class ReturnBonusHistorySimpleModel
    {
        /// <summary>
        /// 退货时间
        /// </summary>
        public DateTime ReturnTime { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double ReturnAmount { get; set; }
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
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }

    /// <summary>
    /// 拍照积分Request
    /// </summary>
    public class PosTicketBonusRequest : RequestModel, ISearchKey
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
        /// 
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class PosTicketBonusRequestV2: PosTicketBonusRequest
    {
        /// <summary>
        /// 上传开始时间
        /// </summary>
        public DateTime? CreateTimeStart { get; set; }
        /// <summary>
        /// 上传结束时间
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }
    }

    /// <summary>
    /// 拍照积分Response
    /// </summary>
    public class PosTicketBonusResponse : ResponseModel<List<PosTicketBonusCModel>>
    {

    }

    public class PosTicketBonusResponseV2 : ResponseModel<List<PosTicketBonusCModelV2>>
    {

    }

    public class GetPosTicketBonusDetailsRequest : RequestModel, ISearchKey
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
        /// 拍照积分ID
        /// </summary>
        public long ID { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class GetPosTicketBonusDetailsResponse : ResponseModel<PosTicketBonusCModel>
    {

    }

    public class GetCsTicketBonusListRequestForMG : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
       
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class GetCsTicketBonusResponseForMG : ResponseModel<CsTicketBonusCModelForMG>
    {

    }

    public class CsTicketBonusCModelForMG
    {
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        public List<CsTicketBonusModelForMG> csTicketBonusModelForMG { get; set; }
    }

    public class CsTicketBonusModelForMG
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 积分结果
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 录入时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime ApprovedTime { get; set; }

        /// <summary>
        /// 录入单据币种
        /// </summary>
        public Currency? Currency { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string CsTicketPhoto { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> CsTicketPhotoList { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
    }


    public class GetCsTicketBonusDetailRequestForMG : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///录入人ID
        /// </summary>
        public long ApproverID { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class GetCsTicketBonusDetailResponseForMG : ResponseModel<CsTicketBonusModelForMG>
    {

    }

    #region BonusRollback
    public class BonusRollbackCModel
    {
        //
        // 摘要:
        //     此次回滚积分
        public double Bonus { get; set; }
        //
        // 摘要:
        //     当前积分
        public double CurrentBonus { get; set; }
    }
    public class BonusRollbackRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    public class BonusRollbackResponse : ResponseModel<BonusRollbackCModel>
    { }
    #endregion

    #region BonusClear
    /// <summary>
    /// 积分清零Request
    /// </summary>
    public class BonusClearRequest : RequestModel, ISearchKey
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
        /// 会员积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 清零积分
        /// </summary>
        public double ClearBonus { get; set; }
        /// <summary>
        /// 积分清零ID
        /// </summary>
        public long BonusClearRuleID { get; set; }
        /// <summary>
        /// 积分清零截止时间
        /// </summary>
        public DateTime ClearEndTime { get; set; }
        /// <summary>
        /// 是否执行积分清零
        /// </summary>
        public bool IsClear { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    /// <summary>
    /// 积分清零Response
    /// </summary>
    public class BonusClearResponse : ResponseModel
    {
        /// <summary>
        /// 积分清零积分
        /// </summary>
        public double Bonus { get; set; }
    }
    #endregion

    #region UserExpiredBouns
    /// <summary>
    /// 用户过期积分Request
    /// </summary>
    public class UserExpiredBounsRequest : RequestModel, ISearchKey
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
    /// 用户过期积分Response
    /// </summary>
    public class UserExpiredBounsResponse : ResponseModel<UserExpiredBounsModel>
    {

    }

    /// <summary>
    /// 积分清零Model
    /// </summary>
    public class UserExpiredBounsModel
    {
        /// <summary>
        /// 积分清零积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分到期时间（显示清零时间）
        /// </summary>
        public DateTime ClearTime { get; set; }
        /// <summary>
        /// 实际清零时间
        /// </summary>
        public DateTime RealClearTime { get; set; }
        /// <summary>
        /// 清零详情
        /// </summary>
        public List<ExpiredBounsDetail> ExpiredBounsDetails { get; set; }
    }

    /// <summary>
    /// 清零详情
    /// </summary>
    public class ExpiredBounsDetail
    {
        /// <summary>
        /// 清零时间
        /// </summary>
        public DateTime ClearTime { get; set; }

        /// <summary>
        /// 清零积分
        /// </summary>
        public double Bonus { get; set; }
    }
    #endregion

    #region GetWaitApprovePTBonusCount

    public class GetWaitApprovePTBonusCModel
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }
    }

    public class GetWaitApprovePTBonusRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetWaitApprovePTBonusResponse : ResponseModel<GetWaitApprovePTBonusCModel>
    {

    }
    #endregion
    #region GetFailPosTicketBonusCount

    public class GetFailPosTicketBonusCModel
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }
    }

    public class GetFailPosTicketBonusRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetFailPosTicketBonusResponse : ResponseModel<GetFailPosTicketBonusCModel>
    {

    }
    #endregion

    #region ModifyVipBonusRevoke
    public class ModifyVipBonusRevokeRequest : RequestModel
    {
        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string AppChannelID { get; set; }
        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public string AppChannelName { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 关联唯一单号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分回滚单号
        /// </summary>
        public string RollBackRefID { get; set; }
        /// <summary>
        /// 回滚积分值{集团crm支持部分回滚，可传值,减传负值，加传正值}
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
    }


    public class ModifyVipBonusRevokeModel
    {
        /// <summary>
        /// 可用积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 变更积分
        /// </summary>
        public double GetBonus { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string MallCardRefID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 回滚积分类型
        /// </summary>
        public BonusAction? RollBackBonusAction { get; set; }
        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long CardTypeID { get; set; }
    }
    public class ModifyVipBonusRevokeResponse : ResponseModel<ModifyVipBonusRevokeModel>
    {

    }
    #endregion

    #region GetWaitApproveBonusLimit
    public class BonusLimitCModel
    {
        /// <summary>
        /// 超上限积分处理方式：0代表消费积分积0分，其他积分直接驳回，1代表进超上限积分审核列表
        /// </summary>
        public int BonusLimitSetting { get; set; }
        /// <summary>
        /// 超上限积分待审核数量
        /// </summary>
        public long BonusLimitCount { get; set; }
        /// <summary>
        /// 重定向地址(跳转地址)
        /// </summary>
        public string RedirectUrl { get; set; }
    }

    public class GetWaitApproveBonusLimitResponse : ResponseModel<BonusLimitCModel>
    {

    }

    public class GetWaitApproveBonusLimitRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion

    #region BonusClearConfig
    public class BonusClearConfigCModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 积分清零提示显示月份数
        /// </summary>
        public int DisplayMonthCount { get; set; }
    }

    public class GetBonusClearConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetBonusClearConfigResponse : ResponseModel<BonusClearConfigCModel>
    {

    }
    #endregion

    #region CRMBonusVerifyCallBack
    public class CRMBonusVerifyCallBackRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 获得积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 会员当前可用积分
        /// </summary>
        public double CurrentBonus { get; set; }
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus BonusVerifyStatus { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        public DateTime BonusVerifyTime { get; set; }
        /// <summary>
        /// 处理备注
        /// </summary>
        public string Desc { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion

    #region GetClearBonusDetail
    /// <summary>
    /// 清零积分实体
    /// </summary>
    public class ClearBonusDModel
    {
        /// <summary>
        /// 
        /// </summary>
        public double TotalUsableBonus { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 积分清零明细
        /// </summary>
        public List<ClearBonusDetailDModel> DetailList { get; set; }
    }
    /// <summary>
    /// 清零积分明细
    /// </summary>
    public class ClearBonusDetailDModel
    {
        /// <summary>
        /// 清零积分
        /// </summary>
        public double ClearBonus { get; set; }
        /// <summary>
        /// 清零时间
        /// </summary>
        public DateTime? ClearTime { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }

    public class GetClearBonusDetailRequest : RequestModel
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
        /// 条数
        /// </summary>
        public int PageSize { get; set; }
    }
    public class GetClearBonusDetailResponse : ResponseModel<ClearBonusDModel>
    {

    }
    #endregion

    #region CRMBonusInvalidCallBack
    public class CRMBonusInvalidCallBackRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 备注(作废原因)
        /// </summary>
        public string Desc { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion

    #region UserExpiredBounsPlan
    /// <summary>
    /// 用户过期积分计划Request
    /// </summary>
    public class UserExpiredBounsPlanRequest : RequestModel, ISearchKey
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
        /// 截止清零时间
        /// </summary>
        public DateTime? ClearTime { get; set; }

        /// <summary>
        /// 积分清零计划类型，0或者空代表全部，1代表基础积分，2代表活动清零【非必填】
        /// </summary>
        public int? ClearPlanType { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    /// <summary>
    /// 用户过期积分计划Response
    /// </summary>
    public class UserExpiredBounsPlanResponse : ResponseModel<List<UserExpiredBounsPlan>>
    {

    }

    /// <summary>
    /// 积分清零计划Model
    /// </summary>
    public class UserExpiredBounsPlan
    {
        /// <summary>
        /// 积分清零计划类型，1代表基础积分，2代表活动清零
        /// </summary>
        public int ClearPlanType { get; set; }
        /// <summary>
        /// 清零时间
        /// </summary>
        public DateTime ClearTime { get; set; }
        /// <summary>
        /// 清零积分
        /// </summary>
        public double Bonus { get; set; }
    }

    #endregion

    #region GetListForOpen

    public class GetBonusListForOpenRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
       
        /// <summary>
        /// 积分变动开始时间
        /// </summary>
        public DateTime? BonusStartTime { get; set; }
        /// <summary>
        /// 积分变动结束时间
        /// </summary>
        public DateTime? BonusEndTime { get; set; }

        /// <summary>
        /// 积分录入开始时间
        /// </summary>
        public DateTime? CreateStartTime { get; set; }
        /// <summary>
        /// 积分录入结束时间
        /// </summary>
        public DateTime? CreateEndTime { get; set; }

        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class GetBonusListForOpenResponse : ResponseModel<GetBonusListForOpen>
    {

    }

    public class GetBonusListForOpen
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        public List<GetBonusListForOpenModel> List { get; set; }
    }

    public class GetBonusListForOpenModel
    {
        /// <summary>
        /// 消费ID
        /// </summary>
        public long ID { get; set; }

        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>
        public DateTime BonusTime { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction BonusAction { get; set; }

        /// <summary>           
        ///动作名称
        /// </summary>
        public string ActionName { get; set; }

        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        #region 积分审核字段
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? AuditStatus { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        public DateTime? AuditorTime { get; set; }
        #endregion

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }
        /// <summary>
        /// 作废时间
        /// </summary>
        public DateTime? InvalidTime { get; set; }
        /// <summary>
        /// 备注(作废原因)
        /// </summary>
        public string InvalidDesc { get; set; }


    }

    #endregion

    #region 作废原因配置
    public class BonusDiscardReasonGetRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    /// <summary>
    /// 作废原因配置
    /// </summary>
    public class BonusDiscardReasonCModel
    {
        /// <summary>
        /// 仅支持选择作废原因
        /// </summary>
        public bool OnlySelectReason { get; set; }

        /// <summary>
        /// 作废原因列表
        /// </summary>
        public List<BonusDiscardReasonItemCModel> ReasonList { get; set; }
    }

    /// <summary>
    /// 作废原因子项
    /// </summary>
    public class BonusDiscardReasonItemCModel
    {
        public long ID { get; set; }
        public string ReasonName { get; set; }
        public bool IsEnable { get; set; }
        public int Sort { get; set; }
    }

    public class BonusDiscardReasonGetResponse : ResponseModel<BonusDiscardReasonCModel>
    {

    }
    #endregion
}

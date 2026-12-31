using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Service.ContractModel
{

    public class ConsumeBonus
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 获得积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 当前可用积分
        /// </summary>
        public double CurBonus { get; set; }
        /// <summary>
        /// 历史总积分
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 备注信息
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        ///  第三个CRM系统，是否拍照积分只使用审批功能
        /// </summary>
        public bool IsOnlyMark { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///  是否第三个CRM系统
        /// </summary>
        public bool IsThirdCRM { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 业务代码（暂风控中心使用,11:待审核；12：异步积分处理中）
        /// </summary>
        public int BusinessCode { get; set; }
    }

    #region ConsumeBonusCheck

    public class ConsumeBonusCheckResquest : RequestModel,ISearchKey

    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方商户ID
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 第三方会员关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OpreateUserID { get; set; }
        /// <summary>
        /// 操作人UserName
        /// </summary>
        public string OpreateUserName { get; set; }

        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
        /// <summary>
        /// 订单优惠list
        /// </summary>
        public List<ConsumePromotion> ConsumePromotionList { get; set; }
        /// <summary>
        /// 付费明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }
        /// <summary>
        /// 消费小票集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }

    }
    public class ConsumeBonusCheckResponse : ResponseModel<ConsumeBonus>
    {

    }


    #endregion

    #region GetConsumeHistoryCheck

    /// <summary>
    /// 消费判重检查，判断当前项目下有无积分成功的记录
    /// </summary>
    public class GetConsumeHistoryCheckRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 业务关联单号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNO { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string AppChannelID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class ConsumeHistoryCheckModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 获得积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 备注信息
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 实际消费金额
        /// </summary>
        public double RealAmount { get; set; }
        /// <summary>
        /// 已退消费金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 已退消费积分
        /// </summary>
        public double ReturnBonus { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string UserRefId { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
    }

    public class GetConsumeHistoryCheckResponse : ResponseModel<ConsumeHistoryCheckModel>
    {
    }

    #endregion

    #region GetConsumeBonus
    public class GetConsumeBonusRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 内部交易单号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        ///设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 用户提交时间, 传值时用于与交易时间确认消费间隔，从而判断是否可以积分
        /// </summary>
        public DateTime? SubmitTime { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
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
        /// 操作人ID
        /// </summary>
        public long OpreateUserID { get; set; }
        /// <summary>
        /// 操作人UserName
        /// </summary>
        public string OpreateUserName { get; set; }

        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
        /// <summary>
        /// 订单优惠list
        /// </summary>
        public List<ConsumePromotion> ConsumePromotionList { get; set; }
        /// <summary>
        /// 付费明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }
        /// <summary>
        /// Sku 明细
        /// </summary>
        public List<ConsumeSku> ConsumeSkuList { get; set; }
        /// <summary>
        /// 消费小票集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }

        #region 外币

        /// <summary>
        /// 录入单据币种
        /// </summary>
        public Currency? Currency { get; set; }

        /// <summary>
        /// 录入的外币金额
        /// </summary>
        public double CurrencyAmount { get; set; }

        /// <summary>
        /// 录入外币汇率(1人民币=xxx币种)
        /// </summary>
        public decimal ExchangeRate { get; set; }

        /// <summary>
        /// 外币汇率
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }

        /// <summary>
        /// 支付宝消费积分活动倍数
        /// </summary>
        public double? Multiplier { get; set; }

        #endregion

        /// <summary>
        /// 是否不积分：1代表是，0代表否
        /// </summary>
        public int? NotBonus { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    public class GetConsumeBonusResponse : ResponseModel<ConsumeBonus>
    { }
    #endregion

    #region RegisterPosTicket
    public class RegisterPosTicketRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }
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
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }

        public string TradeTimeStr { get; set; }
        /// <summary>
        /// 附加1
        /// </summary>
        public string Additional1 { get; set; }
        /// <summary>
        /// 附加2
        /// </summary>
        public string Additional2 { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }

        #region 外币

        /// <summary>
        /// 录入单据币种
        /// </summary>
        public Currency? Currency { get; set; }

        /// <summary>
        /// 录入的外币金额(不传时，取Amount作为外币金额)
        /// </summary>
        public double CurrencyAmount { get; set; }

        /// <summary>
        /// 外币汇率(不传时，会读取最新配置)
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }

        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},sid:{1}", MallID.ToString(),ShopID.ToString());
        }
    }

    #endregion

    #region GetConsumeConfig
    public class MallConfig
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 消费后?天内可兑积分
        /// </summary>
        public int ConsumeDay { get; set; }
        /// <summary>
        /// 自助积分页提示文案
        /// </summary>
        public string ConsumeDesc { get; set; }
        /// <summary>
        /// 自助积分分页中间文案
        /// </summary>
        public string ConsumeCenterDesc { get; set; }
        /// <summary>
        /// 自助积分分页中间文案超链接地址
        /// </summary>
        public string ConsumeCenterDescURL { get; set; }
    }

    public class GetConsumeConfigRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class GetConsumeConfigResponse : ResponseModel<MallConfig>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class ShopReq : RequestModel,ISearchKey
    {
        public long MallID { get; set; }
        public string ShopName { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class PosTicketBonusReq : RequestModel,ISearchKey
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 商户iD
        /// </summary>
        public int ShopID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// pos机ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 电脑小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }

    }


    #endregion

    #region ReturnConsume

    public class ReturnConsume
    {
        #region 单据部分
        /// <summary>
        /// 整单异步处理状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 单据异常提示
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 当前处理的退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }
        #endregion

        #region 积分部分
        /// <summary>
        /// 积分异步处理状态
        /// </summary>
        public SyncState BonusSyncState { get; set; }
        /// <summary>
        /// 积分差值
        /// </summary>
        public double BonusDifference { get; set; }
        /// <summary>
        /// 退积分异常提示
        /// </summary>
        public string BonusErrMsg { get; set; }
        /// <summary>
        /// 实际扣除积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 扣除消费积分(应扣积分)
        /// </summary>
        public double ComsumeBonus { get; set; }
        #endregion

        #region 满赠部分
        /// <summary>
        /// 券表关联ID
        /// </summary>
        //public string CouponID { get; set; }
        /// <summary>
        /// 券异步处理状态
        /// </summary>
        //public SyncState CouponSyncState { get; set; }
        /// <summary>
        /// 券差价
        /// </summary>
        //public double CouponDifference { get; set; }
        #endregion
    }
    public class ReturnConsumeForOpenRequest : RequestModelConsume,ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 消费积分记录关联ID
        /// </summary>
        public long ConsumeBonusHistoryID { get; set; }
        /// <summary>
        /// 积分差价
        /// </summary>
        public double BonusAmountDifference { get; set; }
        /// <summary>
        /// 是否已经补差价
        /// </summary>
        public bool IsAmountDifference { get; set; }
        /// <summary>
        /// 当前处理的退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public ReturnChannelType Channel { get; set; }
        /// <summary>
        /// 第三方ID
        /// </summary>
        public string ThirdPartyID { get; set; }
        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }
        /// <summary>
        /// 退货时间
        /// </summary>
        public DateTime ReturnDateTime { get; set; }
        /// <summary>
        /// 2021-4-14 是否只检查(预计算)
        /// </summary>
        public bool IsOnlyCheck { get; set; }
        /// <summary>
        /// 是否检查参与满赠
        /// </summary>
        public bool IsCheckFullGift { get; set; }

        /// <summary>
        /// 是否退MA满赠
        /// </summary>
        public bool? IsReturnMA { get; set; }
        /// <summary>
        /// 付费明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ReturnConsumeForOpenRequest()
        {
            Channel = ReturnChannelType.Backstage;
        }
        public string GetSearchKey()
        {
            return string.Format("uid:{0}", UID);
        }
    }
    public class ReturnConsumeRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 消费积分记录关联ID
        /// </summary>
        public long ConsumeBonusHistoryID { get; set; }
        /// <summary>
        /// 积分差价
        /// </summary>
        public double BonusAmountDifference { get; set; }
        /// <summary>
        /// 是否已经补差价
        /// </summary>
        public bool IsAmountDifference { get; set; }
        /// <summary>
        /// 当前处理的退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public ReturnChannelType Channel { get; set; }
        /// <summary>
        /// 第三方ID
        /// </summary>
        public string ThirdPartyID { get; set; }
        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }
        /// <summary>
        /// 2021-4-14 是否只检查(预计算)
        /// </summary>
        public bool IsOnlyCheck { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 付费明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }
        /// <summary>
        /// 退货时间
        /// </summary>
        public DateTime ReturnDateTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ReturnConsumeRequest()
        {
            Channel = ReturnChannelType.Backstage;
        }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class ReturnConsumeResponse : ResponseModel<ReturnConsume>
    {

    }

    public class ReturnConsumeAndDiscardRequest : RequestModelConsume, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double ReturnAmount { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public ReturnChannelType Channel { get; set; }
        /// <summary>
        /// 退货时间
        /// </summary>
        public DateTime ReturnDateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ReturnConsumeAndDiscardRequest()
        {
            Channel = ReturnChannelType.Backstage;
        }
        public string GetSearchKey()
        {
            return string.Format("uid:{0}", UID);
        }
    }
    public class ReturnConsumeAndDiscardResponse : ResponseModel<ReturnConsumeAndDiscardModel>
    {

    }
    public class ReturnConsumeAndDiscardModel : ReturnConsume
    {
        /// <summary> 
        ///退货退积分状态（0：成功；1：失败）
        /// </summary>
        public int ReturnState { get; set; }

        /// <summary> 
        ///退货退积分结果
        /// </summary>
        public string ReturnMsg { get; set; }

        /// <summary> 
        /// 消费单作废结果 （0：成功；1：失败；2：未作废）--退货退积分失败时，此字段返回2，非CRM3时，此字段返回2
        /// </summary>
        public int DiscardState { get; set; }

        /// <summary>
        /// 消费但作废结果
        /// </summary>
        public string DiscardMsg { get; set; }


        public ReturnConsumeAndDiscardModel()
        {
            ReturnState = 0;
            DiscardState = 0;
        }
    }
    #endregion

    #region ConsumeDiscard
    /// <summary>
    /// 消费作废请求（仅作废不退货，成都IFS核查定制用）
    /// </summary>
    public class ConsumeDiscardRequest : RequestModelConsume, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        public string GetSearchKey()
        {
            return string.Format("uid:{0}", UID);
        }
    }

    public class ConsumeDiscardResponse : ResponseModel
    {

    }
    #endregion

    #region UpdateConBonus
    public class ConBonusHistoryCModel
    {
        public long ID { get; set; }
        public Code.ConsRefundTypeEnum ConsRefundTypeEnum { get; set; }
    }

    public class UpdateConBonusRequest : RequestModel
    {
        public List<long> IDList { get; set; }
    }

    public class UpdateConBonusResponse : ResponseModel<List<ConBonusHistoryCModel>>
    {

    }
    #endregion

    #region GetConsumeOrderDetail
    public class ConsumeOrder
    {
        /// <summary>
        /// 内部交易单号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户手机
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
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 当前可退金额
        /// </summary>
        public double RealAmount { get; set; }
        /// <summary>
        ///消费积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 当前可退积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 退货历史记录
        /// </summary>
        public List<ReturnBonusHistoryModel> ReturnHistoryList { get; set; }
    }

    public class ReturnBonusHistoryModel
    {
        /// <summary>
        /// 退货ID
        /// </summary>
        public long ID { get; set; }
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
    }

    public class GetConsumeOrderRequest : RequestModelConsume
    {

    }

    public class GetConsumeOrderResponse : ResponseModel<ConsumeOrder>
    {

    }
    #endregion

    #region GetConsumeBonusDetail
    public class ConsumeBonusDetail
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 用户手机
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
        /// 设备ID（Pos机编号）
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///消费积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 当前可退金额
        /// </summary>
        public double RealAmount { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        ///业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 退单状态
        /// </summary>
        public ConsRefundType ConsRefundType { get; set; }

    }

    public class ConsumeBonusModel
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }
        /// <summary>
        /// 消费积分集合
        /// </summary>
        public List<ConsumeBonusDetail> ConsBonusDetailList { get; set; }
    }

    public class GetConsumeBonusModelRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// ID集合
        /// </summary>
        public List<long> IDList { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 消费开始时间
        /// </summary>
        public DateTime? ConsumeStartTime { get; set; }
        /// <summary>
        /// 消费结束时间
        /// </summary>
        public DateTime? ConsumeEndTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double? ConsumeAmount { get; set; }
        /// <summary>
        /// 设备ID（Pos机编号）
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 创建开始时间
        /// </summary>
        public DateTime? CreateStartTime { get; set; }
        /// <summary>
        /// 创建结束时间
        /// </summary>
        public DateTime? CreateEndTime { get; set; }
        /// <summary>
        /// 每页数据条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class GetConsumeBonusModelResponse : ResponseModel<ConsumeBonusModel>
    {

    }

    public class GetGroupConsumeBonusModelRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 消费开始时间
        /// </summary>
        public DateTime? ConsumeStartTime { get; set; }
        /// <summary>
        /// 消费结束时间
        /// </summary>
        public DateTime? ConsumeEndTime { get; set; }
        /// <summary>
        /// 创建开始时间
        /// </summary>
        public DateTime? CreateStartTime { get; set; }
        /// <summary>
        /// 创建结束时间
        /// </summary>
        public DateTime? CreateEndTime { get; set; }
        /// <summary>
        /// 每页数据条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("uid:{0}", UserID);
        }
    }
    #endregion

    #region CheckIsConsBonusOrFullGift
    public class ConsBonusFullGiftModel
    {
        public bool IsConsBonus { get; set; }
        public ConsBonus ConsumeBonus { get; set; }
        public bool IsFullGift { get; set; }
    }

    public class ConsBonus
    {
        /// <summary>
        /// 内部交易单号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户手机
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
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 当前可退金额
        /// </summary>
        public double RealAmount { get; set; }
        /// <summary>
        ///消费积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 当前可退积分
        /// </summary>
        public double RealBonus { get; set; }
    }

    public class ConsBonusFullGiftRequest : RequestModelConsume
    {

    }

    public class ConsBonusFullGiftResponse : ResponseModel<ConsBonusFullGiftModel>
    {

    }
    #endregion

    #region RegisterPosTicketBonus
    public class RegisterPosTicketBonusRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }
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
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }

        public string TradeTimeStr { get; set; }
        /// <summary>
        /// 附加1
        /// </summary>
        public string Additional1 { get; set; }
        /// <summary>
        /// 附加2
        /// </summary>
        public string Additional2 { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 操作备注
        /// </summary>
        public string OpDesc { get; set; }
        #region 支付优惠相关字段
        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double OrderTotalAmount { get; set; }
        /// <summary>
        /// 优惠总金额
        /// </summary>
        public double PromotionTotalAmount { get; set; }
        /// <summary>
        /// 消费支付明细
        /// </summary>
        public List<ConsumePayDModel> ConsumePayList { get; set; }
        /// <summary>
        /// 消费优惠明细
        /// </summary>
        public List<ConsumePromotionDModel> ConsumePromotionList { get; set; }
        #endregion

        #region 外币

        /// <summary>
        /// 录入单据币种
        /// </summary>
        public Currency? Currency { get; set; }

        /// <summary>
        /// 录入的外币金额(不传时，取Amount作为外币金额)
        /// </summary>
        public double CurrencyAmount { get; set; }

        /// <summary>
        /// 外币汇率(不传时，会读取最新配置)
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }

        #endregion

        /// <summary>
        /// 拍照来源。HostAPI 登记只传 0 或 3，其它入口不传则为 0
        /// </summary>
        public PosTicketDataSource DataSource { get; set; }

        /// <summary>
        /// 记录创建人ID。由 HostAPI 按当前登录人写入，调用方不传则为 0
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},sid:{1}", MallID.ToString(), ShopID.ToString());
        }
    }

    public class RegisterPosTicketBonusResponse : ResponseModel<RegisterPosTicketBonusModel>
    {
        
    }

    /// <summary>
    /// 拍照积分登记Dto
    /// </summary>
    public class RegisterPosTicketBonusModel
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public long ID { get; set; }
    }
    #endregion
}


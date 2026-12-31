using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.Consume.Service.ContractModel
{
    public class ConsumeModel
    { }

    #region Consume
    public class ConsumeBonus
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
        /// 业务代码（暂风控中心使用,11:待审核；12：异步积分处理中）
        /// </summary>
        public int BusinessCode { get; set; }
    }
    public class ConsumeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 业务关联单号
        /// </summary>
        public string RefID { get; set; }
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
        /// 交易金额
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
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 用户提交时间, 传值时用于与交易时间确认消费间隔，从而判断是否可以积分
        /// </summary>
        public DateTime? SubmitTime { get; set; }
        /// <summary>
        ///是否整单
        /// </summary>
        public bool IsComplate { get; set; }
        /// <summary>
        /// 渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付，6：线下CRM，7：新美大（美团），8：支付宝云Mall，9：微信商圈,10:积分商场，11:买单系统，12:云闪付）
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 积分渠道
        /// </summary>
        public ConsBonusOrigin BonusChannel { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OpreateUserID { get; set; }
        /// <summary>
        /// 操作人UserName
        /// </summary>
        public string OpreateUserName { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
        /// <summary>
        /// 消费小票图片集合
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
        /// 外币汇率
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }

        #endregion

        /// <summary>
        /// 支付宝消费积分活动倍数
        /// </summary>
        public double? Multiplier { get; set; }

        /// <summary>
        /// 是否不积分：1代表是，0代表否
        /// </summary>
        public int? NotBonus { get; set; }

        public ConsumeRequest()
        {
            BonusChannel = ConsBonusOrigin.Pos;
        }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    /// <summary>
    /// 订单优惠
    /// </summary>
    public class ConsumePromotion
    {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionType PromotionType { get; set; }
        /// <summary>
        /// 优惠规则编码
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 优惠码
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 优惠说明
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double Amount { get; set; }
    }
    /// <summary>
    /// 支付明细
    /// </summary>
    public class ConsumePay
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        ///支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayNo { get; set; }
    }
    public class ConsumeSku
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuNumber { get; set; }
        /// <summary>
        /// 商品类别
        /// </summary>
        public string ShopType { get; set; }
        /// <summary>
        /// 商品单价
        /// </summary>
        public double ShopUnitCost { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public double ShopNumber { get; set; }
        /// <summary>
        /// 总价（原价）
        /// </summary>
        public double ShopTotalPrice { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountsAmount { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public double DealWithAmount { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }


    public class ExchangeRateItem
    {
        /// <summary>
        /// 源货币代码（如 USD, CNY, EUR 等）
        /// </summary>
        public Currency SourceCurrency;

        /// <summary>
        /// 目标货币代码（如 USD, CNY, EUR 等）
        /// </summary>
        public Currency TargetCurrency;

        /// <summary>
        /// 固定换算汇率（例如 1 USD = 6.5 CNY）
        /// </summary>
        public decimal ExchangeRate;

        /// <summary>
        /// 反向固定换算汇率（例如 1 CNY = 0.1538 USD）
        /// </summary>
        public decimal RevExchangeRate;
    }

    public class ConsumeRequestV2 : RequestModel, ISearchKey
    {
        /// <summary>
        /// 业务关联单号
        /// </summary>
        public string RefID { get; set; }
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNO { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 用户提交时间, 传值时用于与交易时间确认消费间隔，从而判断是否可以积分
        /// </summary>
        public DateTime? SubmitTime { get; set; }

        /// <summary>
        ///是否整单
        /// </summary>
        public bool IsComplate { get; set; }
        /// <summary>
        /// 渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付，6：线下CRM）
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 积分渠道
        /// </summary>
        public ConsBonusOrigin BonusChannel { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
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
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        /// 消费小票图片集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }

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
        /// 支付宝消费积分活动倍数
        /// </summary>
        public double? Multiplier { get; set; }

        /// <summary>
        /// 是否不积分：1代表是，0代表否
        /// </summary>
        public int? NotBonus { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }


    }

    public class ConsumeResponse : ResponseModel<ConsumeBonus>
    {

    }

    #endregion

    #region GetConsumeList

    public class ConsumeCModel
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }

        public List<ConsumeHistoryModel> consumeHistoryList { get; set; }
    }

    public class ConsumeHistoryModel
    {
        /// <summary>
        /// 消费ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }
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
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNO { get; set; }
        /// <summary>
        /// 内部交易单号
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// Sku List
        /// </summary>
        public List<ConsumeSkuCModel> ConsumeSkuList { get; set; }
        /// <summary>
        /// Pay List
        /// </summary>
        public List<ConsumePayCModel> ConsumePayList { get; set; }
        /// <summary>
        /// Promotion List
        /// </summary>
        public List<ConsumePromotionCModel> ConsumePromotionList { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? AuditStatus { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }

        /// <summary>
        /// 退货历史记录
        /// </summary>
        public List<ReturnBonusHistoryCModel> ReturnHistoryList { get; set; }

        /// <summary>
        /// 消费小票图片集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
    }

    public class ReturnBonusHistoryCModel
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

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }


    /// <summary>
    /// ConsumeSkuCModel
    /// </summary>
    public class ConsumeSkuCModel
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuNumber { get; set; }
        /// <summary>
        /// 商品类别
        /// </summary>
        public string ShopType { get; set; }
        /// <summary>
        /// 商品单价
        /// </summary>
        public double ShopUnitCost { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public double ShopNumber { get; set; }
        /// <summary>
        /// 总价（原价）
        /// </summary>
        public double ShopTotalPrice { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountsAmount { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public double DealWithAmount { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    /// <summary>
    /// ConsumePayCModel
    /// </summary>
    public class ConsumePayCModel
    {
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNO { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        ///支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayNo { get; set; }
    }
    /// <summary>
    /// ConsumePromotionCModel
    /// </summary>
    public class ConsumePromotionCModel
    {
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNO { get; set; }
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionType PromotionType { get; set; }
        /// <summary>
        /// 优惠规则编码
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 优惠码
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 优惠说明
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double Amount { get; set; }

    }

    public class GetConsumeListRequest : RequestModel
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
        /// 消费开始时间
        /// </summary>
        public DateTime? ConsumeStartTime { get; set; }
        /// <summary>
        /// 消费结束时间
        /// </summary>
        public DateTime? ConsumeEndTime { get; set; }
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
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin? ConsBonusOrigin { get; set; }

        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? BonusVerifyStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType? PayType { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class GetConsumeListResponse : ResponseModel<ConsumeCModel>
    {

    }

    public class GetConsumeListRequestForOpen : RequestModel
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
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 消费开始时间
        /// </summary>
        public DateTime? ConsumeStartTime { get; set; }
        /// <summary>
        /// 消费结束时间
        /// </summary>
        public DateTime? ConsumeEndTime { get; set; }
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
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin? ConsBonusOrigin { get; set; }

        /// <summary>
        /// 积分审核状态
        /// </summary>
        public List<BonusVerifyStatus?> BonusVerifyStatusList { get; set; }
     
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class GetConsumeListResponseForOpen : ResponseModel<ConsumeCModelForOpen>
    {

    }

    public class ConsumeCModelForOpen
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        public List<ConsumeHistoryModelForOpen> consumeHistoryList { get; set; }
    }

    public class ConsumeHistoryModelForOpen
    {
        /// <summary>
        /// 消费ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }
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
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNO { get; set; }
        /// <summary>
        /// 内部交易单号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? AuditStatus { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }
    }
    #endregion

    #region
    public class GetConsumeRequest : RequestModelConsume
    {

    }

    public class GetConsumeResponse : ResponseModel<ConsumeHistoryModel>
    {

    }

    #endregion

    #region GetConsumeByTradeID
    public class GetConsumeByTradeIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
    }
    #endregion

    public class ModifyCsTicketBonusRequest : RequestModel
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
        /// pos小票图片地址
        /// </summary>
        public string CsTicketPhoto { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string Approver { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 客服台积分类型
        /// </summary>
        public CsTicketBonusSource CsTicketBonusSource { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> CsTicketPhotoList { get; set; }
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
        /// 构造函数
        /// </summary>
        public ModifyCsTicketBonusRequest()
        {
            //之前接口默认为猫管家录入
            CsTicketBonusSource = CsTicketBonusSource.MallHousekeeper;
        }
    }
    /// <summary>
    /// 消费支付实体(暂MP后台客服台积分&&拍照积分使用)
    /// </summary>
    public class ConsumePayDModel
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        ///支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayNo { get; set; }
    }

    /// <summary>
    /// 消费优惠实体(暂MP后台客服台积分&&拍照积分使用)
    /// </summary>
    public class ConsumePromotionDModel
    {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionType PromotionType { get; set; }
        /// <summary>
        /// 优惠说明
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double Amount { get; set; }
    }

    #region AddPosTicket
    public class AddPosTicketRequest : RequestModel, ISearchKey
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
        public PayType PayType { get; set; }
        /// <summary>
        /// 小票识别结果自动通过
        /// </summary>
        public bool IsInvoiceAutomaticPass { get; set; }
        /// <summary>
        /// 用户小票识别Code
        /// </summary>
        public string CheckCode { get; set; }
        /// <summary>
        /// 拍照小票数据来源
        /// </summary>
        public PosTicketDataSource DataSource { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public AddPosTicketRequest()
        {
            DataSource = PosTicketDataSource.MiniWeixin;
        }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},sid:{1}", MallID.ToString(), ShopID.ToString());
        }
    }

    public class AddPosTicketResponse : ResponseModel<AddPosTicketCModel>
    {

    }

    /// <summary>
    /// 新增拍照积分小票返回实体
    /// </summary>
    public class AddPosTicketCModel
    {
        /// <summary>
        /// 拍照积分单ID
        /// </summary>
        public long PosTicketBonusID { get; set; }
    }
    #endregion
}

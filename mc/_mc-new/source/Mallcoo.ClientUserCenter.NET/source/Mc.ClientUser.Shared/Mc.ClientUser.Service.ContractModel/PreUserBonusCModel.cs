using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class PreUserBonusCModel
    {
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 消费商户
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime ConsumeTime { get; set; }

        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction BonusAction { get; set; }

        /// <summary>
        /// 积分动作名称
        /// </summary>
        public string ActionName { get; set; }

        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>
        public DateTime BonusTime { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        ///数据状态
        /// </summary>
        public Enum.ProcessStatus ProcessStatus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 是否开通会员卡
        /// </summary>
        public bool IsOpenMallCard { get; set; }

        /// <summary>
        /// 限制天数
        /// </summary>
        public int LimitDays { get; set; }
    }

    public class PreUserBonusRequest : RequestModel
    {
        /// <summary>
        /// 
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
    }

    public class PreUserBonusResponse : ResponseModel<PreUserBonusCModel>
    {

    }
    public class UpdateCRMConsumeBonusResquest : RequestModel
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
        /// 积分动作类型
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 第三方会员卡ID
        /// </summary>
        public string CardID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 消费交易单号
        /// </summary>
        public string ConsumeTradeNo { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceNO { get; set; }
        /// <summary>
        /// 退货时间
        /// </summary>
        public DateTime? ReturnTime { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double? ReturnAmount { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
        /// <summary>
        /// 积分渠道
        /// </summary>
        public ConsBonusOrigin BonusChannel { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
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

    public class UpdateCRMConsumeBonusResquestV2 : RequestModel,ISearchKey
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
        /// 积分动作类型
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 第三方会员卡ID
        /// </summary>
        public string CardID { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double PayAmount { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 消费交易单号
        /// </summary>
        public string ConsumeTradeNo { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceNO { get; set; }
        /// <summary>
        /// 退货时间
        /// </summary>
        public DateTime? ReturnTime { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double? ReturnAmount { get; set; }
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
        /// 积分渠道
        /// </summary>
        public ConsBonusOrigin BonusChannel { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    /// <summary>
    /// 检查拍照积分是否存在Request
    /// </summary>
    public class CheckPTBonusIsExistRequest : RequestModel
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
        public List<string> PosTicketPhotoList { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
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
    }

    public class CheckPTBonusIsExistResponse : ResponseModel<CheckPTBonusIsExistCModel>
    {
        
    }

    public class CheckPTBonusIsExistCModel
    {
        public bool IsExist { get; set; }
    }
}

using System.Collections.Generic;
using System.Linq;

namespace Mc.PayCenter.Util.Const
{
    public class FundOverseaFailReasonConst
    {
        /// <summary>
        /// 资金出境失败原因字典
        /// </summary>
        public static Dictionary<int, List<FundOverseaFailReasonEntity>> fundOverseaFailReasonDict = null;

        /// <summary>
        /// 加载基础数据
        /// </summary>
        static FundOverseaFailReasonConst()
        {
            fundOverseaFailReasonDict = new Dictionary<int, List<FundOverseaFailReasonEntity>>();
            var wxMerDict = new List<FundOverseaFailReasonEntity>();

            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "MCHID_FROZEN",
                FailDesc = "商户已冻结，转账失败",
                ChannelFailDesc = "商户已冻结，转账失败",

            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "DEAL_TIMEOUT",
                FailDesc = "单据已过期",
                ChannelFailDesc = "单据已过期",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "TRADE_SUIT",
                FailDesc = "交易订单被交易投诉冻结",
                ChannelFailDesc = "交易订单被交易投诉冻结",
            });

            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "DEPARTURE_AMOUNT_NO_ENOUGH",
                FailDesc = "剩余可出境金额不足",
                ChannelFailDesc = "剩余可出境金额不足",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "BASIC_AMOUNT_NO_ENOUGH",
                FailDesc = "商户基本户余额不足",
                ChannelFailDesc = "商户基本户余额不足",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "DEAL_TIMEOUT",
                FailDesc = "单据已过期",
                ChannelFailDesc = "单据已过期",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "PAYMENT_NOT_SUPPORT_DEPARTURE",
                FailDesc = "该笔订单不支持出境",
                ChannelFailDesc = "该笔订单不支持出境",
            });

            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "OUT_ORDER_ID_DUPLICATE",
                FailDesc = "同一个out_order_id用于不同的支付订单",
                ChannelFailDesc = "同一个out_order_id用于不同的支付订单",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "RISK_CONTROL",
                FailDesc = "订单被风控拦截",
                ChannelFailDesc = "订单被风控拦截",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "SYSTEM_ERROR",
                FailDesc = "系统失败",
                ChannelFailDesc = "系统失败",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "FEE_ACCOUNT_NOT_OPEN",
                FailDesc = "电商平台承担手续费但是未开通手续费账户或者手续费账户被处罚",
                ChannelFailDesc = "电商平台承担手续费但是未开通手续费账户或者手续费账户被处罚",
            });

            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "PAYER_ACCOUNT_ABNORMAL",
                FailDesc = "资金出境方账户异常",
                ChannelFailDesc = "资金出境方账户异常",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "GOODS_INFO_ILLEGAL",
                FailDesc = "资金出境申请商品信息非法",
                ChannelFailDesc = "资金出境申请商品信息非法",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "FOREIGN_CURRENCY_NOT_SUPPORT",
                FailDesc = "不支持的币种类型，请换币种重试，目前仅支持八大币种：USD、HKD、JPY、EUR、GBP、CAD、AUD、SGD",
                ChannelFailDesc = "不支持的币种类型，请换币种重试，目前仅支持八大币种：USD、HKD、JPY、EUR、GBP、CAD、AUD、SGD",
            });
            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "PAYEE_INFO_ILLEGAL",
                FailDesc = "校验收款人信息失败",
                ChannelFailDesc = "校验收款人信息失败",
            });

            wxMerDict.Add(new FundOverseaFailReasonEntity()
            {
                FailCode = "PRESALE_INFO_ILLEGAL",
                FailDesc = "资金出境申请预售信息非法",
                ChannelFailDesc = "资金出境申请预售信息非法",
            });
            fundOverseaFailReasonDict.Add((int)Enum.PayChannel.WxPayNew, wxMerDict);
        }

        /// <summary>
        /// 根据渠道获取出境失败原因
        /// </summary>
        /// <param name="transferChannel"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public static string GetChannelFailReasonDescByFailCode(string failCode, int channel, bool isNeedPutTogether, string codeValue)
        {
            string reason = "";
            try
            {
                if (!string.IsNullOrEmpty(failCode))
                {
                    List<FundOverseaFailReasonEntity> channelFailReasonConst = null;

                    if (fundOverseaFailReasonDict.TryGetValue(channel, out channelFailReasonConst) && channelFailReasonConst.Any(p => p.FailCode == failCode))
                    {
                        reason = channelFailReasonConst.Where(p => p.FailCode == failCode).FirstOrDefault()?.ChannelFailDesc;
                        if (!string.IsNullOrEmpty(reason) && isNeedPutTogether)
                        {
                            reason += "(" + failCode;

                            if (!string.IsNullOrEmpty(codeValue))
                            {
                                reason += ":" + codeValue;
                            }
                            reason += ")";
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(codeValue) && isNeedPutTogether)
                        {
                            reason = failCode + "(" + codeValue + ")";
                        }
                        else
                        {
                            reason = failCode;
                        }
                    }
                }
            }
            catch { }
            return reason;
        }

    }

    /// <summary>
    /// 资金出境失败原因实体
    /// </summary>
    public class FundOverseaFailReasonEntity
    {
        /// <summary>
        /// 付款渠道类型
        /// </summary>
        public string FailCode { get; set; }

        /// <summary>
        /// 失败描述
        /// </summary>
        public string FailDesc { get; set; }
        /// <summary>
        /// 渠道失败描述
        /// </summary>
        public string ChannelFailDesc { get; set; }
    }
}

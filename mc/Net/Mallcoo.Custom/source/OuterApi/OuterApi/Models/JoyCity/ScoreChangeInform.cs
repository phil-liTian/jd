using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;

namespace OuterApi.Models.JoyCity
{
    public class ScoreChangeInformRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 交易方式(只接收1和2) - 1:消费  2:补录 3:调整 4:抵现 5:退货 6:退抵现
        /// </summary>
        public string biz { get; set; }
        /// <summary>
        /// 会员号 - 会员卡面号
        /// </summary>
        public string cardNo { get; set; }
        /// <summary>
        /// 单据号
        /// </summary>
        public string orderNo { get; set; }
        /// <summary>
        /// 订单金额 - 单位是元，退货是负数
        /// </summary>
        public string orderAmount { get; set; }
        /// <summary>
        /// 支付金额 - 单位是元，退货是负数
        /// </summary>
        public string payAmount { get; set; }
        /// <summary>
        /// 支付类型
        /// </summary>
        public string payType { get; set; }
        /// <summary>
        /// 支付信息 - 支付明细信息，具体参见示例
        /// </summary>
        [ParamAllowNullOrWhiteSpace]
        public string payment { get; set; }
        /// <summary>
        /// 项目ID - MA系统里的项目代码
        /// </summary>
        public string mall_id { get; set; }
        /// <summary>
        /// 交易店铺
        /// </summary>
        public string tradeTenantNo { get; set; }
        /// <summary>
        /// 交易时间 - UNIX时间戳，毫秒
        /// </summary>
        public string tradeTime { get; set; }
        /// <summary>
        /// 原单号 - 只有退货时才会上传此字段
        /// </summary>
        [ParamAllowNullOrWhiteSpace]
        public string refundOrderNo { get; set; }

        public string GetSearchKey()
        {
            return $"biz:{biz},mall_id:{mall_id},cardno:{cardNo},orderno:{orderNo}";
        }

        public override bool ParamValid()
        {
            var flag = base.ParamValid();
            if (flag == false)
            {
                return false;
            }
            if (Util.SignHelper.ParamValid(this) == false)
            {
                return false;
            }
            //if (!(biz.Equals("1") || biz.Equals("2")))
            //{
            //    return false;
            //}
            return true;
        }
    }

    public class ScoreChangeInformPaymentItemModel
    {
        /// <summary>
        /// 支付类型 35 支付宝，30 微信，1 其他 （1-10字符）
        /// </summary>
        public int type { get; set; }
        /// <summary>
        /// 支付码 1-50字符
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 交易笔数
        /// </summary>
        public int count { get; set; }
        /// <summary>
        /// 付款人标识
        /// </summary>
        public string buyer { get; set; }
        /// <summary>
        /// 支付金额 退款时为负数
        /// </summary>
        [JsonProperty("totalFee")]
        public double total_fee { get; set; }
        /// <summary>
        /// 优惠金额 仅作记录使用
        /// </summary>
        [JsonProperty("couponFee")]
        public double coupon_fee { get; set; }
        /// <summary>
        /// 用户实际支付金额 退款时为负数
        /// </summary>
        [JsonProperty("settleFee")]
        public double settle_fee { get; set; }
        /// <summary>
        /// 交易流水 支付宝、微信交易时返回的流水号
        /// </summary>
        [JsonProperty("tradeNo")]
        public string trade_no { get; set; }
        /// <summary>
        /// 交易时间 yyyy-mm-dd HH:ii:ss 支付宝、微信返回的交易时间
        /// </summary>
        [JsonProperty("tradeTime")]
        public DateTime trade_time { get; set; }
    }

    public class ScoreChangeInformResponse : JoyCityBaseResponseWithMsg
    {

    }
}
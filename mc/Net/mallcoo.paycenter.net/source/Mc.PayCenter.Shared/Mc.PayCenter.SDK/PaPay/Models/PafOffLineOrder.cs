using System;
using System.Linq;
using System.Runtime.Serialization;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Repository.IEntity;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    /// <summary>
    /// 平安付线下交易单
    /// </summary>
    [BsonIgnoreExtraElements]
    [DataContract]
    public class PafOffLineOrder : IEntity<String>
    {
        /// <summary>
        /// 平安付交易单号 主键
        /// </summary>
        [HttpParam("accessSeqNo")]
        [DataMember(Name = "accessSeqNo")]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        [HttpParam("version")]
        [DataMember(Name = "version")]
        public string Version { get; set; }
        /// <summary>
        /// 通知时间
        /// </summary>
        [HttpParam("noticeTime")]
        [DataMember(Name = "noticeTime")]
        public DateTime NoticeTime { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("merchantId")]
        [DataMember(Name = "merchantId")]
        public string MerchantId { get; set; }
        /// <summary>
        /// 业务场景
        /// </summary>
        [HttpParam("businessScene")]
        [DataMember(Name = "businessScene")]
        public string BussinessScene { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        [HttpParam("transType")]
        [DataMember(Name = "transType")]
        public string TransType { get; set; }
        /// <summary>
        /// 平安付订单号
        /// </summary>
        [HttpParam("tradeRefNo")]
        [DataMember(Name = "tradeRefNo")]
        public string TradeRefNo { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("mercOrderNo")]
        [DataMember(Name = "mercOrderNo")]
        public string MercOrderNo { get; set; }
        /// <summary>
        /// 交易创建时间
        /// </summary>
        [HttpParam("tradeCreateTime")]
        [DataMember(Name = "tradeCreateTime")]
        public DateTime TradeCreateTime { get; set; }
        /// <summary>
        /// 交易完成时间
        /// </summary>
        [HttpParam("tradeCompleteTime")]
        [DataMember(Name = "tradeCompleteTime")]
        public DateTime TradeCompleteTime { get; set; }
        /// <summary>
        /// 原商户订单号
        /// </summary>
        [HttpParam("origMerchOrderNo")]
        [DataMember(Name = "origMerchOrderNo")]
        public string OrigMerchOrderNo { get; set; }
        /// <summary>
        /// 原平安付订单号
        /// </summary>
        [HttpParam("origTradeRefNo")]
        [DataMember(Name = "origTradeRefNo")]
        public string OrigTradeRefNo { get; set; }
        /// <summary>
        /// 交易返回码
        /// </summary>
        [HttpParam("resultCode")]
        [DataMember(Name = "resultCode")]
        public string ResultCode { get; set; }
        /// <summary>
        /// 交易返回描述
        /// </summary>
        [HttpParam("resultMsg")]
        [DataMember(Name = "resultMsg")]
        public string ResultMsg { get; set; }
        /// <summary>
        /// 商户用户号（MC openuid）
        /// </summary>
        [HttpParam("mid")]
        [DataMember(Name = "mid")]
        public string Mid { get; set; }
        /// <summary>
        /// 平安付会员号
        /// </summary>
        [HttpParam("uid")]
        [DataMember(Name = "uid")]
        public string Uid { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        [HttpParam("orderAmount")]
        [DataMember(Name = "orderAmount")]
        public double OrderAmount { get; set; }
        /// <summary>
        /// 实际支付金额
        /// </summary>
        [HttpParam("buyerPayAmount")]
        [DataMember(Name = "buyerPayAmount")]
        public double BuyerPayAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        [HttpParam("benefitAmount")]
        [DataMember(Name = "benefitAmount")]
        public double BenefitAmount { get; set; }
        /// <summary>
        /// 商户优惠金额
        /// </summary>
        [HttpParam("merBenefitAmount")]
        [DataMember(Name = "merBenefitAmount")]
        public double MerBenefitAmount { get; set; }
        /// <summary>
        /// 开票金额
        /// </summary>
        [HttpParam("invoiceAmount")]
        [DataMember(Name = "invoiceAmount")]
        public double InvoiceAmount { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        [HttpParam("returnsAmount")]
        [DataMember(Name = "returnsAmount")]
        public double ReturnsAmount { get; set; }
        /// <summary>
        /// 实际退货金额
        /// </summary>
        [HttpParam("realReturnsAmount")]
        [DataMember(Name = "realReturnsAmount")]
        public double RealReturnsAmount { get; set; }
        /// <summary>
        /// 终端类型
        /// </summary>
        [HttpParam("terminalType")]
        [DataMember(Name = "terminalType")]
        public string TerminalType { get; set; }
        /// <summary>
        /// 终端编号
        /// </summary>
        [HttpParam("terminalNo")]
        [DataMember(Name = "terminalNo")]
        public string TerminalNo { get; set; }
        /// <summary>
        /// 凭证号
        /// </summary>
        [HttpParam("voucherNo")]
        [DataMember(Name = "voucherNo")]
        public string VoucherNo { get; set; }
        /// <summary>
        /// 系统参考号
        /// </summary>
        [HttpParam("sysRefId")]
        [DataMember(Name = "sysRefId")]
        public string SysRefId { get; set; }
        /// <summary>
        /// 门店名称
        /// </summary>
        [HttpParam("storeName")]
        [DataMember(Name = "storeName")]
        public string StoreName { get; set; }
        /// <summary>
        /// 门店编号
        /// </summary>
        [HttpParam("storeId")]
        [DataMember(Name = "storeId")]
        public string StoreId { get; set; }
        /// <summary>
        /// 外部操作员编号
        /// </summary>
        [HttpParam("outOperatorNo")]
        [DataMember(Name = "outOperatorNo")]
        public string OutOperatorNo { get; set; }
        /// <summary>
        /// 外部终端号
        /// </summary>
        [HttpParam("outTerminalNo")]
        [DataMember(Name = "outTerminalNo")]
        public string OutTerminalNo { get; set; }
        /// <summary>
        /// 外部门店号
        /// </summary>
        [HttpParam("outStoreId")]
        [DataMember(Name = "outStoreId")]
        public string OutStoreId { get; set; }
        /// <summary>
        /// 外部门店名称
        /// </summary>
        [HttpParam("outStoreName")]
        [DataMember(Name = "outStoreName")]
        public string OutStoreName { get; set; }

        /// <summary>
        /// 业务扩展域
        /// </summary>
        [HttpParam("businessExtendArea")]
        [DataMember(Name = "businessExtendArea")]
        public string BusinessExtendArea { get; set; }

        /// <summary>
        /// 签名信息
        /// </summary>
        [DataMember(Name = "signature")]
        public string Signature { get; set; }
        /// <summary>
        /// 整单终端类型列表
        /// </summary>
        static string[] CompletedTypes = { "00", "01", "03" };
        public ConsumeBonusTask ToTask(long mallid, long userid, long shopid)
        {
            var task = new ConsumeBonusTask
            {
                Amount = OrderAmount,
                DeviceID = OutTerminalNo,
                ShopId = shopid,
                MallID = mallid,
                RetryCount = 0,
                State = NotifyState.Watting,
                TradeTime = TradeCreateTime,
                TradeSerialNo = ID,
                UserID = userid,
                IsCompleted = string.IsNullOrWhiteSpace(TerminalType) || CompletedTypes.Contains(TerminalType),
                TradeNo = MercOrderNo,
                Channel = 1,
                ShopCode = StoreId,
            };
            if (!string.IsNullOrEmpty(BusinessExtendArea))
            {
                try
                {
                    var extend = JsonConvert.DeserializeObject<BusinessExtend>(BusinessExtendArea);

                    //如果是整单 且扩展字段积分标识不为1 且传入扩展字段 整单金额，则按整单金额积分 ，否则按平安付金额积分
                    if (task.IsCompleted && extend.PointFlag != "1" && extend.MercOrderAmt > 0)
                        task.Amount = extend.MercOrderAmt;
                }
                catch (Exception)
                {
                    //
                }
            }
            return task;
        }
    }
    [BsonIgnoreExtraElements]
    [DataContract]
    public class BusinessExtend
    {

        /// <summary>
        /// 业务扩展域
        /// </summary>
        [HttpParam("mercOrderAmt")]
        [DataMember(Name = "mercOrderAmt")]
        public double MercOrderAmt { get; set; }

        /// <summary>
        /// 业务扩展域
        /// </summary>
        [HttpParam("pointFlag")]
        [DataMember(Name = "pointFlag")]
        public string PointFlag { get; set; }
    }
}

using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 免密支付历史记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class NoSecPayHistory : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 支付渠道 
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string CarNumber { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 报文
        /// </summary>
        public string RequestInfo { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        public string ResponseInfo { get; set; }
        /// <summary>
        /// 错误结果信息
        /// </summary>
        public string ErrorMsg { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 请求类型(免密提交，支付状态查询，支付回调)
        /// </summary>
        public NoSecPayRequestType RequestType { get; set; }
        /// <summary>
        /// 返回结果类型(免密提交失败，免密提交成功，免密支付异常，订单超时支付,支付成功)
        /// </summary>
        public NoSecPayRspResultType RspResultType { get; set; }
        /// <summary>
        /// 耗时
        /// </summary>
        public double SpendMilliseconds { get; set; }
        /// <summary>
        /// 是否支付成功
        /// </summary>
        public bool IsSuccessPay { get; set; }
        /// <summary>
        /// 执行序列号
        /// </summary>
        public int ExecSortNum { get; set; }
    }
}

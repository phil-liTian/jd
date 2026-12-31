using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Coupon.Weixin.Entity.WX
{
    /// <summary>
    /// 微信接口调用记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxApiLog : IAutoIncr<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 接口地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 接口描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 调用方式
        /// </summary>
        public string Method { get; set; }
        /// <summary>
        /// 请求参数（Json字符串）
        /// </summary>
        public string Request { get; set; }
        /// <summary>
        /// 调用开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RequestTime { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 状态码
        /// </summary>
        public int? StatusCode { get; set; }
        /// <summary>
        /// 响应时长
        /// </summary>
        public double? TimeSpan { get; set; }
        /// <summary>
        /// 请求ID
        /// </summary>
        public string RequestId { get; set; }
        /// <summary>
        /// 返回值
        /// </summary>
        public string Response { get; set; }
        /// <summary>
        /// 返回头
        /// </summary>
        public string Header { get; set; }
        /// <summary>
        /// 响应时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ResponseTime { get; set; }
        /// <summary>
        /// 重试信息
        /// </summary>
        public string RetryMessage { get; set; }
        /// <summary>
        ///异常信息
        /// </summary>
        public string ExceptionInfo { get; set; }

        /// <summary>
        /// 微信接口类型
        /// </summary>

        public WxApiType APIType { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }
        /// <summary>
        /// 批次ID
        /// </summary>
        public string StockID { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public string CouponID { get; set; }
        /// <summary>
        /// 用户ID（猫酷用户）
        /// </summary>
        public long? UserID { get; set; }

        /// <summary>
        /// 用户ID（微信用户）
        /// </summary>
        public string OpenID { get; set; }
    }
}
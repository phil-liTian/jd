using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 享库存任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XKCUNTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public XKCUNTaskType TaskType { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 商品回调
        /// </summary>
        public XKCUNProductCallBack ProductCallBack { get; set; }

        /// <summary>
        /// 支付回调
        /// </summary>
        public XKCUNOrderPayCallBack OrderPayCallBack { get; set; }

        /// <summary>
        /// 券核销
        /// </summary>
        public XKCUNCodeVerifyNotification CodeVerifyNotification { get; set; }

        /// <summary>
        /// 退款回调
        /// </summary>
        public XKCUNRefundCallBack RefundCallBack { get; set; }

        /// <summary>
        /// 退款回调
        /// </summary>
        public XKCUNCodeSendNotification CodeSendNotification { get; set; }


        /// <summary>
        /// 任务执行信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public XKCUNTask()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            ExecuteCount = 0;
        }

    }

    /// <summary>
    /// 回调通用字段
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XKCUNBase
    {
        /// <summary>
        /// appid
        /// </summary>
        public string appid { get; set; }

        /// <summary>
        /// appsecret
        /// </summary>
        public string appsecret { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }

    }

    /// <summary>
    /// 商品回调
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XKCUNProductCallBack : XKCUNBase
    {
        /// <summary>
        /// 供应商商品id
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int stock_num { get; set; }

        /// <summary>
        /// 是否上架(1是，2否)
        /// </summary>
        public int goodsStatus { get; set; }

        /// <summary>
        /// 0商品回调1支付回调2出券回调3核销回调4退款回调
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 分销商商品id
        /// </summary>
        public string distribution_goods_id { get; set; }

        /// <summary>
        /// 上架时间
        /// </summary>
        public long uppertime { get; set; }

        /// <summary>
        /// 下架时间
        /// </summary>
        public long under_time { get; set; }
    }

    /// <summary>
    /// 支付回调
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XKCUNOrderPayCallBack : XKCUNBase
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 客戶订单编号
        /// </summary>
        public string third_order_id { get; set; }

        /// <summary>
        /// 0商品回调1支付回调2出券回调3核销回调4退款回调
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal pay_price { get; set; }

        /// <summary>
        /// 是否出票0未出票1已出票-1出票失败
        /// </summary>
        public int is_ticket { get; set; }

        /// <summary>
        /// 核销码
        /// </summary>
        public List<string> code { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string msg { get; set; }
    }

    /// <summary>
    /// 券核销
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XKCUNCodeVerifyNotification : XKCUNBase
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 客戶订单编号
        /// </summary>
        public string third_order_id { get; set; }

        /// <summary>
        /// 0商品回调1支付回调2出券回调3核销回调4退款回调
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 核销码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string msg { get; set; }
    }

    /// <summary>
    /// 退款回调
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XKCUNRefundCallBack : XKCUNBase
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 客戶订单编号
        /// </summary>
        public string third_order_id { get; set; }

        /// <summary>
        /// 0商品回调1支付回调2出券回调3核销回调4退款回调
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string refund_no { get; set; }

        /// <summary>
        /// 退款状态10同意 20不同意
        /// </summary>
        public int audi_state { get; set; }

        /// <summary>
        /// 核销码
        /// </summary>
        public List<string> code { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string msg { get; set; }
    }

    /// <summary>
    /// 出券通知
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XKCUNCodeSendNotification : XKCUNBase
    {

        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }


        /// <summary>
        /// 客戶订单编号
        /// </summary>
        public string third_order_id { get; set; }


        /// <summary>
        /// 0商品回调1支付回调2出券回调3核销回调4退款回调
        /// </summary>
        public int status { get; set; }


        public List<CodeDto> code { get; set; }

        public string msg { get; set; }
    }

    /// <summary>
    /// 券码相关信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CodeDto {

        /// <summary>
        /// 出票券码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 券码链接
        /// </summary>
        public string code_url { get; set; }
    }
}

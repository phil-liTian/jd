using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.PayChannels
{
    /// <summary>
    /// 账号地址配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UrlRouteConfig : BaseSetting, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 渠道的英文说明
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// Host地址
        /// </summary>
        public string Host { get; set; }

        public int ChannelEnum { get; set; }

        /// <summary>
        /// 使用地址路由，关键字段
        /// 这个开关直接影响支付中心切换新的渠道
        /// </summary>
        public bool UseUrlRoute { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<AccountUrl> AccountUrlList { get; set; }
    }

    public class AccountUrl
    {
        /// <summary>
        /// 事件类型
        /// </summary>
        public AccountRouteEventType AccountRouteUrlType { get; set; }

        /// <summary>
        /// 路径地址，可以为空表示不支持
        /// </summary>
        public string Url { get; set; }
    }

    /// <summary>
    /// 事件类型
    /// </summary>
    public enum AccountRouteEventType
    {
        [Description("预下单")]
        UnifiedOrder = 1,
        [Description("订单查询")]
        OrderQuery = 2,
        [Description("支付回调")]
        PayCallback = 3,
        [Description("退款")]
        RefundOrder = 4,
        [Description("退款查询")]
        RefundOrderQuery = 5,
        [Description("退款回调")]
        RefundCallback = 6,
        [Description("定时心跳")]
        ChannelTimingInvoke = 7
    }
}

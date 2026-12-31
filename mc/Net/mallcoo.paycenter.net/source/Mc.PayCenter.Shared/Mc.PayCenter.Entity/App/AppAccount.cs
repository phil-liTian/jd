using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.Entity.App
{
    /// <summary>
    /// 应用账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppAccount : IEntity<int>
    {
        public AppAccount()
        {
            IsPrePublish = false;
            //NotifyExceptionPay = false;
        }

        /// <summary>
        /// 应用编号
        /// </summary>
        [BsonId]
        public int ID { get; set; }
        /// <summary>
        /// 应用名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 应用秘钥
        /// </summary>
        public string AppSecret { get; set; }
        /// <summary>
        /// 支付回调域名
        /// </summary>
        public string PayNotifyHost { get; set; }
        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string PayNotifyUri { get; set; }
        /// <summary>
        /// 退款回调域名
        /// </summary>
        public string RefundNotifyHost { get; set; }
        /// <summary>
        /// 退款回调地址
        /// </summary>
        public string RefundNotifyUri { get; set; }

        /// <summary>
        /// 订单详情地址
        /// </summary>
        public string OrderDetailUrl { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdateUserId { get; set; }
        /// <summary>
        /// 操作人名字
        /// </summary>
        public string UpdateUserName { get; set; }

        /// <summary>
        /// 业务是否需要接受失败通知，默认是false
        /// </summary>
        public bool NotifyExceptionPay { get; set; }

        /// <summary>
        /// 支付中心失败是否回滚相关金额数据
        /// 回滚目前包括：锁定支付可回退金额，锁定补差回退金额
        /// </summary>
        public bool PayCenterRoolbackFund { get; set; }

        ///// <summary>
        ///// 异常支付通知域名
        ///// </summary>
        //public string ExceptionNotifyHost { get; set; }
        ///// <summary>
        ///// 异常支付通知地址
        ///// </summary>
        //public string ExceptionNotifyUri { get; set; }
        ///// <summary>
        ///// 异常支付是否通知应用系统
        ///// </summary>
        //public bool NotifyExceptionPay { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 是否预发布
        /// </summary>
        public bool IsPrePublish { get; set; }
        /// <summary>
        /// 生成的支付单抬头
        /// </summary>
        public string IdPre { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<long> MallIds  { get; set; }
        /// <summary>
        /// 应用账号类型
        /// </summary>
        public AppAccountType Type { get; set; }
    }
}

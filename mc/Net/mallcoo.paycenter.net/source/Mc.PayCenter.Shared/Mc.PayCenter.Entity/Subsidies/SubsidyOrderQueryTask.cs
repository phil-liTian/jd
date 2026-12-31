using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Subsidies
{
    /// <summary>
    /// 补差结果查询任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyOrderQueryTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 补差单Id
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 支付单Id
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 补差金额
        /// </summary>
        public long Amount { get; set; }
        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string SPMchNo { get; set; }

        /// <summary>
        /// 二级商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 分账方商户号
        /// </summary>
        public string FinancedMchNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 支付交易流水号
        /// </summary>
        public string Transaction { get; set; }

        /// <summary>
        /// 补差业务
        /// </summary>
        public SubsidyBusiness SubsidyBusiness { get; set; }

        /// <summary>
        /// 补差使用的资金池，根据不同的支付渠道使用不同的资金池
        /// </summary>
        public SubsidyPlatform SubsidyPlatform { get; set; }

        /// <summary>
        /// 发起人，默认是0
        /// </summary>
        public long CreatorId { get; set; }

        /// <summary>
        /// 创建人，默认支付中心，或者跟上业务
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public long RetryCount { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        public override string GetSerchKey()
        {
            return ID;
        }
    }
}

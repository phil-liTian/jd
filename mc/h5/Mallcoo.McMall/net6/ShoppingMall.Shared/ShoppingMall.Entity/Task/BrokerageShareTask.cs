using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Task
{
    /// <summary>
    /// 佣金分账任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BrokerageShareTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单号（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 分销状态 1|未开始 2|开始 3| 结束
        /// </summary>
        public int ShareStatus { get; set; }

        /// <summary>
        /// 分账时间， C端订单确认收货或者系统自动确认收货的时间+15days（维权期）
        /// </summary>
        public DateTime ShareTime { get; set; }

        /// <summary>
        /// 分账方集合（可能一笔订单向多方分账，比如：平台抽佣5%，商场抽佣3%）
        /// </summary>
        public List<ShareTeam> ShareTeamList { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 是否处理成功（true：处理成功，false：处理失败）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 分佣方
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShareTeam
    {
        /// <summary>
        /// 分佣类别：1|平台，2|商场，3|VOP
        /// </summary>
        public int ShareType { get; set; }

        #region 配置信息（创建任务时记录）
        /// <summary>
        /// 分账比例
        /// </summary>
        public double ShareRate { get; set; }

        /// <summary>
        /// 分帐方账户
        /// </summary>
        public string ShareAccount { get; set; }
        #endregion

        /// <summary>
        /// 分账金额
        /// </summary>
        public double ShareAmount { get; set; }

        /// <summary>
        /// 分账订单号
        /// </summary>
        public string ShareOrderNo { get; set; }

        /// <summary>
        /// 分账支付单ID
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 分销方处理状态（1：待处理，2：成功，3：失败）
        /// </summary>
        public int TeamStatus { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回参数
        /// </summary>
        public string Response { get; set; }
    }
}

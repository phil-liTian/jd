using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 第三方订单自主购买任务表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ThirdPartyOrderBuyTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方来源
        /// </summary>
        public ProductSource3TP ProductSource3TPP { get; set; }

        /// <summary>
        /// 生成订单推送类别
        /// 下单 | 1   则推送销售单
        /// 退单 | 2   则撤销销售单（申请退款使用）
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 执行次数（用于第三方接口重复调用）
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public OrderBuyTaskStatus OrderBuyTaskStatus { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 任务计划执行时间（无值或小于当前时间则表示立即执行，否则在指定计划时间执行）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExplainTime { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        public ThirdPartyOrderBuyTask()
        {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            OrderMode = OrderMode.Order;
            ExcuteCount = 0;
            OrderBuyTaskStatus = OrderBuyTaskStatus.Created;
        }
    }
}

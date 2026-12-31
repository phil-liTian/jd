using Mallcoo.Lib.Enum;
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
    /// 券回滚任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponRollbackTask : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string OrderTradNo { get; set; }

        /// <summary>
        /// 订单Id
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 订单明细Id
        /// </summary>
        public long OrderDetailId { get; set; }

        /// <summary>
        /// 券信息 空为整笔交易单退券 有值表示退订单中的部分券
        /// </summary>
        public List<CouponItem> Coupons { get; set; }


        /// <summary>
        /// 次数
        /// </summary>
        public int Timce { get; set; }

       
        /// <summary>
        /// 错误信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Status Status { get; set; }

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

        public CouponRollbackTask()
        {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
            UpdateTime = DateTime.Now;
        }
    }

    public class CouponItem
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }
}

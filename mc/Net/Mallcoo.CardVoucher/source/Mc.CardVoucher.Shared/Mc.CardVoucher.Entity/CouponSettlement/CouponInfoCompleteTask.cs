using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.CouponSettlement
{
    /// <summary>
    /// 券明细结算信息补全任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponInfoCompleteTask : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 结算状态（SettlementStatus枚举，1|核销，2|撤销核销）
        /// </summary>
        public int SettlementStatus { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        #region 操作相关信息
        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 核销名称
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销商场ID
        /// </summary>
        public long OperatorMallID { get; set; }
        #endregion

        /// <summary>
        /// 任务状态（TaskStatusEnum枚举，1|等待执行）
        /// </summary>
        public int TaskStatus;

        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 任务下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExecTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}

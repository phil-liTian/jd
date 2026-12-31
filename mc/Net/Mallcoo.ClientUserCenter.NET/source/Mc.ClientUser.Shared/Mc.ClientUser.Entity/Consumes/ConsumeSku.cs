using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Entity.Consumes
{
    /// <summary>
    /// 消费Sku
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsumeSku : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 消费单ID
        /// </summary>
        public long ConsumeID { get; set; }
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuNumber { get; set; }
        /// <summary>
        /// 商品类别
        /// </summary>
        public string ShopType { get; set; }
        /// <summary>
        /// 商品单价
        /// </summary>
        public double ShopUnitCost { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public double ShopNumber { get; set; }
        /// <summary>
        /// 总价（原价）
        /// </summary>
        public double ShopTotalPrice { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountsAmount { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public double DealWithAmount { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ConsumeSku()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}

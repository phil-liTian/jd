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
    /// 分销商品统计表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DistributionSku : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 分销员编号
        /// </summary>
        public string DistributerNo { get; set; }
        
        /// <summary>
        /// 分销商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 分销商品规格属性IDs
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 购买总数量
        /// </summary>
        public long BuyQuantity { get; set; }


        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public DistributionSku()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
        }
    }
}

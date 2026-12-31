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
    /// 分销内容表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DistributionItem : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 开始时间 - 冗余字段，方便猫管家排序
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime STime { get; set; }

        /// <summary>
        /// 结束时间- 冗余字段，方便猫管家排序
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ETime { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
        
        /// <summary>
        /// 商品名称 -冗余展示
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 商品规格属性ID
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品规格名称 -冗余展示
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品规格ID
        /// </summary>
        public long ProductSpecID { get; set; }

        /// <summary>
        /// 佣金比例
        /// </summary>
        public double DItemRate { get; set; }

        /// <summary>
        /// 佣金金额
        /// </summary>
        public decimal DItemAmount { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnLine { get; set; }

        /// <summary>
        /// 分销活动类型
        /// </summary>
        public DisActivityType DisActivityType { get; set; }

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
        public DistributionItem()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
        }
    }
}

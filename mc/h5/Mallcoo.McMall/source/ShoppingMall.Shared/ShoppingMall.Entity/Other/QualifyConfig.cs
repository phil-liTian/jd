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
    /// 资质管理
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QualifyConfig: BaseEntity,Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 资质类型
        /// </summary>
        public QualifyType Type { get; set; }

        /// <summary>
        /// 是否开启前端展示
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// 资质内容
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public QualifyConfig() {
            MallId = 0;
            ShopId = 0;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}

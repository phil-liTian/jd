using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 京东开普勒Sku
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JDCPTSku : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// SKu ID
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// Sku Name
        /// </summary>
        public string skuName { get; set; }

        /// <summary>
        /// 主图
        /// </summary>
        public string mainImg { get; set; }

        /// <summary>
        /// 分类1
        /// </summary>
        public string firstCategoryName { get; set; }

        /// <summary>
        /// 分类2
        /// </summary>
        public string secondCategoryName { get; set; }

        /// <summary>
        /// 分类3
        /// </summary>
        public string thirdCategoryName { get; set; }

        /// <summary>
        /// 状态： 商品信息变更MQ通知过来，如果是删除、下架状态，该条数据需要同步删除
        /// </summary>
        public Status Status { get; set; }

    }
}

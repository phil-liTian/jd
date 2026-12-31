using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductStatistics : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 销售数
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 点赞总数
        /// </summary>
        public long PraiseCount { get; set; }

        /// <summary>
        /// 收藏总数
        /// </summary>
        public long FavoriteCount { get; set; }

        /// <summary>
        /// 评论总数
        /// </summary>
        public int CommentCount { get; set; }

        /// <summary>
        /// 分享总数
        /// </summary>
        public int SharedCount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ProductStatistics()
        { }
    }
}

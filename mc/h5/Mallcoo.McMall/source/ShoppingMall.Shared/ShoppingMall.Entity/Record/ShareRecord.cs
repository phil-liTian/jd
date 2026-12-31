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
    /// 分享记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShareRecord : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 记录目标Id
        /// </summary>
        public long TargetId { get; set; }

        /// <summary>
        /// 记录目标item Id
        /// </summary>
        public string TargetItemId { get; set; }

        /// <summary>
        /// 分享来源 1普通分享 2海报分享
        /// </summary>
        public ShareSourceType ShareSource { get; set; }

        /// <summary>
        /// uid 
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 分享类型
        /// </summary>
        public ShareTypeEnum ShareType { get; set; }

        /// <summary>
        /// 是否已推送
        /// </summary>
        public bool Pushed { get; set; }

        /// <summary>
        /// 分享时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 分享时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public ShareRecord()
        {
            this.CreateTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
            this.ShareType = ShareTypeEnum.Product;
        }
    }
}

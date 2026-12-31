using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Agreement
{
    [BsonIgnoreExtraElements]
    public class MallAgreement : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 协议标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 协议内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 商户确认记录
        /// </summary>
        public List<ShopRecord> Records { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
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
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

    }

    [BsonIgnoreExtraElements]
    public class ShopRecord
    {

        public long ShopId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

    }

}

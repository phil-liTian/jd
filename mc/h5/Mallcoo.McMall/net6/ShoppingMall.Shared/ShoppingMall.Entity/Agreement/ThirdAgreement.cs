using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 第三方协议
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdAgreement : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        public ThirdAgreement()
        {
        }

        public ThirdAgreement(string content, ThirdApiType type,long uid,string userName)
        {
            Content = content;
            Type = type;
            Creator = Updator = userName;
            CreatorID = UpdatorID = uid;
        }



        /// <summary>
        ///主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 协议内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 协议类型
        /// </summary>
        public ThirdApiType Type { get; set; }
    }
}

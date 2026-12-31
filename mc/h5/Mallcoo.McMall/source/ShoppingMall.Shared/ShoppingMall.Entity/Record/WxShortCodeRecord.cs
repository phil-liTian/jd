using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Record
{
    /// <summary>
    /// 微信小程序 生成太阳码 记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxShortCodeRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 唯一 id   16位 MD5加密 
        /// </summary>
        public string UniqueId { get; set; }

        /// <summary>
        /// 微信小程序太阳码图片 base64格式 
        /// </summary>
        public string ImgUrl { get; set; }


        /// <summary>
        /// 备注 生成UniqueId 参数备注
        /// 如生成商品详情太阳码 AppId_ProductId_PropertyValueIds_ChannelCode
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 过期时间 当前时间 11个月
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public WxShortCodeRecord() {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ExpireTime = DateTime.Now.AddMonths(11);
        }
    }
}

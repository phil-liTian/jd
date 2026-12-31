using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 直播商品
    /// </summary>
    [BsonIgnoreExtraElements]
    public class LiveGoods : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 业务系统Id
        /// </summary>
        public string System { get; set; }

        /// <summary>
        /// 业务数据Id
        /// </summary>
        public long BussinessId { get; set; }

        /// <summary>
        /// 微信返回的商品Id
        /// </summary>
        public long GoodsId { get; set; }

        /// <summary>
        /// 微信返回的审核Id，导入的数据，属性没值
        /// </summary>
        public long AuditId { get; set; }

        /// <summary>
        /// 审核状态，0：未审核，1：审核中，2:审核通过，3审核失败
        /// </summary>
        public LiveGoodsAuditStatus AuditStatus { get; set; }

        /// <summary>
        /// 传入的图片地址,导入的数据，属性没值
        /// </summary>
        public string CoverImageFileUrl { get; set; }

        /// <summary>
        /// 传入图片生成的MediaId，导入的数据，属性没值，用来传给微信服务器生成对应的图片地址CoverImgUrl
        /// </summary>
        public string CoverImgMediaId { get; set; }

        /// <summary>
        /// 微信服务器生成的图片地址
        /// </summary>
        public string CoverImgUrl { get; set; }

        public string Name { get; set; }

        public int PriceType { get; set; }

        public double Price { get; set; }

        public double Price2 { get; set; }

        public string Url { get; set; }

        public LiveGoodsThirdPartyTag ThirdPartyTag { get; set; }
    }
}

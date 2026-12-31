using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity.ShortCode
{
    /// <summary>
    /// 绑定的二维码
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BindQrCode : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 页面跳转地址
        /// </summary>
        public string RedirectPage { get; set; }

        /// <summary>
        /// 路由地址
        /// </summary>
        public string RouteUrl { get; set; }

        /// <summary>
        /// 路由规则ID
        /// </summary>
        public string RouteGroup { get; set; }

        /// <summary>
        /// 小程序类型
        /// </summary>
        public MiniAppType MiniAppType { get; set; }

        /// <summary>
        /// 这个id表示后台设置的业务ID，根据此ID关联相关业务
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 小程序APPID
        /// </summary>
        public string AppId { get; set; }
    }
}

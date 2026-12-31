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
    /// 通用码
    /// </summary>
    [BsonIgnoreExtraElements]
    public  class UniversalCode : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 路由地址
        /// </summary>
        public string RouteUrl { get; set; }
        /// <summary>
        /// 小程序wxAPPID
        /// </summary>
        public string WxMiniAppId { get; set; }
        /// <summary>
        /// 支付宝AppID
        /// </summary>
        public string AliMiniAppId { get; set; }
        /// <summary>
        /// 路由规则ID
        /// </summary>
        public string AliRouteGroup { get; set; }
    }
}

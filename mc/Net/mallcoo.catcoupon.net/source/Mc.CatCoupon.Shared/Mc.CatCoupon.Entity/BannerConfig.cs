using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 猫管家的Banner配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BannerConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// MallId
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 环境
        /// </summary>
        public MenuChannel Source { get; set; }

        /// <summary>
        /// 跳转类型
        /// </summary>
        public MenuChannel RedirectType { get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 小程序配置
        /// </summary>
        public MiniAppConfig MiniAppConfig { get; set; }

        /// <summary>
        /// 小程序title，可能会用来做埋点
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 去掉的mallid
        /// </summary>
        public List<long> ExceptMallIds { get; set; }
    }

    /// <summary>
    /// 小程序参数配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MiniAppConfig
    {
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 小程序跳转Path
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 扩展字段
        /// </summary>
        public string ExtraData { get; set; }
    }
}

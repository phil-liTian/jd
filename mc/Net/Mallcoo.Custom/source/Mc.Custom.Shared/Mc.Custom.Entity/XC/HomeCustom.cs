using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 新城小程序定制首页
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WYHomeCustom:LBaseMPEntity
    {
        /// <summary>
        /// 轮播图
        /// </summary>
        public List<Banner> Banners { get; set; }
        /// <summary>
        ///圆形图标
        /// </summary>
        public List<CircleIcon> CircleIcons { get; set; }
        /// <summary>
        /// 品牌推荐||精彩活动
        /// </summary>
        public List<SquareIcon> SquareIcons { get; set; }

        /// <summary>
        /// 首页广告
        /// </summary>
        public List<ADIcon> ADIcons { get; set; }

        /// <summary>
        /// 浮动图标
        /// </summary>
        public FloatIcon FloatIcon { get; set; }
    }
    /// <summary>
    /// 图片附加信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ImageInfo
    {
        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl { get; set; }
        
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
        /// <summary>
        /// 小程序ID
        /// </summary>
        public string WeAppAppId{ get; set; }
        /// <summary>
        /// 小程序path
        /// </summary>
        public string WeAppPath { get; set; }
        /// <summary>
        /// 小程序extraData
        /// </summary>
        public string WeAppExtraData { get; set; }
        /// <summary>
        /// 名称
        /// </summary>

        public string Title { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    /// <summary>
    /// 轮播图
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Banner: ImageInfo
    {
    }
    /// <summary>
    /// 圆形图标
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CircleIcon: ImageInfo
    {
    }
    /// <summary>
    /// 品牌推荐||精彩活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SquareIcon : ImageInfo
    {
    }
    /// <summary>
    /// 首页广告
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ADIcon : ImageInfo
    {
    }
    [BsonIgnoreExtraElements]
    public class FloatIcon : ImageInfo
    {
        /// <summary>
        /// 二维码图片地址
        /// </summary>
        public string QrCode { get; set; }
        /// <summary>
        /// 是否显示浮动图标
        /// </summary>

        public bool IsShow { get; set; }
    }
}

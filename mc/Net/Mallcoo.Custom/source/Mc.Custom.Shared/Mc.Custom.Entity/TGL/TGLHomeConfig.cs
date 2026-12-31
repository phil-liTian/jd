using Mc.Custom.Enum.TGL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 太古里小程序定制首页
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TGLHomeConfig:LBaseMPEntity
    {

        /// <summary>
        /// 首页 GIF 功能
        /// </summary>
        public List<HomeIcon> GIFIcons { get; set; }
        /// <summary>
        /// 首页 积分换礼 功能配置
        /// </summary>
        public List<HomeIcon> GiftIcons { get; set; }

        /// <summary>
        ///  首页 物质精神 功能配置
        /// </summary>
        public List<HomeIcon> GoodsListIcons { get; set; }

        /// <summary>
        /// Tips
        /// </summary>
        public TipsModel TipsModel { get; set; }

        /// <summary>
        /// 轮播图
        /// </summary>
        public List<HomeIcon> Banners { get; set; }

        /// <summary>
        /// 文章咨询
        /// </summary>
        public List<HomeIcon> Articles { get; set; }

        /// <summary>
        /// 服务配置
        /// </summary>
        public List<HomeIcon> ServiceIcons { get; set; }

        /// <summary>
        /// 首页个人中心配置
        /// </summary>
        public List<HomeIcon> CenterIcons { get; set; }

        /// <summary>
        /// 积分认购列表头图
        /// </summary>
        public string GoodsTopImage { get; set; }

        /// <summary>
        /// 个人中心页面配置
        /// </summary>
        public List<HomeIcon> CenterConfig { get; set; }

        ///// <summary>
        /////圆形图标
        ///// </summary>
        //public List<CircleIcon> CircleIcons { get; set; }
        ///// <summary>
        ///// 品牌推荐||精彩活动
        ///// </summary>
        //public List<SquareIcon> SquareIcons { get; set; }
        ///// <summary>
        ///// 浮动图标
        ///// </summary>
        //public FloatIcon FloatIcon { get; set; }


        /// <summary>
        /// 小程序转发分享内容
        /// </summary>
        public ShareContent UserShareContent { get; set; }

    }


    public class ShareContent
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 海报
        /// </summary>
        public string Poster { get; set; }
    }



    /// <summary>
    /// 图片附加信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ImageInfo
    {
        ///// <summary>
        ///// 首页配置模块类型
        ///// </summary>
        //public HomeModelType ModelType { get; set; }
        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl2 { get; set; }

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
        //public int Rank { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        //public string Remark { get; set; }
    }


    /// <summary>
    /// 首页图片及功能
    /// </summary>
    [BsonIgnoreExtraElements]
    public class HomeIcon : ImageInfo
    {
    }
    /// <summary>
    /// 首页 GIF 功能
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GIFIcon : ImageInfo
    {
    }
    /// <summary>
    /// 首页 积分换礼 功能配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GiftIcon : ImageInfo
    {
    }
    /// <summary>
    /// 首页 物质精神 功能配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GoodsListIcon : ImageInfo
    {
    }

    /// <summary>
    /// Tips
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TipsModel
    {
        /// <summary>
        /// 图片链接
        /// </summary>
        public string TipsIcon { get; set; }
 
        /// <summary>
        /// 提示文案
        /// </summary>
        public string TipsText { get; set; }

    }

    /// <summary>
    /// 轮播图
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Banner: ImageInfo
    {
    }
    /// <summary>
    /// 文章资讯
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ArticleIcon : ImageInfo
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

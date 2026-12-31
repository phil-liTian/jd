using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class HomeConfig
    {
        /// <summary>
        /// 轮播图
        /// </summary>
        public List<ImageInfo> Banners { get; set; }
        /// <summary>
        ///圆形图标
        /// </summary>
        public List<ImageInfo> CircleIcons { get; set; }
        /// <summary>
        /// 品牌推荐||精彩活动
        /// </summary>
        public List<ImageInfo> SquareIcons { get; set; }
        /// <summary>
        /// 广告位
        /// </summary>
        public List<ImageInfo> AdIcons { get; set; }
        /// <summary>
        /// 浮动图标
        /// </summary>
        public FloatIcon FloatIcon { get; set; }
    }

    /// <summary>
    /// 图片附加信息
    /// </summary>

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
        /// 名称
        /// </summary>

        public string Title { get; set; }
    }
    public class FloatIcon : ImageInfo
    {
        /// <summary>
        /// 二维码图片地址
        /// </summary>
        public string QrCode { get; set; }
        /// <summary>
        /// 是否展示
        /// </summary>
        public bool IsShow { get; set; }
    }
}

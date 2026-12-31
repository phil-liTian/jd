using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取主题配置信息
    /// </summary>
    public class GetTitleConfigModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 主题缩略图地址
        /// </summary>
        public string ThumbImg { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }


        /// <summary>
        /// 初始使用人数
        /// </summary>
        public long InitialUsedCount { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 酒标
        /// </summary>
        public List<TitleLabelModel> Labels { get; set; }
        /// <summary>
        /// 酒标背景
        /// </summary>
        public List<TitleLabelModel> LabelBacks { get; set; }
    }

    /// <summary>
    /// 绑定酒标相关
    /// </summary>
    public class TitleLabelModel {

        /// <summary>
        /// 酒标配置ID
        /// </summary>
        public long LabelConfigID { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 酒标展示图片
        /// </summary>
        public string ImgUrl { get; set; }
    }
}

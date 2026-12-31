using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存主题配置
    /// </summary>
    public class SaveCustomTitleRequest
    {

        /// <summary>
        /// 主题配置ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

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
        /// 实际使用人数
        /// </summary>
        public long UsedCount { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int? Sort { get; set; }

        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }

        /// <summary>
        /// 状态 1 草稿 10 下架 20 上架
        /// </summary>
        public CustomTitleConfigStatus ConfigStatus { get; set; }

        /// <summary>
        /// 绑定酒标ID 集合
        /// </summary>
        public List<CustomLabelModel> Labels { get; set; }

        /// <summary>
        /// 绑定酒标背景ID 集合
        /// </summary>
        public List<CustomLabelModel> LabelBacks { get; set; }

    }

    /// <summary>
    /// 酒标相关配置
    /// </summary>
    public class CustomLabelModel {

        /// <summary>
        /// 酒标配置ID
        /// </summary>
        public long LabelConfigID { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }
    }
   
}

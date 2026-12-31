using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    public class WishesModel
    {
        /// <summary>
        /// 配置Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 主题文字
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 主题字体
        /// </summary>
        public string TitleTypeface { get; set; }

        /// <summary>
        /// 寄语内容字体
        /// </summary>
        public string ContentTypeface { get; set; }

        /// <summary>
        /// 寄语字体大小
        /// </summary>
        public string ContentSize { get; set; }

        /// <summary>
        /// 正面效果图
        /// </summary>
        public string FrontEffectPhoto { get; set; }

        /// <summary>
        /// 背面效果图
        /// </summary>
        public string BackEffectPhoto { get; set; }
    }

    public class SizeAttributeModel
    {
        /// <summary>
        /// 尺寸类型
        /// </summary>
        public SizeTypeEnum Type { get; set; }

        /// <summary>
        /// 高 /mm
        /// </summary>
        public string Height { get; set; }

        /// <summary>
        /// 宽 /mm
        /// </summary>
        public string Width { get; set; }

        /// <summary>
        /// 距离顶部距离 /mm
        /// </summary>
        public string Top { get; set; }

        /// <summary>
        /// 左边缘与酒瓶左侧距离 /mm
        /// </summary>
        public string Left { get; set; }
    }

    public class ColorAttributeModel
    {
        /// <summary>
        /// 类型
        /// </summary>
        public ColorTypeEnum Type { get; set; }

        /// <summary>
        /// 大小
        /// </summary>
        public string Size { get; set; }

        /// <summary>
        /// 字数限制
        /// </summary>
        public int Limit { get; set; }

        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// 字体
        /// </summary>
        public string Font { get; set; }
    }
}

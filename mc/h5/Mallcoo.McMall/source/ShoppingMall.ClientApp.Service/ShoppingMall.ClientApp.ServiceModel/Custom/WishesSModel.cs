
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    public class WishesSModel
    {
        /// <summary>
        /// 配置Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 主标题示例
        /// </summary>
        public string MainTitleExample { get; set; }

        /// <summary>
        /// 副标题示例
        /// </summary>
        public string SubTitleExample { get; set; }

        /// <summary>
        /// 正面效果图
        /// </summary>
        public string FrontEffectPhoto { get; set; }

        /// <summary>
        /// 背面效果图
        /// </summary>
        public string BackEffectPhoto { get; set; }

        /// <summary>
        /// 尺寸
        /// </summary>
        public List<SizeAttributeSModel> SizeAttr { get; set; }

        /// <summary>
        /// 字体与颜色
        /// </summary>
        public List<ColorAttributeSModel> ColorAttr { get; set; }

    }

    public class SizeAttributeSModel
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

    public class ColorAttributeSModel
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

        /// <summary>
        /// 文字水平位置
        /// </summary>
        public string TextAlign { get; set; }

        /// <summary>
        /// 文字垂直位置
        /// </summary>
        public string VerticalAlign { get; set; }
    }
}

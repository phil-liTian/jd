using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取定制活动数据接口出参
    /// </summary>
    public class GetCustomActivityDto
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 定制预计总耗时
        /// </summary>
        public int EstimateTime { get; set; }

        /// <summary>
        /// 下单提醒文案
        /// </summary>
        public string Tips { get; set; }

        /// <summary>
        /// 酒体说明
        /// </summary>
        public string WineBodyDesc { get; set; }

        /// <summary>
        /// 售后服务政策说明
        /// </summary>
        public string AfterSalePolicy { get; set; }

        /// <summary>
        /// 批次号说明
        /// </summary>
        public string BatchDesc { get; set; }

        /// <summary>
        /// 是否支持寄存
        /// </summary>
        public bool IsDeposit { get; set; }

        /// <summary>
        /// 是否支持转赠
        /// </summary>
        public bool IsGift { get; set; }

        /// <summary>
        /// 酒体头图
        /// </summary>
        public string WineBodyImg { get; set; }

        /// <summary>
        /// 风味头图
        /// </summary>
        public string RelishImg { get; set; }

        /// <summary>
        /// 配置规则信息
        /// </summary>
        public List<CustomConfigDto> ConfigList { get; set; }

        /// <summary>
        /// 寄语配置
        /// </summary>
        public List<CustomWishConfigDto> CustomWishConfigList { get; set; }
    }

    /// <summary>
    /// 配置规则信息
    /// </summary>
    public class CustomConfigDto
    {
        public long ID { get; set; }


        /// <summary>
        /// 定制类型
        /// </summary>
        public CustomConfigType Type { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Id  product_property_value表ID
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 属性1
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 属性2
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 属性3
        /// </summary>
        public string Property3 { get; set; }

        /// <summary>
        /// 属性4
        /// </summary>
        public string Property4 { get; set; }

        /// <summary>
        /// 图片1
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 图片2
        /// </summary>
        public string Photo2 { get; set; }

        /// <summary>
        /// skuID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 尺寸
        /// </summary>
        public List<SizeAttribute> SizeAttr { get; set; }

        /// <summary>
        /// 字体与颜色
        /// </summary>
        public List<ColorAttribute> ColorAttr { get; set; }
    }

    /// <summary>
    /// 寄语文案配置
    /// </summary>
    public class CustomWishConfigDto
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 寄语示例
        /// </summary>
        public string Content { get; set; }
    }
}

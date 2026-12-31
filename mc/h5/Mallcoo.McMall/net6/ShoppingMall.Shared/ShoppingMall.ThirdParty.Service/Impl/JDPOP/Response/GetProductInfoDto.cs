using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Response
{
    /// <summary>
    /// 获取商品详细接口
    /// </summary>
    public class GetProductInfoDto
    {
        /// <summary>
        /// 扩展属性
        /// </summary>
        [JsonProperty(PropertyName = "extAtts")]
        public List<ExtAtt> ExtAtts { get; set; }

        /// <summary>
        /// 图片信息
        /// </summary>
        [JsonProperty(PropertyName = "imageInfos")]
        public List<ImageInfo> ImageInfos { get; set; }

        /// <summary>
        /// skuId
        /// </summary>

        [JsonProperty(PropertyName = "skuId")]
        public string SkuId { get; set; }

        /// <summary>
        /// 商品基础信息
        /// </summary>

        [JsonProperty(PropertyName = "skuBaseInfo")]
        public skuBaseInfo SkuBaseInfo { get; set; }

        /// <summary>
        /// 大字段信息
        /// </summary>

        [JsonProperty(PropertyName = "skuBigFieldInfo")]
        public SkuBigFieldInfo SkuBigFieldInfo { get; set; }

    }

    public class SkuBigFieldInfo
    {
        [JsonProperty(PropertyName = "pcWdis")]
        public string PcWdis { get; set; }

        [JsonProperty(PropertyName = "pcCssContent")]
        public string PcCssContent { get; set; }

        [JsonProperty(PropertyName = "pcJsContent")]
        public string PcJsContent { get; set; }

    }

    public class skuBaseInfo
    {

        [JsonProperty(PropertyName = "model")]
        public string Model { get; set; }

        [JsonProperty(PropertyName = "weight")]
        public decimal Weight { get; set; }

        [JsonProperty(PropertyName = "packageType")]
        public string PackageType { get; set; }

        [JsonProperty(PropertyName = "placeOfProduction")]
        public string PlaceOfProduction { get; set; }

        [JsonProperty(PropertyName = "categoryName2")]
        public string CategoryName2 { get; set; }

        [JsonProperty(PropertyName = "categoryName1")]
        public string CategoryName1 { get; set; }

        [JsonProperty(PropertyName = "categoryName")]
        public string CategoryName { get; set; }

        [JsonProperty(PropertyName = "categoryId1")]
        public long CategoryId1 { get; set; }

        [JsonProperty(PropertyName = "categoryId2")]
        public long CategoryId2 { get; set; }

        [JsonProperty(PropertyName = "categoryId")]
        public long CategoryId { get; set; }

        [JsonProperty(PropertyName = "height")]
        public decimal Height { get; set; }

        [JsonProperty(PropertyName = "length")]
        public decimal Length { get; set; }

        [JsonProperty(PropertyName = "sizeSequence")]
        public string SizeSequence { get; set; }

        [JsonProperty(PropertyName = "width")]
        public decimal Width { get; set; }

        [JsonProperty(PropertyName = "skuName")]
        public string SkuName { get; set; }
        /// <summary>
        /// 基本合skuId一样
        /// </summary>

        [JsonProperty(PropertyName = "productId")]
        public long ProductId { get; set; }

        [JsonProperty(PropertyName = "size")]
        public string Size { get; set; }

        [JsonProperty(PropertyName = "shelfLife")]
        public string ShelfLife { get; set; }

        [JsonProperty(PropertyName = "unit")]
        public string Unit { get; set; }

        [JsonProperty(PropertyName = "tax")]
        public string Tax { get; set; }

        [JsonProperty(PropertyName = "color")]
        public string Color { get; set; }

        /// <summary>
        /// 1 上架 无意义
        /// </summary>

        [JsonProperty(PropertyName = "skuStatus")]
        public int SkuStatus { get; set; }

        [JsonProperty(PropertyName = "shopName")]
        public string ShopName { get; set; }

        [JsonProperty(PropertyName = "upcCode")]
        public string UpcCode { get; set; }

        [JsonProperty(PropertyName = "yn")]
        public decimal YN { get; set; }

        [JsonProperty(PropertyName = "warranty")]
        public string Warranty { get; set; }

        [JsonProperty(PropertyName = "delivery")]
        public string Delivery { get; set; }

        [JsonProperty(PropertyName = "venderName")]
        public string VenderName { get; set; }

        [JsonProperty(PropertyName = "colorSequence")]
        public string ColorSequence { get; set; }
    }

    public class ImageInfo
    {
        /// <summary>
        /// 是否为主图 0 否 1 是
        /// </summary>
        [JsonProperty(PropertyName = "isPrimary")]
        public int IsPrimary { get; set; }
        
        /// <summary>
        /// 类型 0 方图   1 长图
        /// </summary>
        [JsonProperty(PropertyName = "type")]
        public int Type { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        [JsonProperty(PropertyName = "orderType")]
        public int OrderSort { get; set; }
        /// <summary>
        /// 图片路径
        /// </summary>
        [JsonProperty(PropertyName = "path")]
        public string Path { get; set; }
    }

    public class ExtAtt
    {
        /// <summary>
        /// 属性名
        /// </summary>
        [JsonProperty(PropertyName = "attName")]
        public string AttName { get; set; }

        /// <summary>
        /// 属性值列表
        /// </summary>
        [JsonProperty(PropertyName = "valNames")]
        public List<string> ValNames { get; set; }
    }
}

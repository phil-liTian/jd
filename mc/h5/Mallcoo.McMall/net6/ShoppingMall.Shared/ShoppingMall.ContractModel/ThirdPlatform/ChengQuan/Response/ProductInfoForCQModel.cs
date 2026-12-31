using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    /// <summary>
    /// 第三方获取商品详情
    /// </summary>
    public class ProductInfoForCQModel
    {
        /// <summary>
        /// 主商品编码
        /// </summary>
        public long SpuID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string SpuName { get; set; }

        /// <summary>
        /// 最低起购量
        /// </summary>
        public int LowestBuy { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// sku编码
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 售卖价
        /// </summary>
        public decimal SalePrice { get; set; }


        /// <summary>
        /// 商品类型  12 话费充值  13 虚拟商品直充
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public List<ImageModel> Images { get; set; }

        /// <summary>
        ///商品详情（富文本）
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 上下架状态 10 上架 20 下架
        /// </summary>
        public int SkuState { get; set; }

        /// <summary>
        /// 库存状态  10 有库存 20 无库存
        /// </summary>
        public int StockState { get; set; }

        /// <summary>
        /// 商品规格列表
        /// </summary>
        public List<ParamAttrModel> ParamAttrList { get; set; }

        /// <summary>
        /// 商品规格值列表
        /// </summary>
        public List<ParamAttrValModel> ParamAttrValList { get; set; }

        public ProductInfoForCQModel()
        {
            Images = new List<ImageModel>();
            ParamAttrList = new List<ParamAttrModel>();
            ParamAttrValList = new List<ParamAttrValModel>();
        }
    }

    /// <summary>
    /// 规格
    /// </summary>
    public class ParamAttrModel
    {
        /// <summary>
        /// 属性名
        /// </summary>
        public string ParamAttrName { get; set; }
    }

    /// <summary>
    /// 规格值
    /// </summary>
    public class ParamAttrValModel
    {
        /// <summary>
        /// 属性值
        /// </summary>
        public string ParamAttrValue { get; set; }
    }


    public class ImageModel
    {

        /// <summary>
        /// 图片地址
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 是否主图 1：是 0：否
        /// </summary>
        public int IsPrimary { get; set; }

        public ImageModel()
        {
        }

        public ImageModel(string path, int isPrimary)
        {
            Path = path;
            IsPrimary = isPrimary;
        }
    }
}

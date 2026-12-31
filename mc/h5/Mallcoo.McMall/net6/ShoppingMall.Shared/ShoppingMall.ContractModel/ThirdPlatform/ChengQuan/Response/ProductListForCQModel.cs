using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    /// <summary>
    /// 第三方平台获取获取商品列表
    /// </summary>
    public class ProductListForCQModel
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
        /// 主图
        /// </summary>
        public string PrimaryImage { get; set; }


        /// <summary>
        /// 商品类型  12 话费充值  13 虚拟商品直充  14 京东plus会员
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 库存状态  10 有库存 20 无库存
        /// </summary>
        public int StockState { get; set; }
    }


}

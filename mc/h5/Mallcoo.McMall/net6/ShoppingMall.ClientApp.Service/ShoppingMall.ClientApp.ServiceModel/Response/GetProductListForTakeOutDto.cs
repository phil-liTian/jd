using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取商品列表（外卖项目）
    /// </summary>
    public class GetProductListForTakeOutDto
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 分类ID集合
        /// </summary>
        public List<long> CategoryIDList { get; set; }


        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal Price { get; set; }


        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 商品卖点
        /// </summary>
        public string SellingPoints { get; set; }

        /// <summary>
        /// 库存数（ProductSpec.StoreCount 总和）
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 展示售罄
        /// </summary>
        public bool ShowStoreOver { get; set; }

        /// <summary>
        /// 是否仅一个sku
        /// </summary>
        public bool OneSku { get; set; }

        /// <summary>
        /// 商品Sku集合
        /// </summary>
        public List<string> SkuIDList { get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 本店排名 为0 不展示 (仅展示前三)
        /// </summary>
        public int ShopRank { get;set; }

        /// <summary>
        /// 月销
        /// </summary>
        public int MonthlySales { get; set; }

        /// <summary>
        /// 好评率(百分制),小于80%不展示
        /// </summary>
        public decimal CommentRate { get; set; } 

        /// <summary>
        /// 最大购买数量 仅单个sku 数据
        /// </summary>
        public long MaxQuantity { get; set; }

        /// <summary>
        /// 起购数量
        /// </summary>
        public int StartNum { get; set; }
    }

    
}

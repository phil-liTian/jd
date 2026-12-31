using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取用户购物车（外卖）
    /// </summary>
    public class GetUserCartForTakeOutModel
    {
        /// <summary>
        /// 总商品数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 总商品价格
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// 总商品积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 总包装费
        /// </summary>
        public decimal TotalParkingFee { get; set; }

        /// <summary>
        /// 分类商品数据量汇总
        /// </summary>
        public List<CategoryForTakeOutModel> CategorySummary { get; set; }

        /// <summary>
        /// 商品sku列表
        /// </summary>
        public List<SkuForTakeOutModal> SkuList { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public GetUserCartForTakeOutModel()
        {
            CategorySummary=new List<CategoryForTakeOutModel>();
            SkuList=new List<SkuForTakeOutModal>();
        }
    }


    /// <summary>
    /// 分类数据汇总
    /// </summary>
    public class CategoryForTakeOutModel
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 分类商品数量
        /// </summary>
        public int Quntity { get; set; }
    }

    /// <summary>
    /// sku信息
    /// </summary>
    public class SkuForTakeOutModal { 
    
        /// <summary>
        /// 购物车ID
        /// </summary>
        public long CartID { get; set; }
        
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品Sku Id
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 购物车数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 划线价
        /// </summary>
        public decimal MarkPrice { get; set; }

        /// <summary>
        /// 商品头图
        /// </summary>
        public string Photo { get; set; }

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

using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    /// <summary>
    /// 获取商品规格信息返回对象
    /// </summary>
    public class GetProductWithSpecDTO
    {
        /// <summary>
        /// 商品信息
        /// </summary>
        public SortedDictionary<string, ChooseProductBModel> ChooseProductDict { get; set; }

        /// <summary>
        /// 配送方式
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 存储方式ID
        /// </summary>
        public string DepositUniqueID { get; set; }

        /// <summary>
        /// 定制活动
        /// </summary>
        public List<CustomActivity> Acts { get; set; }

        /// <summary>
        /// 定制活动配置
        /// </summary>
        public List<CustomConfig> CustomConfigs { get; set; }

        /// <summary>
        /// 购物车信息
        /// </summary>
        public List<DShoppingCart> ShoppingCarts { get; set; }

        /// <summary>
        /// /
        /// </summary>
        public GetProductWithSpecDTO()
        {
            ChooseProductDict = new SortedDictionary<string, ChooseProductBModel>();
            Acts = new List<CustomActivity>();
            CustomConfigs = new List<CustomConfig>();
            ShoppingCarts = new List<DShoppingCart>();
        }
    }
}

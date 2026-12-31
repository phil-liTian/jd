using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取餐饮商户列表
    /// </summary>
    public class GetShopListForTakeOutDto
    {
        public GetShopListForTakeOutDto()
        {
            TabList = new List<string>();
            DeliveryArea = new DeliveryAreaDto();
            PhotoList=new List<string>();
            Score = "5.0";//默认5分，暂无实际逻辑
        }



        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }

        /// <summary>
        /// 商户地址
        /// </summary>
        public string ShopAddr { get; set; }

        /// <summary>
        /// 商户评分
        /// </summary>
        public string Score { get; set; }

        /// <summary>
        /// 销量
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 是否含有优惠
        /// </summary>
        public bool HavePromotion { get; set; }

        /// <summary>
        /// 标签列表
        /// </summary>
        public List<string> TabList { get; set; }

        /// <summary>
        /// 配送范围
        /// </summary>
        public DeliveryAreaDto DeliveryArea { get; set; }

        /// <summary>
        /// 图片列表
        /// </summary>
        public List<string> PhotoList { get; set; }

    }

    /// <summary>
    /// 配送范围
    /// </summary>
    public class DeliveryAreaDto
    {

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 字体颜色
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// 边框颜色
        /// </summary>
        public string BorderColor { get; set; }

    }
}

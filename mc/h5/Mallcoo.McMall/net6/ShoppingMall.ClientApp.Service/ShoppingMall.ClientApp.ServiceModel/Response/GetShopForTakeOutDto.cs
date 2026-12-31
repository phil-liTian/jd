using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取商户详情（外卖项目）
    /// </summary>
    public class GetShopForTakeOutDto
    {
        /// <summary>
        /// 无参构造
        /// </summary>
        public GetShopForTakeOutDto()
        {
            ShopScore = "5.0";//暂时全为5分
            Categories = new List<GetCategoriesDto>();
        }



        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 店铺评分
        /// </summary>
        public string ShopScore { get; set; }

        /// <summary>
        /// 月销
        /// </summary>
        public long MonthlySales { get; set; }

        /// <summary>
        /// 商户logo
        /// </summary>
        public string LogoUrl { get; set; }
       
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackgroundUrl { get;set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 营业时间 8:00-22:00
        /// </summary>
        public string OpenTime { get; set; }

        /// <summary>
        /// 外送时间 8:00-22:00
        /// </summary>
        public string TakeOutTime { get; set; }

        /// <summary>
        /// 外送描述： 30分钟内送达，20元起送
        /// </summary>
        public string TakeOutDesc { get; set; }

        /// <summary>
        /// 0 不打烊 不暂不营业 1 打烊 2 暂不营业
        /// </summary>
        public int CloseType { get; set; }

        /// <summary>
        /// 餐饮分类
        /// </summary>
        public List<GetCategoriesDto> Categories{ get; set; }
    }
}

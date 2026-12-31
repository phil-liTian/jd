using ShoppingMall.Entity.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 餐饮配置保存
    /// </summary>
    public class SaveRepastConfigRequest
    {

        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 是否 展示餐饮商品列表
        /// </summary>
        public bool ShowTakeOutProduct { get; set; }

        /// <summary>
        /// 起送费
        /// </summary>
        public decimal StartAmount { get; set; }

        /// <summary>
        /// 每日外送开始时段
        /// </summary>
        public TimeSpan? TakeOutBegin { get; set; }

        /// <summary>
        /// 每日外送结束时段
        /// </summary>
        public TimeSpan? TakeOutEnd { get; set; }

        /// <summary>
        /// 外送时效说明
        /// </summary>
        public string TakeOutDesc { get; set; }
        

        /// <summary>
        /// 配送范围
        /// </summary>
        public string DeliveryArea { get; set; }


        /// <summary>
        /// 餐饮商户
        /// </summary>
        public List<ShopPickUpConfig> ShopPickUpConfigs { get; set; }
    }
}

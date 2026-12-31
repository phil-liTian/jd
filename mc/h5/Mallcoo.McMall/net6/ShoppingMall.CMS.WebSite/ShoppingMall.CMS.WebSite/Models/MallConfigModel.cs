using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// MallConfig视图模型
    /// </summary>
    public class MallConfigModel
    {
        /// <summary>
        /// 是否上架审核
        /// </summary>
        public bool IsProductChangeOnSale { get; set; }

        /// <summary>
        /// 订单流水号前缀
        /// </summary>
        public string OrderNoPrefix { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 允许线上退货 （Ture：支持提货后退款，False：不支持，默认不支持）
        /// </summary>
        public bool IsAllowOfflineReturn { get; set; }

        /// <summary>
        /// 退货审核短信提醒
        /// </summary>
        public string OrderReturnPhone { get; set; }

         /// <summary>
        /// 退货成功是否通知客户
        /// </summary>
        public bool IsNoticeCustomer { get; set; }        

        /// <summary>
        /// 
        /// </summary>
        public MallConfigModel()
        {
            this.OrderNoPrefix = "";
        }
    }
}
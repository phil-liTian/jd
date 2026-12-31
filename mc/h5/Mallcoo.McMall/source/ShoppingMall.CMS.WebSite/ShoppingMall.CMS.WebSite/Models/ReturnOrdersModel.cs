using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Service.ContractModel;
using Mall.Entity;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 退单列表视图模型
    /// </summary>
    public class ReturnOrdersModel
    {
        /// <summary>
        /// 订单领域
        /// </summary>
        public ReturnOrderDomain ReturnOrderDomain { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ReturnOrdersModel()
        {
            this.ReturnOrderDomain = new ReturnOrderDomain();
        }
    }
}
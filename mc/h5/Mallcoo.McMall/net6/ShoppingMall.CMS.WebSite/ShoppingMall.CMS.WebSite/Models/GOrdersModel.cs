using Mall.Entity;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    ///  拼团订单视图模型
    /// </summary>
    public class GOrdersModel
    {
        /// <summary>
        /// 拼团订单领域
        /// </summary>
        public GroupOrderDomain GroupOrderDomain { get; set; }
        
        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GOrdersModel()
        {
            this.GroupOrderDomain = new GroupOrderDomain();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 储存方式 厂长推荐接口入参
    /// </summary>
    public class DepositRecommendRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        
        /// <summary>
        /// 配置ID
        /// </summary>
        public long DepositConfigID { get; set; }

        /// <summary>
        /// 寄存方式唯一ID
        /// </summary>
        public string UniqueID { get; set; }
    }
}

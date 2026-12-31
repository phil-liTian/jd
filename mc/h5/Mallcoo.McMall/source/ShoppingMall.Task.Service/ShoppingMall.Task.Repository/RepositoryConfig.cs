using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// web.config
    /// </summary>
    public class RepositoryConfig
    {
        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = long.Parse(ConfigurationManager.AppSettings[nameof(VirtulShopID)]);
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称
        /// </summary>
        public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion
    }
}

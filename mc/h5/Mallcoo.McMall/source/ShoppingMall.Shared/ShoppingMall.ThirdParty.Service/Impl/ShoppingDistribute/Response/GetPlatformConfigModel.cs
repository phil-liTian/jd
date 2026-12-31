using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 查询平台 抽佣比例
    /// </summary>
    public class GetPlatformConfigModel
    {
        /// <summary>
        /// 下单抽成(百分比) 如 10%即 10
        /// </summary>
        public decimal BkgeRate { get; set; }

        /// <summary>
        /// 包装服务费(百分比)
        /// </summary>
        public decimal PkgSvcRate { get; set; }

        /// <summary>
        /// 客户复购抽成(百分比)
        /// </summary>
        public decimal ReBkgeRate { get; set; }

        /// <summary>
        /// 平台商户号
        /// </summary>
        public long ShopID { get; set; }
    }
}

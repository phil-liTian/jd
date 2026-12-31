using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Request
{
    /// <summary>
    /// 基础入参父类
    /// </summary>
    public class BaseSettlementRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}

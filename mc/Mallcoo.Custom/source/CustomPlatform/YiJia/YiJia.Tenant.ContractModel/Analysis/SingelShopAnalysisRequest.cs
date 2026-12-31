using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis
{
    public class SingelShopAnalysisRequest: BaseRequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 商户名
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户自定义编号
        /// </summary>
        public string ShopCode { get; set; }
    }
}

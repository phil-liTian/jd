using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis
{
    public class PDAnalysisRequest:BaseRequestModel
    {
        /// <summary>
        /// 商户名
        /// </summary>
        public string ShopName { get; set; }
    }
}

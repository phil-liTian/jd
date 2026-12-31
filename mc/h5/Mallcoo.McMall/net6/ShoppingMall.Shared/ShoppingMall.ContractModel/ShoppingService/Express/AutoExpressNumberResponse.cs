using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Express
{
    /// <summary>
    /// 物流单号自动识别出参
    /// </summary>
    public class AutoExpressNumberResponse
    {
        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string ComCode { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string Name { get; set; }
    }
}

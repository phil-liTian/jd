using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Config
{
    /// <summary>
    /// 获取商场配置接口入参
    /// </summary>
    public class MallConfigRequest: BaseRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
    }
}

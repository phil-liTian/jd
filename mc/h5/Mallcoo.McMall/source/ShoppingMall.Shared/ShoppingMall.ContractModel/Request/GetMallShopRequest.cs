using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Request
{
    /// <summary>
    /// 获取商场商户列表
    /// </summary>
    public class GetMallShopRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户名称模糊搜索
        /// </summary>
        public string Name { get; set; }
    }
}

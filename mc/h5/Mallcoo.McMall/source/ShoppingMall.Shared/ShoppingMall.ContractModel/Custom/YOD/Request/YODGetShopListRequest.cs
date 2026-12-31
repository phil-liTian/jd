using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 获取商户列表
    /// </summary>
    public class YODGetShopListRequest
    {
        /// <summary>
        /// 获取商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}

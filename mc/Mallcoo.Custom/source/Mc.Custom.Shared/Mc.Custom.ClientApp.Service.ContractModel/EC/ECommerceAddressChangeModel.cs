using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.EC
{
    /// <summary>
    /// 电商收货地址变更
    /// </summary>
    public class ECommerceAddressChangeModel
    {
        /// <summary>
        /// 用户地址ID
        /// </summary>
        public long UserAddressID { get; set; }
        /// <summary>
        /// 操作类型，1|新增 2|编辑 3|删除
        /// </summary>
        public long Type { get; set; }

    }
}

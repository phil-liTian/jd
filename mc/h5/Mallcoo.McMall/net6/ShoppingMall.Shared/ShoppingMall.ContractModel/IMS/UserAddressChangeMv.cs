using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.IMS
{
    /// <summary>
    /// 用户收货地址变更推送MQ消息Json模板
    /// </summary>
    public class UserAddressChangeMv
    {
        /// <summary>
        /// 用户地址ID
        /// </summary>
        public long UserAddressID { get; set; }

        /// <summary>
        /// 变更类型 1|新增 2|编辑 3|删除
        /// </summary>
        public int Type { get; set; }

    }
}

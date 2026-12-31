using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request
{
    /// <summary>
    /// 修改邮寄单物流信息 接口入参
    /// </summary>
    public class UpdateReceiveAddressRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 用户收货地址ID
        /// </summary>
        public long UserAddressID { get; set; }
    }
}

using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request
{
    /// <summary>
    /// 获取指定订单的定制信息接口 入参
    /// </summary>
    public class GetCustomizeInfoRequest : RequestModel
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
        /// 定制单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 保存redis缓存key值
        /// </summary>
        public string UniqueCode { get; set; }
    }
}

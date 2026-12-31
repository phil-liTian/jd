using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取用户拉新活动配置
    /// </summary>
    public class GetStaffLaXinActInfoRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}

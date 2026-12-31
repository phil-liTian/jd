using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取经销商信息接口
    /// </summary>
    public class GetAgentInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 经销商手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 根据UserID 查询，UserID查询的优先级最高
        /// </summary>
        public long UserID { get; set; }
    }
}

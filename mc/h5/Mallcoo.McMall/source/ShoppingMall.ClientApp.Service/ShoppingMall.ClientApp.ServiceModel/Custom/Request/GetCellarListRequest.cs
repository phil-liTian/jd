using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取酒窖列表接口入参
    /// </summary>
    public class GetCellarListRequest : RequestModel
    {
        /// <summary>
        /// 当前页码
        /// </summary>
        public int pi { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int ps { get; set; }

        public GetCellarListRequest() {
            pi = 1;
            ps= 10;
        }
    }
}

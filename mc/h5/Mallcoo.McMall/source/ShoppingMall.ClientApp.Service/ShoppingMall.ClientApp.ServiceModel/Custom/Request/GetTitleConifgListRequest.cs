using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取主题列表接口入参
    /// </summary>
    public class GetTitleConifgListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分销码 
        /// </summary>
        public string DistributCode { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int pi { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int ps { get; set; }

        public GetTitleConifgListRequest() {
            pi = 1;
            ps= 10;
        }
    }
}

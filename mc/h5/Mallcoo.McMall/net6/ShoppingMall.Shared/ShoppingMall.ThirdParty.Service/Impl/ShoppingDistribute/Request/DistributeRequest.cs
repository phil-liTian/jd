using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 电商分销接口 入参基础参数
    /// </summary>
    public class DistributeRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ProjectID { get; set; }
    }
}

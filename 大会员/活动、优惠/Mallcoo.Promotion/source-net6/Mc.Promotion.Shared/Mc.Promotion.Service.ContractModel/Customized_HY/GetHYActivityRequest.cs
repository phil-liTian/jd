using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel
{
    /// <summary>
    /// 下拉列表
    /// </summary>
    public class GetDropDownActivityListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }

    /// <summary>
    /// 根据活动ID查询
    /// </summary>
    public class GetHYActivityByIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
    }

}

using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Coupon
{
    public class ListModel
    {
        /// <summary>
        /// 券Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 券类型
        /// 1   代金券
        /// 2   折扣券
        /// 3   兑换券
        /// 4   优惠券
        /// 5   停车券
        /// 6   团购券
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 券有效时间
        /// </summary>
        public string LifeTime { get; set; }
    }

    /// <summary>
    /// 券列表响应
    /// </summary>
    public class ListResponse : ResponseModel<List<ListModel>>
    {
        
    }
}
